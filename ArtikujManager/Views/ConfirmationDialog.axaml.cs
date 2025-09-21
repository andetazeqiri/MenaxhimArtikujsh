using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ArtikujManager.Views;

public partial class ConfirmationDialog : Window
{
    public bool Result { get; private set; } = false;

    public ConfirmationDialog()
    {
        InitializeComponent();
    }

    public ConfirmationDialog(string message) : this()
    {
        MessageTextBlock.Text = message;
    }

    private void YesButton_Click(object? sender, RoutedEventArgs e)
    {
        Result = true;
        Close();
    }

    private void NoButton_Click(object? sender, RoutedEventArgs e)
    {
        Result = false;
        Close();
    }

    public static async Task<bool> ShowAsync(Window parent, string message)
    {
        var dialog = new ConfirmationDialog(message);
        await dialog.ShowDialog(parent);
        return dialog.Result;
    }
}