using DevExpress.Xpf.Core;
using System.Linq;
using System.Windows;
using NovelCom2.Helpers;
using NovelCom2.Models;

namespace NovelCom2.Views
{
    public partial class LoginWindow : ThemedWindow
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var users = JsonHelper.LoadUsers();

            var user = users.FirstOrDefault(u =>
                u.Username == txtUsername.Text &&
                u.Password == txtPassword.Password);

            if (user == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı");
                return;
            }

            // 🔥 DOĞRU ATAMA
            SessionHelper.CurrentUser = user;

            DashboardWindow dashboard = new DashboardWindow();
            dashboard.Show();
            Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow register = new RegisterWindow();
            register.Show();
            Close();
        }
    }
}
