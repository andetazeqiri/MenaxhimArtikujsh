using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArtikujManager.Models;
using ArtikujManager.Services;

namespace ArtikujManager.ViewModels;

public partial class SearchWindowViewModel : ViewModelBase
{
    private readonly DatabaseHelper _databaseHelper;

    [ObservableProperty]
    private string _searchTerm = string.Empty;

    [ObservableProperty]
    private ObservableCollection<ArtikujDisplayModel> _articles = new();

    [ObservableProperty]
    private ArtikujDisplayModel? _selectedArticle;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private IBrush _statusMessageColor = Brushes.Green;

    [ObservableProperty]
    private bool _hasStatusMessage = false;

    [ObservableProperty]
    private ObservableCollection<string> _suggestions = new();

    [ObservableProperty]
    private bool _showSuggestions = false;

    [ObservableProperty]
    private string? _selectedSuggestion;

    public event Action<Artikuj>? ArticleSelected;

    public SearchWindowViewModel() : this(new DatabaseHelper())
    {
    }

    public SearchWindowViewModel(DatabaseHelper databaseHelper)
    {
        _databaseHelper = databaseHelper;
        
        SetStatusMessage("Kliko 'Kërko' ose 'Shfaq Të Gjithë' për të parë artikujt", Brushes.Blue);
    }

    partial void OnSearchTermChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value) && value.Length >= 2)
        {
            _ = GetSuggestionsAsync(value);
        }
        else
        {
            Suggestions.Clear();
            ShowSuggestions = false;
        }
    }

    private async Task GetSuggestionsAsync(string searchTerm)
    {
        try
        {
            var suggestions = await _databaseHelper.GetSuggestionsAsync(searchTerm);
            
            Suggestions.Clear();
            foreach (var suggestion in suggestions)
            {
                Suggestions.Add(suggestion);
            }
            
            ShowSuggestions = Suggestions.Count > 0;
        }
        catch (Exception)
        {
            ShowSuggestions = false;
        }
    }

    partial void OnSelectedSuggestionChanged(string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            SearchTerm = value;
            ShowSuggestions = false;
            _ = Search();
        }
    }

    [RelayCommand]
    private void SelectSuggestion(string suggestion)
    {
        SearchTerm = suggestion;
        ShowSuggestions = false;
        _ = Search();
    }

    [RelayCommand]
    private async Task Search()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(SearchTerm))
            {
                await LoadAll();
                return;
            }

            SetStatusMessage("Kërkimi në progres...", Brushes.Blue);

            var results = await _databaseHelper.SearchArtikujAsync(SearchTerm.Trim());
            
            Articles.Clear();
            foreach (var artikuj in results)
            {
                Articles.Add(new ArtikujDisplayModel(artikuj));
            }

            SetStatusMessage($"U gjetën {results.Count} rezultate për '{SearchTerm}'", Brushes.Green);
        }
        catch (Exception ex)
        {
            SetStatusMessage($"Gabim gjatë kërkimit: {ex.Message}", Brushes.Red);
        }
    }

    [RelayCommand]
    private async Task LoadAll()
    {
        try
        {
            SetStatusMessage("Duke ngarkuar të gjithë artikujt...", Brushes.Blue);

            var allArticles = await _databaseHelper.GetAllArtikujAsync();
            
            Articles.Clear();
            foreach (var artikuj in allArticles)
            {
                Articles.Add(new ArtikujDisplayModel(artikuj));
            }

            SetStatusMessage($"U ngarkuan {allArticles.Count} artikuj", Brushes.Green);
            SearchTerm = string.Empty;
        }
        catch (Exception ex)
        {
            SetStatusMessage($"Gabim gjatë ngarkimit: {ex.Message}", Brushes.Red);
        }
    }

    [RelayCommand]
    private void Select()
    {
        if (SelectedArticle == null)
        {
            SetStatusMessage("Ju lutemi zgjidhni një artikull!", Brushes.Red);
            return;
        }

        var artikuj = new Artikuj
        {
            Barkod = SelectedArticle.Barkod,
            Emertimi = SelectedArticle.Emertimi,
            Njesia = SelectedArticle.Njesia,
            DataSkadences = SelectedArticle.DataSkadences,
            Cmimi = SelectedArticle.Cmimi,
            Lloj = SelectedArticle.Lloj,
            KaTVSH = SelectedArticle.KaTVSH,
            Tipi = SelectedArticle.Tipi
        };

        ArticleSelected?.Invoke(artikuj);

        CloseWindow();
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseWindow();
    }

    private void CloseWindow()
    {
        if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            var searchWindow = desktop.Windows.FirstOrDefault(w => w is Views.SearchWindow);
            searchWindow?.Close();
        }
    }

    private void SetStatusMessage(string message, IBrush color)
    {
        StatusMessage = message;
        StatusMessageColor = color;
        HasStatusMessage = !string.IsNullOrWhiteSpace(message);

        Task.Delay(3000).ContinueWith(_ =>
        {
            if (StatusMessage == message) 
            {
                StatusMessage = string.Empty;
                HasStatusMessage = false;
            }
        });
    }
}


public class ArtikujDisplayModel : ObservableObject
{
    public string Barkod { get; set; } = string.Empty;
    public string Emertimi { get; set; } = string.Empty;
    public string Njesia { get; set; } = string.Empty;
    public DateTime DataSkadences { get; set; }
    public decimal Cmimi { get; set; }
    public string Lloj { get; set; } = string.Empty;
    public int KaTVSH { get; set; }
    public string Tipi { get; set; } = string.Empty;

    public string KaTVSHText => KaTVSH == 1 ? "Po" : "Jo";
    public string DataSkadencesFormatted => DataSkadences.ToString("dd/MM/yyyy");
    public string CmimiFormatted => Cmimi.ToString("0.00") + " EUR";

    public ArtikujDisplayModel()
    {
    }

    public ArtikujDisplayModel(Artikuj artikuj)
    {
        Barkod = artikuj.Barkod;
        Emertimi = artikuj.Emertimi;
        Njesia = artikuj.Njesia;
        DataSkadences = artikuj.DataSkadences;
        Cmimi = artikuj.Cmimi;
        Lloj = artikuj.Lloj;
        KaTVSH = artikuj.KaTVSH;
        Tipi = artikuj.Tipi;
    }
}