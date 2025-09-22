using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using VadimKornienkoWork.Data;
using VadimKornienkoWork.Models;

namespace VadimKornienkoWork
{
    public partial class MainWindow : Window
    {
        private readonly int _currentUserId;
        private User? _currentUser;

        public MainWindow(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            using var db = new AppDataContext();
            _currentUser = db.Users.Include(u => u.Role).FirstOrDefault(u => u.Id == _currentUserId);
            TxtCurrentUser.Text = _currentUser != null ? $"{_currentUser.FullName} ({_currentUser.Role?.Name})" : "Гость";
            TxtRoleInfo.Text = _currentUser?.Role != null ? $"Роль: {_currentUser.Role.Name}" : "";
            NavList.SelectedIndex = 0;
            ApplyRoleRestrictions();
            LoadSection("Workers");
        }

        private void ApplyRoleRestrictions()
        {
            var role = _currentUser?.Role?.Name ?? "";
            if (role.Contains("обслуж"))
            {
                NavList.Items.RemoveAt(1);
                BtnDelete.IsEnabled = false;
            }
        }

        private string GetSelectedSection()
        {
            if (NavList.SelectedItem is ListBoxItem it)
                return it.Tag?.ToString() ?? it.Content.ToString();
            return "Workers";
        }

        private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadSection(GetSelectedSection());
        }

