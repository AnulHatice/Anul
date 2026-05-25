using System;
using System.Windows;
using System.Windows.Controls;

namespace modul10_2
{
    public partial class MainWindow : Window
    {
        NorthwindDataContext context = new NorthwindDataContext();

        public MainWindow()
        {
            InitializeComponent();

            dataGrid1.ItemsSource = context.Categories;

            dataGrid1.SelectionChanged += DataGrid1_SelectionChanged;
        }

        private void DataGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            grid1.DataContext = dataGrid1.SelectedItem;
        }
    }
}