using System.IO;
using Microsoft.Data.Sqlite;
using PageFortyTwo.Storage;
using Xunit;

namespace PageFortyTwo.Tests;

public sealed class WorkspaceDatabaseTests : IDisposable
{
    readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    string FileName => Path.Combine(folder.FullName, "workspace.sqlite");
    void IDisposable.Dispose() => folder.Delete(recursive: true);

    [Fact]
    public void CompaniesAndSemestersSurviveRenamesAndRestart()
    {
        File.WriteAllText(Path.Combine(folder.FullName, "workspace.json"), """{"Company":"Demo"}""");
        using var db = WorkspaceDatabase.Create(FileName);
        Assert.Empty(db.Companies());
        Assert.Null(db.Current);
        var a = db.CreateCompany("PT Example");
        var b = db.CreateCompany("PT Other");
        var project = db.CreateProject(a, "Pelaksanaan RKL-RPL", usesSemesters: true);
        var other = db.CreateProject(b, "Pelaksanaan RKL-RPL", usesSemesters: true);
        var first = db.OpenSemester(a, project, 2026, 1);
        var second = db.OpenSemester(a, project, 2026, 2);
        Assert.NotEqual(first, second);
        Assert.Equal(first, db.OpenSemester(a, project, 2026, 1));
        db.RenameCompany(a, "PT O'Brien");
        db.RenameProject(a, project, "Monitoring");
        db.OpenSemester(b, other, 2026, 1);
        db.SelectProject(a, project);
        db.Dispose();

        using var reopened = WorkspaceDatabase.Open(FileName);
        Assert.Equal("PT O'Brien", reopened.Companies().Single(c => c.Id == a).Name);
        Assert.Equal("Monitoring", Assert.Single(reopened.Projects(a)).Name);
        Assert.Equal("Pelaksanaan RKL-RPL", Assert.Single(reopened.Projects(b)).Name);
        Assert.Equal([first, second], reopened.Semesters(a, project).Select(s => s.Id));
        Assert.Equal(new WorkspaceSelection(a, project, first), reopened.Current);
    }

