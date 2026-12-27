using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PageFortyTwo;

public sealed record Document(string Name, string Source, string Modified, string Location, string Text)
{
    public string Format => System.IO.Path.GetExtension(Name)[1..].ToUpperInvariant();

    public bool Matches(string query) =>
        Name.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
        Source.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase);
}

public sealed class Workspace : INotifyPropertyChanged
{
    readonly CompanyData company;
    readonly ProjectData project;
    readonly HashSet<Document> bookmarks = [];
    string query = "";
    string format = "All";
    bool collection;
    Document? selected;
    string? site;
    string? period;

    public Workspace() : this(SampleData.Companies[0], SampleData.Companies[0].Projects[0], new ProjectState()) { }

    public Workspace(CompanyData company, ProjectData project, ProjectState state)
    {
        this.company = company;
        this.project = project;
        query = state.Query;
        format = state.Format;
        site = Sites.Contains(state.Site ?? "") ? state.Site : Sites.Count > 0 ? Sites[0] : null;
        period = Periods.Contains(state.Period ?? "") ? state.Period : Periods.Count > 0 ? Periods[^1] : null;
        var files = Visible;
        selected = files.FirstOrDefault(file => file.Name == state.SelectedDocument)
            ?? (files.Count > 0 ? files[0] : null);
    }

    public string Company => company.Name;
    public string Project => project.Name;
    public IReadOnlyList<Document> MainDocuments => project.MainDocuments;
    public IReadOnlyList<Document> Files => project.Files;
    public IReadOnlyList<string> Sites => company.Sites;
    public IReadOnlyList<string> Periods => project.Periods;

    public string? Site
    {
        get => site;
        set { if (site != value) { site = value; Changed(); } }
    }

    public string? Period
    {
        get => period;
        set { if (period != value) { period = value; Changed(); } }
    }

    public ProjectState ToState() => new()
    {
        Site = Site,
        Period = Period,
        SelectedDocument = Selected?.Name,
        Query = Query,
        Format = Format
    };

    public string Query
    {
        get => query;
        set { if (query != value) { query = value; Refresh(); } }
    }

    public string Format
    {
        get => format;
        set { if (format != value) { format = value; Refresh(); } }
    }

    public bool InCollection
    {
        get => collection;
        set { if (collection != value) { collection = value; Refresh(); } }
    }

    public IReadOnlyList<Document> Visible => Files
        .Where(file => (!collection || bookmarks.Contains(file)) && file.Matches(query)
            && (format == "All" || file.Format == format)).ToArray();

    public Document? Selected
    {
        get => selected;
        set
        {
            if (selected == value) return;
            selected = value;
            Changed();
            Changed(nameof(CanAct));
            Changed(nameof(BookmarkText));
        }
    }

    public bool CanAct => Selected != null;
    public string BookmarkText => Selected != null && bookmarks.Contains(Selected)
        ? "Remove bookmark" : "Add to collection";
    public int Count => bookmarks.Count;

    public void ToggleBookmark()
    {
        if (Selected is not { } file || !Visible.Contains(file)) return;
        if (!bookmarks.Add(file)) bookmarks.Remove(file);
        Changed(nameof(Count));
        Changed(nameof(BookmarkText));
        if (collection) Refresh();
    }

    public void ResetFilters()
    {
        query = "";
        format = "All";
        Refresh();
    }

    void Refresh()
    {
        var files = Visible;
        var next = selected != null && files.Contains(selected) ? selected : files.Count > 0 ? files[0] : null;
        Changed(nameof(Query));
        Changed(nameof(Format));
        Changed(nameof(Visible));
        Selected = next;
        Changed(nameof(Selected));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    void Changed([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
