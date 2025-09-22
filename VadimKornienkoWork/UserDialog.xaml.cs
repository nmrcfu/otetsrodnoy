using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VadimKornienkoWork.Data;

namespace VadimKornienkoWork
{
    public partial class UserDialog : Window
    {
        public string Username { get => TxtLogin.Text.Trim(); set => TxtLogin.Text = value; }
        public string Password { get => Pwd.Password; set => Pwd.Password = value; }
        public string FullName { get => TxtFullName.Text.Trim(); set => TxtFullName.Text = value; }
        public int RoleId { get => (CmbRoles.SelectedItem as dynamic)?.Id ?? 0; set { } }

        public UserDialog()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            using var db = new AppDataContext();
            var roles = db.Roles.ToList();
            CmbRoles.ItemsSource = roles;
            CmbRoles.DisplayMemberPath = "Name";
            CmbRoles.SelectedIndex = 0;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(FullName)) { MessageBox.Show("Заполните обязательные поля"); return; }
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