    [Fact]
    public void InvalidSelectionsNeverChangeTheActiveProject()
    {
        using var db = WorkspaceDatabase.Create(FileName);
        var a = db.CreateCompany("A");
        var b = db.CreateCompany("B");
        var p = db.CreateProject(a, "Monitoring", usesSemesters: true);
        var q = db.CreateProject(b, "Monitoring", usesSemesters: true);
        var single = db.CreateProject(a, "RINTEK");
        var period = db.OpenSemester(a, p, 2026, 1);
        db.SelectProject(a, single);
        Assert.Throws<InvalidOperationException>(() => db.SelectProject(a, q));
        Assert.Throws<InvalidOperationException>(() => db.SelectProject(b, q, period));
        Assert.Throws<InvalidOperationException>(() => db.SelectProject(a, p, Guid.NewGuid()));
        Assert.Throws<InvalidOperationException>(() => db.SelectProject(a, single, period));
        Assert.Throws<InvalidOperationException>(() => db.OpenSemester(a, single, 2026, 2));
        Assert.Throws<InvalidOperationException>(() => db.OpenSemester(b, p, 2026, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => db.OpenSemester(a, p, 2026, 3));
        Assert.Throws<ArgumentException>(() => db.RenameCompany(a, "  "));
        Assert.Empty(db.Semesters(b, q));
        Assert.Equal(new WorkspaceSelection(a, single, null), db.Current);
    }

    [Fact]
    public void RestoringACompanyPreservesProjectArchiveDecisions()
    {
        using var db = WorkspaceDatabase.Create(FileName);
        var company = db.CreateCompany("Example");
        var p = db.CreateProject(company, "AMDAL");
        var q = db.CreateProject(company, "RINTEK");
        db.SelectProject(company, p);
        db.SetProjectArchived(company, p, true);
        Assert.Null(db.Current);
        db.SelectProject(company, q);
        db.SetCompanyArchived(company, true);
        Assert.Null(db.Current);
        Assert.Empty(db.Companies());
        Assert.Empty(db.Projects(company));
        Assert.Equal(company, Assert.Single(db.Companies(archived: true)).Id);
        Assert.Throws<InvalidOperationException>(() => db.SelectProject(company, q));
        Assert.Throws<InvalidOperationException>(() => db.CreateProject(company, "New"));
        db.SetCompanyArchived(company, false);
        Assert.Equal(q, Assert.Single(db.Projects(company)).Id);
        Assert.Equal(p, Assert.Single(db.Projects(company, archived: true)).Id);
        db.SetProjectArchived(company, p, false);
        Assert.Null(db.Current);
        Assert.Equal(2, db.Projects(company).Count);
    }

    [Fact]
    public void BackupRestoresAnIndependentSnapshotAndNeverOverwrites()
    {
        var backup = Path.Combine(folder.FullName, "backup.sqlite");
        var copy = Path.Combine(folder.FullName, "restored.sqlite");
        using var db = WorkspaceDatabase.Create(FileName);
        var company = db.CreateCompany("Example");
        var project = db.CreateProject(company, "Monitoring", usesSemesters: true);
        var period = db.OpenSemester(company, project, 2026, 2);
        db.SetProjectArchived(company, db.CreateProject(company, "Old"), true);
        db.Backup(backup);
        var bytes = File.ReadAllBytes(backup);
        db.RenameCompany(company, "New");
        Assert.Throws<DirectoryNotFoundException>(() => db.Backup(Path.Combine(folder.FullName, "missing", "copy.sqlite")));
        Assert.Throws<IOException>(() => db.Backup(backup));
        Assert.Throws<IOException>(() => WorkspaceDatabase.Restore(backup, FileName));
        WorkspaceDatabase.Restore(backup, copy);
        using var restored = WorkspaceDatabase.Open(copy);
        Assert.Equal("Example", Assert.Single(restored.Companies()).Name);
        Assert.Equal("Old", Assert.Single(restored.Projects(company, archived: true)).Name);
        Assert.Equal(new WorkspaceSelection(company, project, period), restored.Current);
        restored.RenameCompany(company, "Copy");
        Assert.Equal("New", Assert.Single(db.Companies()).Name);
        Assert.Equal(bytes, File.ReadAllBytes(backup));
    }

    [Fact]
    public void MissingForeignAndNewerDatabasesAreNeverReset()
    {
        Assert.Throws<SqliteException>(() => WorkspaceDatabase.Open(FileName));
        Assert.False(File.Exists(FileName));
        File.WriteAllText(FileName, "unrelated data");
        Assert.Throws<IOException>(() => WorkspaceDatabase.Create(FileName));
        Assert.Throws<SqliteException>(() => WorkspaceDatabase.Open(FileName));
        Assert.Equal("unrelated data", File.ReadAllText(FileName));
        var other = Path.Combine(folder.FullName, "newer.sqlite");
        WorkspaceDatabase.Create(other).Dispose();
        ExecuteSql(other, "PRAGMA user_version=99");
        Assert.Throws<InvalidDataException>(() => WorkspaceDatabase.Open(other));
        Assert.Throws<InvalidDataException>(() => WorkspaceDatabase.Restore(other, FileName));
    }

    [Fact]
    public void ARemovedSemesterRequiresReselectionAndBlocksBackup()
    {
        using var db = WorkspaceDatabase.Create(FileName);
        var company = db.CreateCompany("A");
        var project = db.CreateProject(company, "Monitoring", usesSemesters: true);
        db.OpenSemester(company, project, 2026, 1);
        db.OpenSemester(company, project, 2026, 2);
        ExecuteSql(FileName, "PRAGMA foreign_keys=OFF; DELETE FROM semesters WHERE number=2;");
        Assert.Null(db.Current);
        Assert.Throws<InvalidOperationException>(() => db.SelectProject(company, project));
        var backup = Path.Combine(folder.FullName, "unusable.sqlite");
        Assert.Throws<InvalidDataException>(() => db.Backup(backup));
        Assert.False(File.Exists(backup));
        Assert.Throws<InvalidDataException>(() => WorkspaceDatabase.Open(FileName));
    }

    [Fact]
    public void IncompleteSchemaCannotBeRestored()
    {
        WorkspaceDatabase.Create(FileName).Dispose();
        ExecuteSql(FileName, "DROP TABLE semesters;");
        var copy = Path.Combine(folder.FullName, "copy.sqlite");
        Assert.Throws<InvalidDataException>(() => WorkspaceDatabase.Restore(FileName, copy));
        Assert.False(File.Exists(copy));
    }

    [Fact]
    public void FailedSelectionAndInterruptedSchemaChangeRollBack()
    {
        using var db = WorkspaceDatabase.Create(FileName);
        var company = db.CreateCompany("Test");
        var project = db.CreateProject(company, "Monitoring", usesSemesters: true);
        var first = db.OpenSemester(company, project, 2026, 1);
        ExecuteSql(FileName, """
            CREATE TRIGGER simulate_failure BEFORE UPDATE ON projects
            BEGIN SELECT RAISE(ABORT, 'forced write failure'); END;
            """);
        Assert.Throws<SqliteException>(() => db.OpenSemester(company, project, 2026, 2));
        Assert.Equal(first, Assert.Single(db.Semesters(company, project)).Id);
        db.Dispose();
        ExecuteSql(FileName, "BEGIN; DROP TRIGGER simulate_failure; ALTER TABLE projects RENAME TO incomplete; PRAGMA user_version=2;");
        using var reopened = WorkspaceDatabase.Open(FileName);
        Assert.Equal(new WorkspaceSelection(company, project, first), reopened.Current);
    }

    static void ExecuteSql(string file, string sql)
    {
        using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
            { DataSource = file, Pooling = false }.ToString());
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
