using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using MinBokhandelApp.ViewModels;
using MinBokhandelApp.Models;
using System.Globalization;
using System;
using System.Windows;
using MinBokhandelApp.Data;

namespace MinBokhandelApp;
public partial class BockerPage : Page
{
    public BockerPage()
    {
        InitializeComponent();
        Loaded += async (sender, e) => await LoadBooksAsync();
        BooksDataGrid.SelectionChanged += BooksDataGrid_SelectionChanged;
    }
    private async void BooksDataGrid_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (BooksDataGrid.SelectedItem is not BokRad valdBok)
            return;

        await using var context = MinBokhandelContextFactory.Create();

        var valdBokFranDatabas = await context.Böckers
            .Include(b => b.Författares)
            .FirstOrDefaultAsync(b => b.Isbn13 == valdBok.Isbn13);

        if (valdBokFranDatabas is null)
            return;
        EditTitelTextBox.Text = valdBokFranDatabas.Titel;
        EditIsbnTextBox.Text = valdBokFranDatabas.Isbn13;
        EditSprakTextBox.Text = valdBokFranDatabas.Språk;
        EditSidantalTextBox.Text = valdBokFranDatabas.AntalSidor?.ToString() ?? "";
        EditPrisTextBox.Text = valdBokFranDatabas.Pris.ToString(
        CultureInfo.GetCultureInfo("sv-SE"));
        EditUtgivningsdatumPicker.SelectedDate =
                valdBokFranDatabas.Utgivningsdatum.ToDateTime(TimeOnly.MinValue);
        EditAuthorsListBox.ItemsSource = await context.Författares
            .OrderBy(f => f.Efternamn)
            .ThenBy(f => f.Förnamn)
            .ToListAsync();

        EditAuthorsListBox.SelectedItems.Clear();

        foreach (var forfattare in valdBokFranDatabas.Författares)
        {
            var matchandeForfattare = EditAuthorsListBox.Items
                .Cast<Författare>()
                .FirstOrDefault(f => f.Id == forfattare.Id);

            if (matchandeForfattare != null)
            {
                EditAuthorsListBox.SelectedItems.Add(matchandeForfattare);
            }
        }

    }

    private async Task LoadBooksAsync()
    {
        await using var context = MinBokhandelContextFactory.Create();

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
    private void AddBookButton_Click(object sender, RoutedEventArgs e)
    {
        EditBookPanel.Visibility = System.Windows.Visibility.Collapsed;
        AddBookPanel.Visibility = System.Windows.Visibility.Visible;
    }
    
    private void EditBookButton_Click(object sender, RoutedEventArgs e)
    {
        AddBookPanel.Visibility = System.Windows.Visibility.Collapsed;
        EditBookPanel.Visibility = System.Windows.Visibility.Visible;
    }
   

    private async void DeleteBookButton_Click(object sender, RoutedEventArgs e)
    {
        if (BooksDataGrid.SelectedItem is not BokRad valdBok)
        {
            System.Windows.MessageBox.Show("Markera en bok som du vill ta bort.");
            return;
        }

        var resultat = System.Windows.MessageBox.Show(
            $"Är du säker på att du vill ta bort boken '{valdBok.Titel}'?",
            "Bekräfta borttagning",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (resultat != System.Windows.MessageBoxResult.Yes)
            return;

        try
        {
            await using var context = MinBokhandelContextFactory.Create();
            var bok = await context.Böckers
                  .Include(b => b.Författares)
                  .FirstOrDefaultAsync(b => b.Isbn13 == valdBok.Isbn13);

            if (bok == null)
            {
                System.Windows.MessageBox.Show("Boken hittades inte.");
                return;
            }

            bok.Författares.Clear();
            context.Böckers.Remove(bok);

            await context.SaveChangesAsync();

            System.Windows.MessageBox.Show("Boken har tagits bort!");

            await LoadBooksAsync();
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(
                 ex.InnerException?.Message ?? ex.Message);

        }
    }
    private void CancelEditBookButton_Click(object sender, RoutedEventArgs e)
    {
        EditBookPanel.Visibility = System.Windows.Visibility.Collapsed;
    }
    private async void SaveEditedBookButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EditIsbnTextBox.Text))
        {
            System.Windows.MessageBox.Show("Välj en bok att redigera.");
            return;
        }
        if (string.IsNullOrWhiteSpace(EditTitelTextBox.Text) ||
            string.IsNullOrWhiteSpace(EditSprakTextBox.Text))

        {
            System.Windows.MessageBox.Show("Fyll i titel och språk.");
            return;
        }
        if (!int.TryParse(EditSidantalTextBox.Text, out int antalSidor) || antalSidor <= 0)
        {
            System.Windows.MessageBox.Show("Ange ett giltigt sidantal.");
            return;
        }
        if (!decimal.TryParse(
            EditPrisTextBox.Text,
            System.Globalization.NumberStyles.Number,
            CultureInfo.GetCultureInfo("sv-SE"),
            out decimal pris) || pris < 0)

        {
            System.Windows.MessageBox.Show("Ange ett giltigt pris, till exempel 199,50.");
            return;
        }
        if (EditUtgivningsdatumPicker.SelectedDate == null)
        {
            System.Windows.MessageBox.Show("Välj ett utgivningsdatum.");
            return;
        }
        if (EditAuthorsListBox.SelectedItems.Count == 0)
        {
            System.Windows.MessageBox.Show("Välj minst en författare.");
            return;
        }
        try
        {
            await using var context = MinBokhandelContextFactory.Create();

            var bok = await context.Böckers
                .Include(b => b.Författares)
                .FirstOrDefaultAsync(b => b.Isbn13 == EditIsbnTextBox.Text.Trim());

        if (bok == null)
            {
                System.Windows.MessageBox.Show("Boken hittades inte.");
                return;
            }

            bok.Titel = EditTitelTextBox.Text.Trim();
            bok.Språk = EditSprakTextBox.Text.Trim();
            bok.AntalSidor = antalSidor;
            bok.Pris = pris;
            bok.Utgivningsdatum = DateOnly.FromDateTime(
                EditUtgivningsdatumPicker.SelectedDate.Value);

            var valdaForfattareId = EditAuthorsListBox.SelectedItems
                .Cast<Författare>()
                .Select(f => f.Id)
                .ToList();

            var valdaForfattare = await context.Författares
                .Where(f => valdaForfattareId.Contains(f.Id))
                .ToListAsync();

            bok.Författares = valdaForfattare;

            await context.SaveChangesAsync();

            System.Windows.MessageBox.Show("Boken har uppdaterats!");

            await LoadBooksAsync();

            EditBookPanel.Visibility = System.Windows.Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show("Ett fel uppstod: " + ex.Message);
        }
    }
            
    private void CancelAddBookButton_Click(object sender, RoutedEventArgs e)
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
            await using var context = MinBokhandelContextFactory.Create();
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


