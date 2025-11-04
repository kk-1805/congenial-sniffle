using Avalonia.Controls;
using GameLauncher.ViewModels;

namespace GameLauncher
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }

        protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            var addButton = this.FindControl<Button>("AddGameButton");
            if (addButton != null && DataContext is MainWindowViewModel vm)
            {
                addButton.Command = vm.AddGameCommand;
                addButton.CommandParameter = TopLevel.GetTopLevel(this);
            }
        }
    }
}
