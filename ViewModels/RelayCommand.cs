using System.Windows;
using System.Windows.Input;

namespace DeskCare.ViewModels;

// Connects a button to a method. The button is disabled while the method runs.
public class RelayCommand : ICommand
{
    private readonly Func<Task> _action;
    private bool _running;

    public RelayCommand(Func<Task> action) => _action = action;

    public RelayCommand(Action action) : this(() =>
    {
        action();
        return Task.CompletedTask;
    })
    { }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_running;

    public async void Execute(object? parameter)
    {
        _running = true;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        try
        {
            await _action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.GetBaseException().Message, "DeskCare");
        }
        finally
        {
            _running = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
