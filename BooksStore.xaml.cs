using Bookstore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Bookstore
{
    public partial class BooksStore : Window
    {
        ObservableCollection<Books> books;

        public BooksStore()
        {
            InitializeComponent();

            LoadBooksFromDatabase();

            ProductsList.ItemsSource = books;
        }

        private void LoadBooksFromDatabase()
        {
            using (var context = new BookStoreContext())
            {
                var booksFromDb = context.Books.ToList();
                books = new ObservableCollection<Books>(booksFromDb);
            }
        }

        private void CreateOrder(object sender, RoutedEventArgs e)
        {
            CreateOrders createOrders = new CreateOrders();
            createOrders.Show();
            this.Hide();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                ProductsList.ItemsSource = books;
                return;
            }

            var list = books.Where(p =>
                (p.Title != null && p.Title.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase)) ||
                (p.Description != null && p.Description.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase)) ||
                (p.Artikule != null && p.Artikule.Contains(txtSearch.Text, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            ProductsList.ItemsSource = list;
        }

        private void Asc_Click(object sender, RoutedEventArgs e)
        {
            if (books == null) return;

            var sorted = books.OrderBy(p => p.Price).ToList();
            ProductsList.ItemsSource = new ObservableCollection<Books>(sorted);
        }

        private void Desc_Click(object sender, RoutedEventArgs e)
        {
            if (books == null) return;

            var sorted = books.OrderByDescending(p => p.Price).ToList();
            ProductsList.ItemsSource = new ObservableCollection<Books>(sorted);
        }
    }
}