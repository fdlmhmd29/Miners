using System.IO;
using System.Text.Json;

namespace PageFortyTwo;

public sealed class ProjectState
{
    public string? Site { get; set; }
    public string? Period { get; set; }
    public string? SelectedDocument { get; set; }
    public string Query { get; set; } = "";
    public string Format { get; set; } = "All";
}

public sealed class WorkspaceState
{
    public string? Company { get; set; }
    public string? Project { get; set; }
    public Dictionary<string, Dictionary<string, ProjectState>> Projects { get; set; } = [];
}

public sealed class WorkspaceStore
{
    static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

    static readonly string LocalData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    public static string DefaultPath => Path.Combine(LocalData, "PageFortyTwo", "workspace.json");

    readonly string file;
    internal string LocalPathFile => Path.ChangeExtension(file, ".local-path");
    readonly string? previousFile;

    public WorkspaceStore() : this(DefaultPath, Path.Combine(LocalData, "Miners", "workspace.json")) { }

    internal bool IsReview { get; private init; }

    // An isolated review must never read the user's current or legacy settings.
    internal static WorkspaceStore ForLaunch(string? reviewId) =>
        reviewId == null ? new WorkspaceStore() :
        new WorkspaceStore(Path.Combine(Path.GetTempPath(),
            $"PageFortyTwo-{Guid.ParseExact(reviewId, "N"):N}", "workspace.json")) { IsReview = true };

    public WorkspaceStore(string path, string? previousPath = null)
    {
        file = path;
        previousFile = previousPath;
    }

    public WorkspaceState Load()
    {
        try
        {
            // Read the previous workspace on first launch. All saves use the new path.
            var source = previousFile != null && !File.Exists(file) ? previousFile : file;
            return JsonSerializer.Deserialize<WorkspaceState>(File.ReadAllText(source)) ?? new WorkspaceState();
        }
        catch (Exception error) when (error is IOException or JsonException or UnauthorizedAccessException)
        {
            return new WorkspaceState();
        }
    }

    public void Save(WorkspaceState state)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        var temp = file + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(state, WriteOptions));
        File.Move(temp, file, overwrite: true);
    }
}
