using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using MinBokhandelApp.ViewModels;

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
                Utgivningsdatum = b.Utgivningsdatum,

                FörfattareNamn = string.Join(
                            Environment.NewLine,
                            b.Författares.Select(f => $"{f.Förnamn} {f.Efternamn}")
                            )
            }).ToList();

            BooksDataGrid.ItemsSource = bookRows;
        }

    }
    
}