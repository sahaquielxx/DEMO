using ChudoShoesApp.Helpers;
using ChudoShoesApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChudoShoesApp
{
    /// <summary>
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        private ChudoShoesContext _db = new ChudoShoesContext();
        private MessageHelper _mh = new MessageHelper();

        public CatalogWindow()
        {
            InitializeComponent();
            LoadCatalog();
        }
        public CatalogWindow(User user) 
        {
            InitializeComponent();
            LoadCatalog();
        }

        private void LoadCatalog()
        {
            ProductList.ItemsSource = _db.Products
                .Include(p => p.IdProducerNavigation)
                .Include(p => p.IdCategoryNavigation)
                .Include(p => p.StockItems)
                .Include(p => p.OrderItems)
                .Include("OrderItem.IdOrderNavigation")
                .ToList();
        }
    }
}
