using System.Windows;

namespace MinBokhandelApp
{
    public partial class MainWindow : Window

    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new StartPage());
        }
        private void BockerButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BockerPage());
        }
    
    private void ForfattareButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ForfattarePage());
        }
    }
}