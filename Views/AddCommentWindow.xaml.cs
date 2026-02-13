using DevExpress.Xpf.Core;
using System;
using System.Windows;
using System.Windows.Controls;
using NovelCom2.Models;
using NovelCom2.Helpers;

namespace NovelCom2.Views
{
    public partial class AddCommentWindow : ThemedWindow
    {
        private int selectedRating = 0;

        public AddCommentWindow()
        {
            InitializeComponent();
        }

        // ⭐ YILDIZ TIKLAMA
        private void Star_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button star)
            {
                selectedRating = int.Parse(star.Name.Replace("Star", ""));
                UpdateStars();
            }
        }

        private void UpdateStars()
        {
            Star1.Content = selectedRating >= 1 ? "★" : "☆";
            Star2.Content = selectedRating >= 2 ? "★" : "☆";
            Star3.Content = selectedRating >= 3 ? "★" : "☆";
            Star4.Content = selectedRating >= 4 ? "★" : "☆";
            Star5.Content = selectedRating >= 5 ? "★" : "☆";
        }

        // 💾 KAYDET
        private void SaveComment_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCategory.EditValue == null ||
                string.IsNullOrWhiteSpace(txtBookName.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtComment.Text) ||
                selectedRating == 0)
            {
                MessageBox.Show("Tüm alanları doldur ve puan ver.");
                return;
            }

            Comment comment = new Comment
            {
                BookName = txtBookName.Text,
                Author = txtAuthor.Text,
                Category = cmbCategory.EditValue.ToString(),
                Text = txtComment.Text,
                Rating = selectedRating,

                // 🔥 ASIL DÜZELTME BURADA
                Username = SessionHelper.CurrentUser.Username,

                IsFavorite = false,
                Date = DateTime.Now
            };

            JsonCommentHelper.AddComment(comment);

            MessageBox.Show("Yorum kaydedildi ✔");

            ClearForm(); // ekran kapanmaz
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            DashboardWindow dashboard = new DashboardWindow();
            dashboard.Show();
            this.Close();
        }

        private void ClearForm()
        {
            cmbCategory.EditValue = null;
            txtBookName.Text = "";
            txtAuthor.Text = "";
            txtComment.Text = "";
            selectedRating = 0;
            UpdateStars();
        }
    }
}
