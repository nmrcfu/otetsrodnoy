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
    /// <summary>
    /// Логика взаимодействия для StringDialog.xaml
    /// </summary>
    public partial class StringDialog : Window
    {
        public string Value { get; set; } = "";
        public StringDialog(string title)
        {
            InitializeComponent();
            Title = title;
            TxtValue.Text = Value;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            Value = TxtValue.Text.Trim();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
