using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using GameLauncher.Commands;

namespace GameLauncher.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private string _searchText = "";
        private readonly ObservableCollection<GameViewModel> _games;
        private readonly ObservableCollection<GameViewModel> _filteredGames;

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainWindowViewModel()
        {
            _games = new ObservableCollection<GameViewModel>();
            _filteredGames = new ObservableCollection<GameViewModel>(_games);
            AddGameCommand = new RelayCommand(AddGame);
        }

        public ObservableCollection<GameViewModel> FilteredGames => _filteredGames;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SearchText)));
                    FilterGames();
                }
            }
        }

        public ICommand AddGameCommand { get; }

        private async void AddGame(object? parameter)
        {
            if (parameter is not TopLevel topLevel) return;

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
                    ImagePath = null,
                    FilePath = files[0].Path.AbsolutePath
                };
                _games.Add(new GameViewModel(newGame));
                FilterGames();
            }
        }

        private void FilterGames()
        {
            _filteredGames.Clear();

            if (string.IsNullOrWhiteSpace(_searchText))
            {
                foreach (var game in _games)
                {
                    _filteredGames.Add(game);
                }
            }
            else
            {
                var filtered = _games.Where(g => g.Name != null && g.Name.Contains(_searchText, System.StringComparison.OrdinalIgnoreCase));
                foreach (var game in filtered)
                {
                    _filteredGames.Add(game);
                }
            }
        }
    }
}
