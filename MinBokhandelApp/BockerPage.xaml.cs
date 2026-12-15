using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using MinBokhandelApp.ViewModels;
using MinBokhandelApp.Models;
using System.Globalization;

namespace MinBokhandelApp
{
    public partial class BockerPage : Page
    {
        public BockerPage()
        {
            InitializeComponent();
            Loaded += async (sender, e) => await LoadBooksAsync();

        }
        private async Task LoadBooksAsync()
        {
            using var context = MinBokhandelApp.Data.MinBokhandelContextFactory.Create();

            var books = await context.Böckers
                .Include(b => b.Författares)
                .ToListAsync();
            var bookRows = books.Select(b => new BokRad
            {
                Isbn13 = b.Isbn13,
                Titel = b.Titel,
                Språk = b.Språk,
                Pris = b.Pris,
                AntalSidor = b.AntalSidor,
                Utgivningsdatum = b.Utgivningsdatum,

                FörfattareNamn = string.Join(
                            Environment.NewLine,
                            b.Författares.Select(f => $"{f.Förnamn} {f.Efternamn}")
                            )
            }).ToList();

            BooksDataGrid.ItemsSource = bookRows;
            AuthorsListBox.ItemsSource = await context.Författares
                 .OrderBy(f => f.Efternamn)
                 .ThenBy(f => f.Förnamn)
                 .ToListAsync();

        }
        private void AddBookButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            AddAuthorPanel.Visibility = System.Windows.Visibility.Collapsed;
            AddBookPanel.Visibility = System.Windows.Visibility.Visible;

        }
        private void AddAuthorButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            AddBookPanel.Visibility = System.Windows.Visibility.Collapsed;
            AddAuthorPanel.Visibility = System.Windows.Visibility.Visible;
        }

        private async void SaveAuthorButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AuthorFirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorLastNameTextBox.Text))
            {
                System.Windows.MessageBox.Show("Fyll i förnamn och efternamn.");
                return;
            }
            if (AuthorBirthDatePicker.SelectedDate == null)
            {
                System.Windows.MessageBox.Show("Välj ett födelsedatum.");
                return;
            }
            try
            {
                using var context = MinBokhandelApp.Data.MinBokhandelContextFactory.Create();

                var nyForfattare = new Författare
                {
                    Förnamn = AuthorFirstNameTextBox.Text.Trim(),
                    Efternamn = AuthorLastNameTextBox.Text.Trim(),
                    Födelsedatum = DateOnly.FromDateTime(
                    AuthorBirthDatePicker.SelectedDate.Value)
                };
                context.Författares.Add(nyForfattare);
                await context.SaveChangesAsync();
                System.Windows.MessageBox.Show("Författaren har sparats!");
await LoadBooksAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Ett fel uppstod: " + ex.Message);
            }
        }

        private void CancelAddBookButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            AddBookPanel.Visibility = System.Windows.Visibility.Collapsed;
            AddBookButton.Visibility = System.Windows.Visibility.Visible;

        }
        private async void SaveBookButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IsbnTextBox.Text) ||
                string.IsNullOrWhiteSpace(TitelTextBox.Text) ||
                string.IsNullOrWhiteSpace(SpråkTextBox.Text))
            {
                System.Windows.MessageBox.Show("Fyll i ISBN, titel och språk.");
                return;
            }
            if (!int.TryParse(SidantalTextBox.Text, out int antalSidor) || antalSidor <= 0)
            {
                System.Windows.MessageBox.Show("Ange ett giltigt sidantal.");
                return;
            }

            if (!decimal.TryParse(
                PrisTextBox.Text,
                System.Globalization.NumberStyles.Number,
                CultureInfo.GetCultureInfo("sv-SE"),
                out decimal pris) || pris < 0)
            {
                System.Windows.MessageBox.Show("Ange ett giltigt pris, till exempel 199,50.");
                return;
            }
            if (UtgivningsdatumPicker.SelectedDate == null)
            {
                System.Windows.MessageBox.Show("Välj ett utgivningsdatum.");
                return;
            }
            if (AuthorsListBox.SelectedItems.Count == 0)
            {
                System.Windows.MessageBox.Show("Välj minst en författare.");
                return;
            }
            try
            {
                using var context = MinBokhandelApp.Data.MinBokhandelContextFactory.Create();
                bool isbnFinns = await context.Böckers
                            .AnyAsync(b => b.Isbn13 == IsbnTextBox.Text.Trim());
                
                if (isbnFinns)
                {
                    System.Windows.MessageBox.Show("Boken finns redan i databasen.");
                    return;
                }
                var valdaForfattare = AuthorsListBox.SelectedItems
                    .Cast<Författare>()
                    .Select(f => f.Id)
                    .ToList();
  
                var forfattare = await context.Författares
                    .Where(f => valdaForfattare.Contains(f.Id))
                    .ToListAsync();

                var nyBok = new Böcker
                {
                    Isbn13 = IsbnTextBox.Text.Trim(),
                    Titel = TitelTextBox.Text.Trim(),
                    Språk = SpråkTextBox.Text.Trim(),
                    AntalSidor = antalSidor,
                    Pris = pris,
                    Utgivningsdatum = DateOnly.FromDateTime(
                        UtgivningsdatumPicker.SelectedDate.Value)
                };
                nyBok.Författares = forfattare;

                context.Böckers.Add(nyBok);
                await context.SaveChangesAsync();
                System.Windows.MessageBox.Show("Boken har sparats!");
                await LoadBooksAsync();
            }
            

            catch (Exception ex)

            {
                System.Windows.MessageBox.Show("Ett fel uppstod: " + ex.Message);
                return;
            }          

        }
    }

}


