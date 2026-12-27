using Microsoft.Data.Sqlite;

namespace PageFortyTwo.Storage;

public sealed record Company(Guid Id, string Name);
public sealed record Project(Guid Id, string Name, bool UsesSemesters);
public sealed record Semester(Guid Id, int Year, int Number);
public sealed record WorkspaceSelection(Guid CompanyId, Guid ProjectId, Guid? SemesterId);

/// <summary>One local workspace. The caller owns the connection and chooses its private file path.</summary>
public sealed class WorkspaceDatabase : IDisposable
{
    readonly SqliteConnection connection;

    WorkspaceDatabase(SqliteConnection connection) => this.connection = connection;

    // "P42W" identifies this format separately from the schema version.
    const int ApplicationId = 0x50343257;
    const int Version = 1;

    const string Schema = """
        CREATE TABLE companies (
            id TEXT PRIMARY KEY,
            name TEXT NOT NULL CHECK(length(trim(name)) > 0),
            archived INTEGER NOT NULL DEFAULT 0 CHECK(archived IN (0,1))
        ) STRICT;
        CREATE TABLE projects (
            id TEXT PRIMARY KEY,
            company_id TEXT NOT NULL REFERENCES companies(id),
            name TEXT NOT NULL CHECK(length(trim(name)) > 0),
            uses_semesters INTEGER NOT NULL CHECK(uses_semesters IN (0,1)),
            archived INTEGER NOT NULL DEFAULT 0 CHECK(archived IN (0,1)),
            active INTEGER NOT NULL DEFAULT 0 CHECK(active IN (0,1) AND active + archived <= 1),
            last_semester TEXT,
            CHECK(uses_semesters OR last_semester IS NULL),
            CHECK(NOT active OR NOT uses_semesters OR last_semester IS NOT NULL),
            FOREIGN KEY(id, last_semester) REFERENCES semesters(project_id, id)
        ) STRICT;
        CREATE INDEX company_projects ON projects(company_id, archived);
        CREATE UNIQUE INDEX one_selection ON projects(active) WHERE active = 1;
        CREATE TABLE semesters (
            id TEXT PRIMARY KEY,
            project_id TEXT NOT NULL REFERENCES projects(id),
            year INTEGER NOT NULL CHECK(year BETWEEN 1 AND 9999),
            number INTEGER NOT NULL CHECK(number IN (1,2)),
            UNIQUE(project_id, year, number),
            UNIQUE(project_id, id)
        ) STRICT;
        """;

    public static WorkspaceDatabase Create(string path)
    {
        var file = Path.GetFullPath(path);
        using (File.Open(file, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
        return Connect(file, initialize: true);
    }

    public static WorkspaceDatabase Open(string path) => Connect(Path.GetFullPath(path));

    static SqliteConnection OpenFile(string file, bool readOnly = false)
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = file,
            Mode = readOnly ? SqliteOpenMode.ReadOnly : SqliteOpenMode.ReadWrite,
            Pooling = false,
            ForeignKeys = true,
            DefaultTimeout = 3
        }.ToString());
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    static WorkspaceDatabase Connect(string file, bool initialize = false, bool readOnly = false)
    {
        var db = new WorkspaceDatabase(OpenFile(file, readOnly));
        try
        {
            if (initialize)
            {
                using var transaction = db.connection.BeginTransaction();
                db.Execute(Schema + $"PRAGMA application_id={ApplicationId}; PRAGMA user_version={Version};", transaction);
                transaction.Commit();
            }
            db.Verify();
            return db;
        }
        catch
        {
            db.Dispose();
            throw;
        }
    }

