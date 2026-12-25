using System.Windows;
using System.Windows.Controls;

namespace TimePickerClockTest
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnThemeChanged(object sender, SelectionChangedEventArgs e) =>
            Application.Current.ThemeMode = new ThemeMode((string)((ComboBoxItem)ThemeBox.SelectedItem).Content);
    }
}
