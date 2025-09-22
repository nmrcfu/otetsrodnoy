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

namespace VadimKornienkoWork
{
    public partial class InventoryDialog : Window
    {
        public string Title { get => TxtTitle.Text.Trim(); set => TxtTitle.Text = value; }
        public int Quantity { get { if (int.TryParse(TxtQuantity.Text, out var v)) return v; return 0; } set => TxtQuantity.Text = value.ToString(); }

        public InventoryDialog()
        {
            InitializeComponent();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Title)) { MessageBox.Show("Введите название"); return; }
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
