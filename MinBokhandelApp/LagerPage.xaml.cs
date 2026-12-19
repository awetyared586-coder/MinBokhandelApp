using Microsoft.EntityFrameworkCore;
using MinBokhandelApp.Data;
using MinBokhandelApp.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MinBokhandelApp
{
    
    public partial class LagerPage : Page
    {
        public LagerPage()
        {
            InitializeComponent();
            Loaded += async (_, _) =>
            {
                await LoadStoresAsync();
                await LoadBooksAsync();
            };
        }
        private async Task LoadStoresAsync()
        {
            await using var context = MinBokhandelContextFactory.Create();

            ButikComboBox.ItemsSource = await context.Butikers
                .OrderBy(butik => butik.Namn)
                .ToListAsync();
        }
    
    private async Task LoadStockAsync()
        {
            if (ButikComboBox.SelectedItem is not Butiker selectedStore)
                return;
             
            await using var context = MinBokhandelContextFactory.Create();

            LagerDataGrid.ItemsSource = await context.LagerSaldos
                .Where(stock => stock.ButikId == selectedStore.Id)
                .Include(stock => stock.IsbnNavigation)
                .ToListAsync();
        }
    private async void ButikComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadStockAsync();
        }
    
    private async Task LoadBooksAsync()
        {
            await using var context = MinBokhandelContextFactory.Create();

            BokComboBox.ItemsSource = await context.Böckers
                .OrderBy(book => book.Titel)
                .ToListAsync();
        }
        private bool TryGetStockSelection(out Butiker selectedStore, out Böcker selectedBook, out int amount)
        {
            selectedStore = ButikComboBox.SelectedItem as Butiker;
            selectedBook = BokComboBox.SelectedItem as Böcker;
            amount = 0;

            return selectedStore != null &&
                   selectedBook != null &&
                   int.TryParse(AntalTextBox.Text, out amount) &&
                   amount > 0;
        }

        private async void AddToStockButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetStockSelection(out var selectedStore, out var selectedBook, out var amount))
            {
                MessageBox.Show("Välj butik, bok och ange ett giltigt antal.");
                return;
            }

            await using var context = MinBokhandelContextFactory.Create();

            var stock = await context.LagerSaldos.FindAsync(selectedStore.Id, selectedBook.Isbn13);

            if (stock == null)
            {
                context.LagerSaldos.Add(new LagerSaldo
                {
                    ButikId = selectedStore.Id,
                    Isbn = selectedBook.Isbn13,
                    Antal = amount
                });
            }
            else
            {
                stock.Antal += amount;
            }

            await context.SaveChangesAsync();

            AntalTextBox.Clear();
            await LoadStockAsync();

            MessageBox.Show("Böckerna har lagts till i lagret!");
        }
   
    private async void RemoveFromStockButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetStockSelection(out var selectedStore, out var selectedBook, out var amount))
            {
                MessageBox.Show("Välj butik, bok och ange ett giltigt antal.");
                return;
            }

            await using var context = MinBokhandelContextFactory.Create();
            
            var stock = await context.LagerSaldos.FindAsync(selectedStore.Id, selectedBook.Isbn13);

            if (stock == null || stock.Antal < amount)
            {
                MessageBox.Show("Det finns inte tillräckligt många böcker i lagret.");
                return;
            }

            stock.Antal -= amount;

            if (stock.Antal == 0)
                context.LagerSaldos.Remove(stock);

            await context.SaveChangesAsync();

            AntalTextBox.Clear();
            await LoadStockAsync();

            MessageBox.Show("Böckerna har tagits bort från lagret!");
        }
    }
}