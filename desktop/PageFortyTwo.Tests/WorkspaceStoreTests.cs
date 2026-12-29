using System.IO;
using Xunit;

namespace PageFortyTwo.Tests;

public class WorkspaceStoreTests
{
    [Fact]
    public void VisualPreferencesAreSeparateAndTolerateInvalidSettings()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var json = Path.Combine(folder.FullName, "sample.json");
            var store = new WorkspaceStore(json);
            Assert.Equal(new VisualPreferences(), store.LoadVisuals());
            var prefs = new VisualPreferences(false, true, true, true, true);
            store.SaveVisuals(prefs);
            Assert.Equal(prefs, new WorkspaceStore(json).LoadVisuals());
            Assert.False(File.Exists(json));
            Assert.False(File.Exists(store.LocalPathFile));
            File.WriteAllText(store.VisualFile, "invalid");
            Assert.Equal(new VisualPreferences(), store.LoadVisuals());
        }
        finally { folder.Delete(recursive: true); }
    }

    [Fact]
    public void ReviewProfileCannotRedirectOrFallBackToUserSettings()
    {
        var id = Guid.NewGuid().ToString("N");
        var review = WorkspaceStore.ForLaunch(id);
        Assert.True(review.IsReview);
        Assert.False(WorkspaceStore.ForLaunch(null).IsReview);
        Assert.Equal(Path.Combine(Path.GetTempPath(), $"PageFortyTwo-{id}", "workspace.local-path"), review.LocalPathFile);
        Assert.Equal(new WorkspaceStore().LocalPathFile, WorkspaceStore.ForLaunch(null).LocalPathFile);
        Assert.Throws<FormatException>(() => WorkspaceStore.ForLaunch("../real"));
    }

    [Fact]
    public void FirstLaunchReadsOldWorkspaceAndSavesOnlyToNewFile()
    {
        var folder = Directory.CreateTempSubdirectory("pagefortytwo-");
        try
        {
            var oldPath = Path.Combine(folder.FullName, "old.json");
            var newPath = Path.Combine(folder.FullName, "new.json");
            new WorkspaceStore(oldPath).Save(new WorkspaceState { Project = "AMDAL" });
            var original = File.ReadAllBytes(oldPath);
            var store = new WorkspaceStore(newPath, oldPath);
            var state = store.Load();
            Assert.Equal("AMDAL", state.Project);
            state.Project = "RINTEK";
            store.Save(state);
            Assert.Equal("RINTEK", new WorkspaceStore(newPath, oldPath).Load().Project);
            Assert.Equal(original, File.ReadAllBytes(oldPath));
        }
        finally { folder.Delete(recursive: true); }
    }

    [Fact]
    public void StoreRoundTripsAndToleratesAMissingOrCorruptFile()
    {
        var file = Path.Combine(Path.GetTempPath(), $"pagefortytwo-store-{Guid.NewGuid():N}.json");
        try
        {
            var store = new WorkspaceStore(file);
            Assert.Null(store.Load().Company);
            var state = new WorkspaceState { Company = "PT Aruna Lestari", Project = "AMDAL" };
            state.Projects["PT Aruna Lestari"] = new() { ["AMDAL"] = new ProjectState { Site = "Kalimantan Selatan", Query = "peta" } };
            store.Save(state);
            var loaded = new WorkspaceStore(file).Load();
            Assert.Equal("PT Aruna Lestari", loaded.Company);
            Assert.Equal("peta", loaded.Projects["PT Aruna Lestari"]["AMDAL"].Query);
            File.WriteAllText(file, "{ not json");
            Assert.Null(new WorkspaceStore(file).Load().Company);
        }
        finally { File.Delete(file); File.Delete(file + ".tmp"); }
    }
}
