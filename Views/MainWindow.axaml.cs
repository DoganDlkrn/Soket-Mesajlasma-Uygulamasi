using Avalonia.Controls;
using Avalonia.Input;
using SoketMesajlasma.ViewModels;

namespace SoketMesajlasma.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
            
            // Enter tuşu ile mesaj gönder
            var messageTextBox = this.FindControl<TextBox>("MessageTextBox");
            if (messageTextBox != null)
            {
                messageTextBox.KeyDown += (sender, e) =>
                {
                    if (e.Key == Key.Enter && DataContext is MainWindowViewModel vm)
                    {
                        if (vm.SendMessageCommand.CanExecute(null))
                        {
                            vm.SendMessageCommand.Execute(null);
                        }
                        e.Handled = true;
                    }
                };
            }
        }
    }
}

