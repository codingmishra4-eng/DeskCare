using DeskCare.Data;
using DeskCare.Models;

namespace DeskCare.ViewModels;

public class IssuesViewModel : ObservableObject
{
    private readonly IssueRepository _repository = new();
    private List<Issue> _issues = new();
    private Issue? _selected;
    private string _search = "";
    private string _newTitle = "";
    private string _newDescription = "";
    private string _editFix = "";
    private IssueStatus _editStatus;

    public List<Issue> Issues { get => _issues; set => Set(ref _issues, value); }
    public string Search { get => _search; set => Set(ref _search, value); }
    public string NewTitle { get => _newTitle; set => Set(ref _newTitle, value); }
    public string NewDescription { get => _newDescription; set => Set(ref _newDescription, value); }
    public string EditFix { get => _editFix; set => Set(ref _editFix, value); }
    public IssueStatus EditStatus { get => _editStatus; set => Set(ref _editStatus, value); }
    public IssueStatus[] Statuses { get; } = Enum.GetValues<IssueStatus>();

    public Issue? Selected
    {
        get => _selected;
        set
        {
            Set(ref _selected, value);
            EditFix = value?.Fix ?? "";
            EditStatus = value?.Status ?? IssueStatus.Open;
        }
    }

    public RelayCommand AddCommand { get; }
    public RelayCommand SearchCommand { get; }
    public RelayCommand SaveCommand { get; }

    public IssuesViewModel()
    {
        AddCommand = new RelayCommand(Add);
        SearchCommand = new RelayCommand(Load);
        SaveCommand = new RelayCommand(Save);
        Load();
    }

    private void Load() => Issues = _repository.Search(Search);

    private void Add()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
            throw new InvalidOperationException("Enter a title for the issue.");

        _repository.Add(new Issue
        {
            Title = NewTitle.Trim(),
            Description = NewDescription.Trim()
        });
        NewTitle = NewDescription = Search = "";
        Load();
    }

    private void Save()
    {
        if (Selected is null)
            throw new InvalidOperationException("Select an issue first.");
        if (EditStatus == IssueStatus.Resolved && string.IsNullOrWhiteSpace(EditFix))
            throw new InvalidOperationException("Record the fix before resolving.");

        _repository.Update(Selected.Id, EditStatus, EditFix);
        Load();
    }
}
