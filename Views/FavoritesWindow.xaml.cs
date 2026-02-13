using DevExpress.Xpf.Core;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NovelCom2.Helpers;
using NovelCom2.Models;

namespace NovelCom2.Views
{
    public partial class FavoritesWindow : ThemedWindow
    {
        private List<Comment> favorites;

        public FavoritesWindow()
        {
            InitializeComponent();
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            favorites = JsonCommentHelper.LoadComments()
                        .Where(c => c.IsFavorite)
                        .ToList();

            lstFavorites.ItemsSource = favorites;
        }

        private void RemoveFavorite_Click(object sender, RoutedEventArgs e)
        {
            Comment comment = (sender as FrameworkElement)?.DataContext as Comment;
            if (comment == null) return;

            var allComments = JsonCommentHelper.LoadComments();
            var target = allComments.FirstOrDefault(c =>
                c.BookName == comment.BookName &&
                c.Username == comment.Username &&
                c.Text == comment.Text);

            if (target != null)
            {
                target.IsFavorite = false;
                JsonCommentHelper.SaveComments(allComments);
                LoadFavorites();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            DashboardWindow dashboard = new DashboardWindow();
            dashboard.Show();
            Close();
        }
    }
}
