using DevExpress.Xpf.Core;
using System.Linq;
using System.Windows;
using NovelCom2.Helpers;
using NovelCom2.Models;

namespace NovelCom2.Views
{
    public partial class RegisterWindow : ThemedWindow
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;
            string passwordRepeat = txtPasswordRepeat.Password;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(passwordRepeat))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            if (password != passwordRepeat)
            {
                MessageBox.Show("Şifreler uyuşmuyor.");
                return;
            }

            var users = JsonHelper.LoadUsers();

            if (users.Any(u => u.Username == username))
            {
                MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor.");
                return;
            }

            users.Add(new User
            {
                Username = username,
                Password = password
            });

            JsonHelper.SaveUsers(users);

            MessageBox.Show("Kayıt başarılı. Giriş yapabilirsiniz.");

            LoginWindow login = new LoginWindow();
            login.Show();
            Close();
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            Close();
        }
    }
}