        private void LoadSection(string section, string? filter = null)
        {
            TxtSectionTitle.Text = section;
            using var db = new AppDataContext();
            switch (section)
            {
                case "Workers":
                    MainGrid.ItemsSource = string.IsNullOrWhiteSpace(filter)
                        ? db.Workers.ToList()
                        : db.Workers.Where(w => w.Name.Contains(filter)).ToList();
                    break;
                case "Users":
                    MainGrid.ItemsSource = string.IsNullOrWhiteSpace(filter)
                        ? db.Users.Include(u => u.Role).ToList()
                        : db.Users.Include(u => u.Role).Where(u => u.Username.Contains(filter) || u.FullName.Contains(filter)).ToList();
                    break;
                case "Rooms":
                    MainGrid.ItemsSource = string.IsNullOrWhiteSpace(filter)
                        ? db.Rooms.ToList()
                        : db.Rooms.Where(r => r.Name.Contains(filter)).ToList();
                    break;
                case "Inventory":
                    MainGrid.ItemsSource = string.IsNullOrWhiteSpace(filter)
                        ? db.Inventory.ToList()
                        : db.Inventory.Where(i => i.Title.Contains(filter)).ToList();
                    break;
                case "Records":
                    MainGrid.ItemsSource = string.IsNullOrWhiteSpace(filter)
                        ? db.Records.Include(r => r.Room).ToList()
                        : db.Records.Include(r => r.Room).Where(r => r.Note.Contains(filter)).ToList();
                    break;
                default:
                    MainGrid.ItemsSource = null;
                    break;
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
            => LoadSection(GetSelectedSection());

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
            => LoadSection(GetSelectedSection(), TxtSearch.Text.Trim());

        private object? GetSelectedEntity() => MainGrid.SelectedItem;

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var section = GetSelectedSection();
            switch (section)
            {
                case "Workers":
                    var wd = new WorkerDialog();
                    if (wd.ShowDialog() == true)
                    {
                        using var db = new AppDataContext();
                        db.Workers.Add(new Worker { Name = wd.Name, Position = wd.Position });
                        db.SaveChanges();
                    }
                    break;
                case "Users":
                    var ud = new UserDialog();
                    if (ud.ShowDialog() == true)
                    {
                        using var db = new AppDataContext();
                        db.Users.Add(new User { Username = ud.Username, PasswordHash = ud.Password, FullName = ud.FullName, RoleId = ud.RoleId });
                        db.SaveChanges();
                    }
                    break;
                case "Rooms":
                    var rd = new StringDialog("Название комнаты");
                    if (rd.ShowDialog() == true)
                    {
                        using var db = new AppDataContext();
                        db.Rooms.Add(new Room { Name = rd.Value });
                        db.SaveChanges();
                    }
                    break;
                case "Inventory":
                    var invd = new InventoryDialog();
                    if (invd.ShowDialog() == true)
                    {
                        using var db = new AppDataContext();
                        db.Inventory.Add(new Inventory { Title = invd.Title, Quantity = invd.Quantity });
                        db.SaveChanges();
                    }
                    break;
                case "Records":
                    var rcd = new RecordDialog();
                    if (rcd.ShowDialog() == true)
                    {
                        using var db = new AppDataContext();
                        db.Records.Add(new Record { Date = rcd.Date, Note = rcd.Note, RoomId = rcd.RoomId });
                        db.SaveChanges();
                    }
                    break;
            }
            LoadSection(GetSelectedSection());
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var section = GetSelectedSection();
            var selected = GetSelectedEntity();
            if (selected == null) { MessageBox.Show("Выберите элемент"); return; }

            switch (section)
            {
                case "Workers":
                    if (selected is Worker w)
                    {
                        var dlg = new WorkerDialog { Name = w.Name, Position = w.Position };
                        if (dlg.ShowDialog() == true)
                        {
                            using var db = new AppDataContext();
                            var item = db.Workers.Find(w.Id);
                            if (item != null) { item.Name = dlg.Name; item.Position = dlg.Position; db.SaveChanges(); }
                        }
                    }
                    break;
                case "Users":
                    if (selected is User u)
                    {
                        var dlg = new UserDialog { Username = u.Username, FullName = u.FullName, RoleId = u.RoleId };
                        if (dlg.ShowDialog() == true)
                        {
                            using var db = new AppDataContext();
                            var item = db.Users.Find(u.Id);
                            if (item != null)
                            {
                                item.Username = dlg.Username;
                                item.FullName = dlg.FullName;
                                item.RoleId = dlg.RoleId;
                                if (!string.IsNullOrEmpty(dlg.Password)) item.PasswordHash = dlg.Password;
                                db.SaveChanges();
                            }
                        }
                    }
                    break;
                case "Rooms":
                    if (selected is Room r)
                    {
                        var dlg = new StringDialog("Название комнаты") { Value = r.Name };
                        if (dlg.ShowDialog() == true)
                        {
                            using var db = new AppDataContext();
                            var item = db.Rooms.Find(r.Id);
                            if (item != null) { item.Name = dlg.Value; db.SaveChanges(); }
                        }
                    }
                    break;
                case "Inventory":
                    if (selected is Inventory i)
                    {
                        var dlg = new InventoryDialog { Title = i.Title, Quantity = i.Quantity };
                        if (dlg.ShowDialog() == true)
                        {
                            using var db = new AppDataContext();
                            var item = db.Inventory.Find(i.Id);
                            if (item != null) { item.Title = dlg.Title; item.Quantity = dlg.Quantity; db.SaveChanges(); }
                        }
                    }
                    break;
                case "Records":
                    if (selected is Record rec)
                    {
                        var dlg = new RecordDialog { Date = rec.Date, Note = rec.Note, RoomId = rec.RoomId };
                        if (dlg.ShowDialog() == true)
                        {
                            using var db = new AppDataContext();
                            var item = db.Records.Find(rec.Id);
                            if (item != null) { item.Date = dlg.Date; item.Note = dlg.Note; item.RoomId = dlg.RoomId; db.SaveChanges(); }
                        }
                    }
                    break;
            }
            LoadSection(GetSelectedSection());
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var section = GetSelectedSection();
            var selected = GetSelectedEntity();
            if (selected == null) { MessageBox.Show("Выберите элемент"); return; }
            if (MessageBox.Show("Подтвердить удаление?", "Удалить", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            using var db = new AppDataContext();
            switch (section)
            {
                case "Workers":
                    if (selected is Worker w) { var item = db.Workers.Find(w.Id); if (item != null) db.Workers.Remove(item); }
                    break;
                case "Users":
                    if (selected is User u) { var item = db.Users.Find(u.Id); if (item != null) db.Users.Remove(item); }
                    break;
                case "Rooms":
                    if (selected is Room r) { var item = db.Rooms.Find(r.Id); if (item != null) db.Rooms.Remove(item); }
                    break;
                case "Inventory":
                    if (selected is Inventory i) { var item = db.Inventory.Find(i.Id); if (item != null) db.Inventory.Remove(item); }
                    break;
                case "Records":
                    if (selected is Record rec) { var item = db.Records.Find(rec.Id); if (item != null) db.Records.Remove(item); }
                    break;
            }
            db.SaveChanges();
            LoadSection(GetSelectedSection());
        }
    }
}
