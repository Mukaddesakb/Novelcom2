using DevExpress.Xpf.Core;
using System.Collections.Generic;
using System.Windows;
using NovelCom2.Helpers;
using NovelCom2.Models;

namespace NovelCom2.Views
{
    public partial class CommentsWindow : ThemedWindow
    {
        private List<Comment> comments;

        public CommentsWindow()
        {
            InitializeComponent();
            LoadComments();
        }

        private void LoadComments()
        {
            comments = JsonCommentHelper.LoadComments();
            lstComments.ItemsSource = comments;
        }

        private void Favorite_Click(object sender, RoutedEventArgs e)
        {
            Comment comment = (sender as FrameworkElement)?.DataContext as Comment;
            if (comment == null) return;

            comment.IsFavorite = !comment.IsFavorite;
            JsonCommentHelper.SaveComments(comments);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Comment comment = (sender as FrameworkElement)?.DataContext as Comment;
            if (comment == null) return;

            if (comment.Username != SessionHelper.CurrentUser.Username)
            {
                MessageBox.Show("Sadece kendi yorumunu silebilirsin.");
                return;
            }

            if (MessageBox.Show("Bu yorumu silmek istiyor musun?",
                                "Onay",
                                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                comments.Remove(comment);
                JsonCommentHelper.SaveComments(comments);
                LoadComments();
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
