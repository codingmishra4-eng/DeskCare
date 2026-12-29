using DeskCare.Services;

namespace DeskCare.ViewModels;

public class EmailViewModel : ObservableObject
{
    private string _domain = "google.com";
    private string _selector = "google";
    private List<EmailCheck> _results = new();

    public string Domain { get => _domain; set => Set(ref _domain, value); }
    public string Selector { get => _selector; set => Set(ref _selector, value); }
    public List<EmailCheck> Results { get => _results; set => Set(ref _results, value); }

    public RelayCommand CheckCommand { get; }

    public EmailViewModel() => CheckCommand = new RelayCommand(CheckAsync);

    private async Task CheckAsync()
    {
        Results = new();
        var domain = EmailRecordRules.CleanDomain(Domain)
            ?? throw new InvalidOperationException("Enter a domain such as example.com");
        var selector = Selector.Trim();
        if (selector.Length == 0)
            throw new InvalidOperationException("Enter a DKIM selector.");

        Results = await EmailDnsService.CheckAsync(domain, selector);
    }
}
