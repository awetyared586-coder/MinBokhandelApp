using Microsoft.EntityFrameworkCore;
using MinBokhandelApp.Data;
using MinBokhandelApp.Models;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MinBokhandelApp;

public partial class ForfattarePage : Page
{
    public ForfattarePage()
    {
        InitializeComponent();
        Loaded += async (sender, e) => await LoadAuthorsAsync();

    }
  
    private void AddAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        EditAuthorPanel.Visibility = Visibility.Collapsed;
        AddAuthorPanel.Visibility = Visibility.Visible;
    }

    private async void EditAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        AddAuthorPanel.Visibility = Visibility.Collapsed;
        EditAuthorPanel.Visibility = Visibility.Visible;

        await LoadAuthorsAsync();
    }
    private void EditAuthorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (EditAuthorComboBox.SelectedItem is Författare valdForfattare)
        {
            EditAuthorFirstNameTextBox.Text = valdForfattare.Förnamn;
            EditAuthorLastNameTextBox.Text = valdForfattare.Efternamn;

            EditAuthorBirthDatePicker.SelectedDate =
                valdForfattare.Födelsedatum.ToDateTime(TimeOnly.MinValue);
        }
    }

    private async void SaveAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        if (!HasValidAuthorName(AuthorFirstNameTextBox.Text, AuthorLastNameTextBox.Text))
            return;
        if (!HasValidBirthDate(AuthorBirthDatePicker.SelectedDate))
            return;

        try
        {
            await using var context = MinBokhandelContextFactory.Create();
            var nyForfattare = new Författare
            {
                Förnamn = AuthorFirstNameTextBox.Text.Trim(),
                Efternamn = AuthorLastNameTextBox.Text.Trim(),
                Födelsedatum = DateOnly.FromDateTime(
                     AuthorBirthDatePicker.SelectedDate!.Value)

            };

            context.Författares.Add(nyForfattare);
            await context.SaveChangesAsync();

            MessageBox.Show("Författaren har sparats!");

            AddAuthorPanel.Visibility = Visibility.Collapsed;

            await LoadAuthorsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ett fel uppstod: " + ex.Message);
        }
    }
    private async Task LoadAuthorsAsync()
    {
        await using var context = MinBokhandelContextFactory.Create();
        var forfattare = await context.Författares
            .OrderBy(f => f.Efternamn)
            .ThenBy(f => f.Förnamn)
            .ToListAsync();
        ForfattareDataGrid.ItemsSource = forfattare;
        EditAuthorComboBox.ItemsSource = forfattare;
    }
    private async void SaveEditedAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        if (EditAuthorComboBox.SelectedItem is not Författare valdForfattare)
        {
            MessageBox.Show("Välj en författare att redigera.");
            return;
        }
        if (!HasValidAuthorName(EditAuthorFirstNameTextBox.Text, EditAuthorLastNameTextBox.Text))
            return;
        if (!HasValidBirthDate(EditAuthorBirthDatePicker.SelectedDate))
            return;

        try
        {
            await using var context = MinBokhandelContextFactory.Create();
            var forfattare = await context.Författares
                .FirstOrDefaultAsync(f => f.Id == valdForfattare.Id);

            if (forfattare == null)
            {
                MessageBox.Show("Författaren kunde inte hittas.");
                return;
            }

            forfattare.Förnamn = EditAuthorFirstNameTextBox.Text.Trim();
            forfattare.Efternamn = EditAuthorLastNameTextBox.Text.Trim();
            forfattare.Födelsedatum = DateOnly.FromDateTime(
                EditAuthorBirthDatePicker.SelectedDate!.Value);


            await context.SaveChangesAsync();

            MessageBox.Show("Författaren har uppdaterats!");

            await LoadAuthorsAsync();
            EditAuthorPanel.Visibility = Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ett fel uppstod: " + ex.Message);
        }
    }
    private async void DeleteAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        if (ForfattareDataGrid.SelectedItem is not Författare vald)
        {
            MessageBox.Show("Välj en författare att ta bort.");
            return;
        }

        var svar = MessageBox.Show(
            $"Vill du ta bort {vald.Förnamn} {vald.Efternamn}?",
            "Bekräfta borttagning",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (svar != MessageBoxResult.Yes) return;

        await using var context = MinBokhandelContextFactory.Create();
        var forfattare = await context.Författares
            .Include(f => f.Isbns)
            .FirstOrDefaultAsync(f => f.Id == vald.Id);

        if (forfattare == null) return;

        forfattare.Isbns.Clear();
        context.Författares.Remove(forfattare);

        await context.SaveChangesAsync();
        await LoadAuthorsAsync();

        MessageBox.Show("Författaren har tagits bort!");
    }
    private bool HasValidAuthorName(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName))
        {
            MessageBox.Show("Fyll i förnamn och efternamn.");
            return false;
        }

        return true;
    }
    private bool HasValidBirthDate(DateTime? birthDate)
    {
        if (birthDate == null)
        {
            MessageBox.Show("Välj ett födelsedatum.");
            return false;
        }

        return true;
    }
}