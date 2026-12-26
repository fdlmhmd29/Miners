using System.IO;
using System.Text.Json;

namespace Miners;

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
    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Miners", "workspace.json");

    readonly string file;

    public WorkspaceStore(string? path = null) => file = path ?? DefaultPath;

    public WorkspaceState Load()
    {
        try
        {
            return JsonSerializer.Deserialize<WorkspaceState>(File.ReadAllText(file)) ?? new WorkspaceState();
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
        File.WriteAllText(temp, JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, file, overwrite: true);
    }
}
