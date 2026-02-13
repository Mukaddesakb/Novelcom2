using DevExpress.Xpf.Core;
using System.Windows;
using NovelCom2.Helpers;


namespace NovelCom2.Views
{
    public partial class DashboardWindow : ThemedWindow
    {
        public DashboardWindow()
        {
            InitializeComponent();
        }

        private void Comments_Click(object sender, RoutedEventArgs e)
        {
            CommentsWindow window = new CommentsWindow();
            window.Show();
            Close();
        }

        private void AddComment_Click(object sender, RoutedEventArgs e)
        {
            AddCommentWindow window = new AddCommentWindow();
            window.Show();
            Close();
        }

        private void Favorites_Click(object sender, RoutedEventArgs e)
        {
            FavoritesWindow window = new FavoritesWindow();
            window.Show();
            Close();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            SessionHelper.CurrentUser = null;

            LoginWindow login = new LoginWindow();
            login.Show();
            Close();
        }
    }
}
