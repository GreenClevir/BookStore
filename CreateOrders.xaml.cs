using Bookstore.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using static System.Reflection.Metadata.BlobBuilder;

namespace Bookstore
{
    /// <summary>
    /// Логика взаимодействия для CreateOrders.xaml
    /// </summary>
    public partial class CreateOrders : Window
    {
        ObservableCollection<Orders>? orders;

        public CreateOrders()
        {
            InitializeComponent();
            LoadBooksFromDatabase();

            ProductsLists.ItemsSource = orders;
        }

        private void LoadBooksFromDatabase()
        {
            using (var context = new BookStoreContext())
            {
                var order = context.Orders.ToList();
                orders = new ObservableCollection<Orders>(order);
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
