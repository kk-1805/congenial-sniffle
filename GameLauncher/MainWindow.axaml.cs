using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace GameLauncher;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Game> _games;
    private readonly ObservableCollection<Game> _filteredGames;

    public MainWindow()
    {
        InitializeComponent();

        _games = new ObservableCollection<Game>
        {
            new Game { Name = "Game 1", ImagePath = "Assets/game1.png" },
            new Game { Name = "Game 2", ImagePath = "Assets/game2.png" },
            new Game { Name = "Game 3", ImagePath = "Assets/game3.png" },
        };

        _filteredGames = new ObservableCollection<Game>(_games);

        var gameItemsControl = this.FindControl<ItemsControl>("GameItemsControl");
        if (gameItemsControl != null)
        {
            gameItemsControl.ItemsSource = _filteredGames;
        }
    }

    public async void AddGameButton_Click(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select Game Executable",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Executable Files") { Patterns = new[] { "*.exe", "*.sh" } },
                new FilePickerFileType("All Files") { Patterns = new[] { "*" } }
            }
        });

        if (files.Count >= 1)
        {
            var newGame = new Game
            {
                Name = Path.GetFileNameWithoutExtension(files[0].Path.AbsolutePath),
                ImagePath = "Assets/default_game_icon.png" // Placeholder for a default icon
            };
            _games.Add(newGame);
            SearchTextBox_TextChanged(this.FindControl<TextBox>("SearchTextBox"), null);
        }
    }

    public void SearchTextBox_TextChanged(object? sender, TextChangedEventArgs? e)
    {
        var searchTextBox = (TextBox)sender!;
        var searchText = searchTextBox.Text;

        _filteredGames.Clear();

        if (string.IsNullOrWhiteSpace(searchText))
        {
            foreach (var game in _games)
            {
                _filteredGames.Add(game);
            }
        }
        else
        {
            var filtered = _games.Where(g => g.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
            foreach (var game in filtered)
            {
                _filteredGames.Add(game);
            }
        }
    }
}
