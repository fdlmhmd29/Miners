using Xunit;

namespace PageFortyTwo.Tests;

public class WorkspaceTests
{
    [Fact]
    public void FilteringKeepsOnlyAVisibleSelection()
    {
        var vm = new Workspace();
        var first = vm.Selected;
        vm.Query = "   ONEDRIVE ";
        Assert.Equal(3, vm.Visible.Count);
        Assert.Same(first, vm.Selected);
        vm.Format = "XLSX";
        Assert.Same(Assert.Single(vm.Visible), vm.Selected);
        vm.Query = "Google";
        Assert.Empty(vm.Visible);
        Assert.Null(vm.Selected);
        Assert.False(vm.CanAct);
        vm.ToggleBookmark();
        Assert.Equal(0, vm.Count);
        vm.ResetFilters();
        Assert.Same(first, vm.Selected);
    }

    [Fact]
    public void BookmarksAreSessionOnlyAndRemovingTheLastClearsSelection()
    {
        var vm = new Workspace();
        var file = vm.Selected;
        vm.ToggleBookmark();
        vm.InCollection = true;
        Assert.Same(file, Assert.Single(vm.Visible));
        Assert.Equal(0, new Workspace().Count);
        vm.ToggleBookmark();
        Assert.Empty(vm.Visible);
        Assert.Null(vm.Selected);
        vm.InCollection = false;
        Assert.Equal(4, vm.Visible.Count);
    }

    [Fact]
    public void RestoresSelectionFiltersSiteAndPeriod()
    {
        var company = SampleData.Companies[0];
        var amdal = company.Projects[1];
        var vm = new Workspace(company, amdal, new ProjectState
        {
            Site = "Kalimantan Selatan", SelectedDocument = "Peta Lokasi.pdf", Query = "peta", Format = "PDF"
        });
        Assert.Equal("Kalimantan Selatan", vm.Site);
        Assert.Null(vm.Period);
        Assert.Equal("Peta Lokasi.pdf", vm.Selected?.Name);
        Assert.Equal("peta", vm.Query);
        var state = vm.ToState();
        Assert.Equal("Peta Lokasi.pdf", state.SelectedDocument);
        Assert.Equal("Kalimantan Selatan", state.Site);
        Assert.Equal("peta", state.Query);
        Assert.Equal("PDF", state.Format);

        var fallback = new Workspace(company, amdal, new ProjectState { Site = "Unknown", SelectedDocument = "Missing.pdf" });
        Assert.Equal("Kalimantan Timur", fallback.Site);
        Assert.Same(fallback.Files[0], fallback.Selected);

        var rkl = new Workspace(company, company.Projects[0], new ProjectState { Period = "Semester I 2026" });
        Assert.Equal("Semester I 2026", rkl.Period);
    }
}
