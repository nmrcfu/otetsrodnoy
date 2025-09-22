using Microsoft.Extensions.Logging;
using System;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using VadimKornienkoWork.Data;
using VadimKornienkoWork.Models;

namespace VadimKornienkoWork
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnReveal_Click(object sender, RoutedEventArgs e)
        {
            var win = new Window
            {
                Owner = this,
                Title = "Пароль (временный просмотр)",
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new System.Windows.Controls.TextBlock { Text = PwdBox.Password, Padding = new Thickness(12) }
            };
            win.ShowDialog();
        }

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Админ-система. Войдите под учетной записью администратора или техперсонала.", "О системе", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var username = TxtUsername.Text.Trim();
            var pwd = PwdBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using var db = new AppDataContext();
            var hash = HashPassword(pwd);
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == hash);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Logger.Log($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\tLogin\t{user.Role?.Name}\t{user.Username}");
            var main = new MainWindow(user.Id);
            main.Show();
            Close();
        }
    }
}
