using DevExpress.Xpf.Core;
using NovelCom2.Models;
using NovelCom2.Services;
using System.Windows;

namespace NovelCom2.Views
{
    public partial class MainWindow : ThemedWindow
    {
        private readonly string currentUser;
        private readonly JsonDataService service = new JsonDataService();
        private Database db;

        public MainWindow(string username)
        {
            InitializeComponent();
            currentUser = username;
            LoadData();
        }

        private void LoadData()
        {
            db = service.Load();
            lstBooks.ItemsSource = db.Books;
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            Book book = new Book
            {
                Name = "Yeni Kitap",
                Author = "Yazar",
                Category = "Roman",
                AddedBy = currentUser
            };

            db.Books.Add(book);
            service.Save(db);
            LoadData();
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            Book book = lstBooks.SelectedItem as Book;
            if (book == null) return;

            if (book.AddedBy != currentUser)
            {
                MessageBox.Show("Sadece kendi eklediğin kitabı silebilirsin.");
                return;
            }

            db.Books.Remove(book);
            service.Save(db);
            LoadData();
        }

        private void lstBooks_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Book book = lstBooks.SelectedItem as Book;
            if (book == null) return;

            txtBookTitle.Text = book.Name;
            txtAuthor.Text = book.Author;
            txtCategory.Text = "Kategori: " + book.Category;

            chkFavorite.IsChecked = book.IsFavorite;
            chkRead.IsChecked = book.IsRead;
            chkToRead.IsChecked = book.IsToRead;

            lstComments.ItemsSource = book.Comments;
        }

        private void StatusChanged(object sender, RoutedEventArgs e)
        {
            Book book = lstBooks.SelectedItem as Book;
            if (book == null) return;

            book.IsFavorite = chkFavorite.IsChecked == true;
            book.IsRead = chkRead.IsChecked == true;
            book.IsToRead = chkToRead.IsChecked == true;

            service.Save(db);
        }

        private void AddComment_Click(object sender, RoutedEventArgs e)
        {
            Book book = lstBooks.SelectedItem as Book;
            if (book == null) return;

            book.Comments.Add(new Comment
            {
                Username = currentUser,
                Text = txtComment.Text,
                Rating = (int)spnRating.Value
            });

            service.Save(db);
            txtComment.Text = "";
            lstComments.Items.Refresh();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}