    void Verify()
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA application_id";
        if ((long)command.ExecuteScalar()! != ApplicationId)
            throw new InvalidDataException("This file is not a Page Forty Two workspace.");
        command.CommandText = "PRAGMA user_version";
        if ((long)command.ExecuteScalar()! != Version)
            throw new InvalidDataException("Unsupported workspace version. Keep the original file.");
        command.CommandText = """
            SELECT count(*) FROM sqlite_schema
            WHERE (type='table' AND name IN ('companies','projects','semesters'))
               OR (type='index' AND name='one_selection')
            """;
        if ((long)command.ExecuteScalar()! != 4)
            throw new InvalidDataException("The workspace schema is incomplete.");
        command.CommandText = "PRAGMA integrity_check";
        if (!Equals(command.ExecuteScalar(), "ok"))
            throw new InvalidDataException("Workspace integrity check failed.");
        command.CommandText = "PRAGMA foreign_key_check";
        if (command.ExecuteScalar() != null)
            throw new InvalidDataException("Workspace relationships are incomplete.");
    }

    public void Dispose() => connection.Dispose();

    public void Backup(string destination)
    {
        var target = Path.GetFullPath(destination);
        var temp = target + $".{Guid.NewGuid():N}.tmp.sqlite";
        using (File.Open(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
        try
        {
            using (var copy = OpenFile(temp)) connection.BackupDatabase(copy);
            using (Connect(temp, readOnly: true)) { }
            File.Move(temp, target, overwrite: false);
        }
        finally
        {
            File.Delete(temp);
        }
    }

    public static void Restore(string backup, string destination)
    {
        using var source = Connect(Path.GetFullPath(backup), readOnly: true);
        source.Backup(destination);
    }

    public IReadOnlyList<Company> Companies(bool archived = false) =>
        Read("SELECT id, name FROM companies WHERE archived=$archived ORDER BY name, id",
            row => new Company(row.GetGuid(0), row.GetString(1)), ("$archived", archived));

    public IReadOnlyList<Project> Projects(Guid companyId, bool archived = false) =>
        Read("""
            SELECT p.id, p.name, p.uses_semesters FROM projects p JOIN companies c ON c.id=p.company_id
            WHERE c.id=$company AND NOT c.archived AND p.archived=$archived ORDER BY p.name, p.id
            """, row => new Project(row.GetGuid(0), row.GetString(1), row.GetBoolean(2)),
            ("$company", companyId), ("$archived", archived));

    public IReadOnlyList<Semester> Semesters(Guid companyId, Guid projectId) =>
        Read("""
            SELECT s.id, s.year, s.number FROM semesters s JOIN projects p ON p.id=s.project_id
            JOIN companies c ON c.id=p.company_id
            WHERE c.id=$company AND p.id=$project AND NOT c.archived AND NOT p.archived ORDER BY s.year, s.number
            """, row => new Semester(row.GetGuid(0), row.GetInt32(1), row.GetInt32(2)),
            ("$company", companyId), ("$project", projectId));

    public WorkspaceSelection? Current =>
        Read("""
            SELECT c.id, p.id, p.last_semester FROM projects p JOIN companies c ON c.id=p.company_id
            WHERE p.active AND NOT p.archived AND NOT c.archived
            AND (NOT p.uses_semesters OR EXISTS (
                SELECT 1 FROM semesters s WHERE s.project_id=p.id AND s.id=p.last_semester
            ))
            """, row => new WorkspaceSelection(row.GetGuid(0), row.GetGuid(1),
                row.IsDBNull(2) ? null : row.GetGuid(2))).SingleOrDefault();

    public Guid CreateCompany(string name)
    {
        var id = Guid.NewGuid();
        Execute("INSERT INTO companies(id,name) VALUES($id,$name)", null, ("$id", id), ("$name", Label(name)));
        return id;
    }

    public Guid CreateProject(Guid companyId, string name, bool usesSemesters = false)
    {
        var id = Guid.NewGuid();
        RequireOne(Execute("""
            INSERT INTO projects(id,company_id,name,uses_semesters)
            SELECT $id,id,$name,$uses FROM companies WHERE id=$company AND NOT archived
            """, null, ("$id", id), ("$name", Label(name)), ("$uses", usesSemesters), ("$company", companyId)));
        return id;
    }

    public void RenameCompany(Guid id, string name) =>
        RequireOne(Execute("UPDATE companies SET name=$name WHERE id=$id AND NOT archived",
            null, ("$id", id), ("$name", Label(name))));

    public void RenameProject(Guid companyId, Guid projectId, string name) =>
        RequireOne(Execute("""
            UPDATE projects SET name=$name WHERE id=$project AND NOT archived
            AND company_id IN (SELECT id FROM companies WHERE id=$company AND NOT archived)
            """, null, ("$project", projectId), ("$company", companyId), ("$name", Label(name))));

    public void SetCompanyArchived(Guid id, bool archived)
    {
        using var transaction = connection.BeginTransaction();
        if (archived)
            Execute("UPDATE projects SET active=0 WHERE company_id=$id AND active", transaction, ("$id", id));
        RequireOne(Execute("UPDATE companies SET archived=$archived WHERE id=$id",
            transaction, ("$archived", archived), ("$id", id)));
        transaction.Commit();
    }

    public void SetProjectArchived(Guid companyId, Guid projectId, bool archived) =>
        RequireOne(Execute("""
            UPDATE projects SET archived=$archived, active=active AND NOT $archived WHERE id=$project
            AND company_id IN (SELECT id FROM companies WHERE id=$company AND NOT archived)
            """, null, ("$archived", archived), ("$project", projectId), ("$company", companyId)));

    public Guid OpenSemester(Guid companyId, Guid projectId, int year, int number)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9999);
        ArgumentOutOfRangeException.ThrowIfLessThan(number, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(number, 2);
        using var transaction = connection.BeginTransaction();
        Execute("""
            INSERT INTO semesters(id,project_id,year,number)
            SELECT $id,p.id,$year,$number FROM projects p JOIN companies c ON p.company_id=c.id
            WHERE p.id=$project AND c.id=$company AND p.uses_semesters AND NOT p.archived AND NOT c.archived
            ON CONFLICT(project_id,year,number) DO NOTHING
            """, transaction, ("$id", Guid.NewGuid()), ("$company", companyId), ("$project", projectId),
            ("$year", year), ("$number", number));
        using var command = Command("""
            SELECT id FROM semesters WHERE project_id=$project AND year=$year AND number=$number
            """, transaction, ("$project", projectId), ("$year", year), ("$number", number));
        if (command.ExecuteScalar() is not string value) throw InvalidSelection();
        var id = Guid.Parse(value);
        Select(companyId, projectId, id, transaction);
        transaction.Commit();
        return id;
    }

    public void SelectProject(Guid companyId, Guid projectId, Guid? semesterId = null)
    {
        using var transaction = connection.BeginTransaction();
        Select(companyId, projectId, semesterId, transaction);
        transaction.Commit();
    }

    void Select(Guid companyId, Guid projectId, Guid? semesterId, SqliteTransaction transaction)
    {
        Execute("UPDATE projects SET active=0 WHERE active", transaction);
        RequireOne(Execute("""
            UPDATE projects SET active=1, last_semester=COALESCE($semester,last_semester)
            WHERE id=$project AND NOT archived
            AND company_id IN (SELECT id FROM companies WHERE id=$company AND NOT archived)
            AND ((NOT uses_semesters AND $semester IS NULL) OR (uses_semesters AND EXISTS (
                SELECT 1 FROM semesters WHERE project_id=$project AND id=COALESCE($semester,projects.last_semester)
            )))
            """, transaction, ("$company", companyId), ("$project", projectId), ("$semester", semesterId)));
    }

    static string Label(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Trim();
    }

    static InvalidOperationException InvalidSelection() =>
        new("Select an available company, project and applicable semester.");

    static void RequireOne(int affected)
    {
        if (affected != 1) throw InvalidSelection();
    }

    SqliteCommand Command(string sql, SqliteTransaction? transaction, params (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }

    int Execute(string sql, SqliteTransaction? transaction, params (string, object?)[] parameters)
    {
        using var command = Command(sql, transaction, parameters);
        return command.ExecuteNonQuery();
    }

    List<T> Read<T>(string sql, Func<SqliteDataReader, T> map, params (string, object?)[] parameters)
    {
        using var command = Command(sql, null, parameters);
        using var reader = command.ExecuteReader();
        List<T> result = [];
        while (reader.Read()) result.Add(map(reader));
        return result;
    }
}
