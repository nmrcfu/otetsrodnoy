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
    public partial class WorkerDialog : Window
    {
        public string Name { get => TxtName.Text.Trim(); set => TxtName.Text = value; }
        public string Position { get => TxtPosition.Text.Trim(); set => TxtPosition.Text = value; }

        public WorkerDialog()
        {
            InitializeComponent();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Name)) { MessageBox.Show("Заполните ФИО"); return; }
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
