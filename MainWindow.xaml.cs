using Bookstore.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bookstore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = textBoxLogin.Text;
            string password = textBoxPassword.Text;

            using(BookStoreContext db = new BookStoreContext())
            {
                var userVerification = db.Buyers.SingleOrDefault(u => u.Login == login && u.Password == password);
                if (userVerification != null)
                { 
                    BooksStore booksStore = new BooksStore();
                    booksStore.Show();
                    this.Hide();
                }
                else { MessageBox.Show("Данные введены неверно!"); }
                if(login == "admin")
                {
                    AddBook addBook = new AddBook();
                    addBook.Show();
                    this.Hide();
                }
            }
        }
    }
}