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
    public partial class RecordDialog : Window
    {
        public DateTime Date { get => DpDate.SelectedDate ?? DateTime.Now; set => DpDate.SelectedDate = value; }
        public string Note { get => TxtNote.Text.Trim(); set => TxtNote.Text = value; }
        public int RoomId { get => (CmbRooms.SelectedItem as dynamic)?.Id ?? 0; set { } }

        public RecordDialog()
        {
            InitializeComponent();
            LoadRooms();
            DpDate.SelectedDate = DateTime.Now;
        }

        private void LoadRooms()
        {
            using var db = new AppDataContext();
            var rooms = db.Rooms.ToList();
            CmbRooms.ItemsSource = rooms;
            CmbRooms.DisplayMemberPath = "Name";
            if (rooms.Any()) CmbRooms.SelectedIndex = 0;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Note)) { MessageBox.Show("Введите заметку"); return; }
            if (CmbRooms.SelectedItem == null) { MessageBox.Show("Выберите комнату"); return; }
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
