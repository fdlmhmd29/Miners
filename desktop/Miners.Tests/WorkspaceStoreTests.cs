using System.IO;
using Xunit;

namespace Miners.Tests;

public class WorkspaceStoreTests
{
    [Fact]
    public void StoreRoundTripsAndToleratesAMissingOrCorruptFile()
    {
        var file = Path.Combine(Path.GetTempPath(), $"miners-store-{Guid.NewGuid():N}.json");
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
