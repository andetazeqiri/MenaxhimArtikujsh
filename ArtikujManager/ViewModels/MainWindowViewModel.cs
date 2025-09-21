using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArtikujManager.Models;
using ArtikujManager.Services;

namespace ArtikujManager.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DatabaseHelper _databaseHelper;

    [ObservableProperty]
    private string _barkod = string.Empty;

    [ObservableProperty]
    private string _emertimi = string.Empty;

    [ObservableProperty]
    private string _njesia = string.Empty;

    [ObservableProperty]
    private DateTimeOffset? _dataSkadences = DateTimeOffset.Now.AddMonths(6);

    [ObservableProperty]
    private decimal _cmimi = 0.00m;

    [ObservableProperty]
    private bool _isImport = true;

    [ObservableProperty]
    private bool _isVendor = false;

    [ObservableProperty]
    private bool _kaTVSH = false;

    [ObservableProperty]
    private string _tipi = "Ushqimore";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private IBrush _statusMessageColor = Brushes.Green;

    [ObservableProperty]
    private bool _hasStatusMessage = false;

    [ObservableProperty]
    private bool _isEditMode = false;

    [ObservableProperty]
    private string _originalBarkod = string.Empty;

    [ObservableProperty]
    private string _originalEmertimi = string.Empty;

    public List<string> TipiOptions { get; } = new()
    {
        "Ushqimore",
        "Bulmet",
        "Pije",
        "Embelsire"
    };

    public MainWindowViewModel()
    {
        _databaseHelper = new DatabaseHelper();
        
        Task.Run(async () =>
        {
            try
            {
                await _databaseHelper.InitializeDatabaseAsync();
                SetStatusMessage("Databaza u inicializua me sukses!", Brushes.Green);
            }
            catch (Exception ex)
            {
                SetStatusMessage($"Gabim në inicializimin e databazës: {ex.Message}", Brushes.Red);
            }
        });

        PropertyChanged += OnPropertyChanged;
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(IsImport))
        {
            if (IsImport)
                IsVendor = false;
        }
        else if (e.PropertyName == nameof(IsVendor))
        {
            if (IsVendor)
                IsImport = false;
        }
    }

    [RelayCommand]
    private async Task Ruaj()
    {
        try
        {
            SetStatusMessage("Duke ruajtur...", Brushes.Blue);
            
            if (string.IsNullOrWhiteSpace(Barkod))
            {
                SetStatusMessage("Barkodi është i detyrueshëm!", Brushes.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(Emertimi))
            {
                SetStatusMessage("Emërtimi është i detyrueshëm!", Brushes.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(Njesia))
            {
                SetStatusMessage("Njësia është e detyrueshme!", Brushes.Red);
                return;
            }

            if (Cmimi <= 0)
            {
                SetStatusMessage("Çmimi duhet të jetë më i madh se 0!", Brushes.Red);
                return;
            }

            if (DataSkadences == null || DataSkadences.Value.Date < DateTime.Today)
            {
                SetStatusMessage("Data e skadences nuk mund të jetë në të kaluarën!", Brushes.Red);
                return;
            }

            
            if (!IsEditMode || (IsEditMode && Barkod.Trim() != OriginalBarkod))
            {
                if (await _databaseHelper.ExistsByBarkodAsync(Barkod.Trim()))
                {
                    SetStatusMessage("Një artikull me këtë barkod ekziston tashmë!", Brushes.Red);
                    return;
                }
            }

            if (!IsEditMode || (IsEditMode && Emertimi.Trim() != OriginalEmertimi))
            {
                if (await _databaseHelper.ExistsByEmrimiAsync(Emertimi.Trim()))
                {
                    SetStatusMessage("Një artikull me këtë emër ekziston tashmë!", Brushes.Red);
                    return;
                }
            }

            var artikuj = new Artikuj
            {
                Barkod = Barkod.Trim(),
                Emertimi = Emertimi.Trim(),
                Njesia = Njesia.Trim(),
                DataSkadences = DataSkadences?.DateTime ?? DateTime.Now.AddMonths(6),
                Cmimi = Cmimi,
                Lloj = IsImport ? "I" : "V",
                KaTVSH = KaTVSH ? 1 : 0,
                Tipi = Tipi
            };

            if (!artikuj.IsValid())
            {
                SetStatusMessage("Të dhënat nuk janë të vlefshme!", Brushes.Red);
                return;
            }

            var success = await _databaseHelper.SaveOrUpdateArtikujAsync(artikuj);

            if (success)
            {
                SetStatusMessage("Artikulli u ruajt me sukses!", Brushes.Green);
                
                await Task.Delay(1000); 
                Pastro();
            }
            else
            {
                SetStatusMessage("Gabim gjatë ruajtjes së artikullit!", Brushes.Red);
            }
        }
        catch (Exception ex)
        {
            SetStatusMessage($"Gabim: {ex.Message}", Brushes.Red);
        }
    }

    [RelayCommand]
    private async Task Kerko()
    {
        try
        {
            var searchWindow = new Views.SearchWindow();
            var searchViewModel = new SearchWindowViewModel(_databaseHelper);
            searchWindow.DataContext = searchViewModel;

            searchViewModel.ArticleSelected += OnArticleSelected;

            if (App.MainWindow != null)
            {
                await searchWindow.ShowDialog(App.MainWindow);
            }
        }
        catch (Exception ex)
        {
            SetStatusMessage($"Gabim gjatë hapjes së dritares së kërkimit: {ex.Message}", Brushes.Red);
        }
    }

    [RelayCommand]
    private async Task Fshi()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Barkod))
            {
                SetStatusMessage("Shkruani barkodin e artikullit që doni të fshini!", Brushes.Red);
                return;
            }

            var existing = await _databaseHelper.GetArtikujByBarkodAsync(Barkod.Trim());
            if (existing == null)
            {
                SetStatusMessage("Artikulli me këtë barkod nuk ekziston!", Brushes.Red);
                return;
            }

            var result = await ShowConfirmationDialog($"A jeni i sigurt që doni të fshini artikullin '{existing.Emertimi}'?");
            
            if (result)
            {
                var success = await _databaseHelper.DeleteArtikujAsync(Barkod.Trim());
                
                if (success)
                {
                    SetStatusMessage("Artikulli u fshi me sukses!", Brushes.Green);
                    Pastro(); 
                }
                else
                {
                    SetStatusMessage("Gabim gjatë fshirjes së artikullit!", Brushes.Red);
                }
            }
        }
        catch (Exception ex)
        {
            SetStatusMessage($"Gabim: {ex.Message}", Brushes.Red);
        }
    }

    [RelayCommand]
    private void Pastro()
    {
        
        IsEditMode = false;
        OriginalBarkod = string.Empty;
        OriginalEmertimi = string.Empty;
        
        Barkod = string.Empty;
        Emertimi = string.Empty;
        Njesia = string.Empty;
        DataSkadences = DateTimeOffset.Now.AddMonths(6);
        Cmimi = 0.00m;
        IsImport = true;
        IsVendor = false;
        KaTVSH = false;
        Tipi = "Ushqimore";
        
        SetStatusMessage("Formulari u pastrua!", Brushes.Blue);
    }

    [RelayCommand]
    private void Dil()
    {
        App.MainWindow?.Close();
    }

    private void OnArticleSelected(Artikuj artikuj)
    {
        
        IsEditMode = true;
        OriginalBarkod = artikuj.Barkod;
        OriginalEmertimi = artikuj.Emertimi;
        
        Barkod = artikuj.Barkod;
        Emertimi = artikuj.Emertimi;
        Njesia = artikuj.Njesia;
        DataSkadences = new DateTimeOffset(artikuj.DataSkadences);
        Cmimi = artikuj.Cmimi;
        IsImport = artikuj.Lloj == "I";
        IsVendor = artikuj.Lloj == "V";
        KaTVSH = artikuj.KaTVSH == 1;
        Tipi = artikuj.Tipi;

        SetStatusMessage($"Artikulli '{artikuj.Emertimi}' u ngarkua për ndryshim!", Brushes.Blue);
    }

    private void SetStatusMessage(string message, IBrush color)
    {
        StatusMessage = message;
        StatusMessageColor = color;
        HasStatusMessage = !string.IsNullOrWhiteSpace(message);

       
        Task.Delay(5000).ContinueWith(_ =>
        {
            StatusMessage = string.Empty;
            HasStatusMessage = false;
        });
    }

    private async Task<bool> ShowConfirmationDialog(string message)
    {
        if (App.MainWindow != null)
        {
            return await Views.ConfirmationDialog.ShowAsync(App.MainWindow, message);
        }
        return false;
    }
}
