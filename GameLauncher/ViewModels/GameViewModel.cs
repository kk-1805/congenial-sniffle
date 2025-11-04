using System.Diagnostics;
using System.Windows.Input;
using GameLauncher.Commands;

namespace GameLauncher
{
    public class GameViewModel
    {
        private readonly Game _game;

        public GameViewModel(Game game)
        {
            _game = game;
            LaunchGameCommand = new RelayCommand(LaunchGame);
        }

        public string? Name => _game.Name;
        public string? ImagePath => _game.ImagePath;

        public ICommand LaunchGameCommand { get; }

        private void LaunchGame(object? parameter)
        {
            if (!string.IsNullOrEmpty(_game.FilePath))
            {
                Process.Start(new ProcessStartInfo(_game.FilePath) { UseShellExecute = true });
            }
        }
    }
}
