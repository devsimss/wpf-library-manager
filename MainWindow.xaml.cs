
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;

namespace LibraryManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            using var db = new LibraryDb();
            db.Database.EnsureCreated(); // basit tutmak için
            Reload();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var title = TitleBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(title)) return;

            using var db = new LibraryDb();
            db.Books.Add(new Book { Title = title });
            db.SaveChanges();
            TitleBox.Text = "";
            Reload();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (BooksList.SelectedItem is Book b)
            {
                using var db = new LibraryDb();
                db.Books.Remove(b);
                db.SaveChanges();
                Reload();
            }
        }

        private void Reload_Click(object sender, RoutedEventArgs e) => Reload();

        private void Reload()
        {
            using var db = new LibraryDb();
            BooksList.ItemsSource = db.Books.AsNoTracking().OrderBy(x => x.Id).ToList();
        }
    }

    public class LibraryDb : DbContext
    {
        public DbSet<Book> Books => Set<Book>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=library.db");
        }
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
    }
}
