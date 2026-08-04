using FNSystem.Services;
using FNSystem.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace FNSystem.Views;

public partial class MainWindow : Window
{
    public MainWindow(INavigationService navigation)
    {
        InitializeComponent();
        DataContext = navigation;
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);

        if (DataContext is not INavigationService nav) return;
        if (nav.CurrentPage is not CombatViewModel combat) return;

        switch (e.Key)
        {
            case Key.Return:
                combat.StartTimerCommand.Execute(null);
                e.Handled = true;
                break;

            case Key.Space:
                combat.TogglePauseCommand.Execute(null);
                e.Handled = true;
                break;

            case Key.M when Keyboard.Modifiers == ModifierKeys.Control:
                combat.ToggleMedicalCommand.Execute(null);
                e.Handled = true;
                break;
        }
    }
}
