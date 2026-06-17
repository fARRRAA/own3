using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xaml;
using Var3Own.Database;
using Var3Own.Dialogs;

namespace Var3Own.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        private List<Product> allProducts;
        private List<Product> filteredProducts;
        public AdminPage()
        {
            InitializeComponent();
            LoadProducts();
            LoadManufactures();
            LoadOrders();
        }
        private void LoadManufactures()
        {
            try
            {
                var manufs = ConnectionDb.db.Manufacturer.ToList();
                var all = new Manufacturer { id = 0, name = "Все производители" };
                manufs.Insert(0, all);
                ManufacturerCombo.ItemsSource = manufs;
                ManufacturerCombo.SelectedIndex = 0;
            }
            catch
            {
                MessageBox.Show("произошла ошибка при попытке вывода произв-й", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void LoadOrders()
        {
            try
            {
                var orders = ConnectionDb.db.Order.Include(x => x.OrderStatus).Include(x => x.PickupPoint).Include(x => x.PickupPoint.Street).Include(x => x.PickupPoint.Street.City).ToList();
                OrderList.ItemsSource = orders;
            }
            catch
            {
                MessageBox.Show("произошла ошибка при попытке вывода данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void LoadProducts()
        {
            try
            {
                var products = ConnectionDb.db.Product.Include(x => x.ProductCategory).Include(x => x.Manufacturer).Include(x => x.Supplier)
                .Include(x => x.Unit).ToList();
                allProducts = products;
                filteredProducts = products;
                ProductsControl.ItemsSource = allProducts;
            }
            catch
            {
                MessageBox.Show("произошла ошибка при попытке вывода продуктов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ApplyFilters()
        {
            var filtered = new List<Product>(allProducts);
            var selectedManuf = ManufacturerCombo.SelectedItem as Manufacturer;
            if (selectedManuf != null && selectedManuf.id != 0)
            {
                filtered = filtered.Where(x => x.manufacturerId == selectedManuf.id).ToList();
            }
            string searchText = SearchBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(x =>
                x.name.ToLower().Contains(searchText)
                || x.description.ToLower().Contains(searchText)
                || x.article.ToLower().Contains(searchText)
                || x.Manufacturer.name.ToLower().Contains(searchText)
                || x.Supplier.name.ToLower().Contains(searchText)
                || x.ProductCategory.name.ToLower().Contains(searchText)
                ).ToList();
            }
            var sort = SortCombo.SelectedIndex;
            switch (sort)
            {
                case 1:
                    filtered = filtered.OrderBy(x => x.finalPrice).ToList();
                    break;
                case 2:
                    filtered = filtered.OrderByDescending(x => x.finalPrice).ToList(); break;
                case 3: filtered = filtered.OrderBy(x => x.discount).ToList(); break;
                case 4: filtered = filtered.OrderByDescending(x => x.discount).ToList(); break;
                case 5: filtered = filtered.OrderBy(x => x.inStock).ToList(); break;
                case 6: filtered = filtered.OrderByDescending(x => x.inStock).ToList(); break;
            }
            ProductsControl.ItemsSource = filtered;

            //< ComboBoxItem Content = "По умолчанию" IsSelected = "True" />
            //                            < ComboBoxItem Content = "Цена (возрастание)" />
            //                            < ComboBoxItem Content = "Цена (убывание)" />
            //                            < ComboBoxItem Content = "Скидка (возрастание)" />
            //                            < ComboBoxItem Content = "Скидка (убывание)" />
            //                            < ComboBoxItem Content = "Количество на складе (возрастание)" />
            //                            < ComboBoxItem Content = "Количество на складе (убывание)" />
        }
        private void deleteProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Product product)
            {
                var ordersWithProduct = ConnectionDb.db.ProductOrder.Where(x => x.productId == product.id).ToList();
                if (ordersWithProduct.Any())
                {
                    MessageBox.Show("товар который есть в заказе удалить нельзя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var res = MessageBox.Show("удалить товар?", "portijdf", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    var prod = ConnectionDb.db.Product.Find(product.id);
                    if (prod != null)
                    {
                        try
                        {
                            ConnectionDb.db.Product.Remove(prod);
                            ConnectionDb.db.SaveChanges();
                            LoadProducts();
                        }
                        catch
                        {
                            MessageBox.Show("ошибка удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                        }

                    }
                }
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }

        private void ManufacturerCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (allProducts != null)
            {
                ApplyFilters();
            }
        }

        private void AddProductBtn_Click(object sender, RoutedEventArgs e)
        {
            var addeditdialog = new AddOrEditProduct();
            if (addeditdialog.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void ProductsControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is Product product)
            {
                var addeditdialog = new AddOrEditProduct(product);
                if (addeditdialog.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void deleteOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Order order)
            {
                var res = MessageBox.Show("del", "del", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {

                    try
                    {
                        var orderDelete = ConnectionDb.db.Order.Find(order.id);
                        if (orderDelete != null)
                        {
                            ConnectionDb.db.Order.Remove(orderDelete);
                            ConnectionDb.db.SaveChanges();
                            LoadOrders();
                            MessageBox.Show("deleted", "del", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("ошибка удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);



                    }
                }

            }
        }

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var addeditOrder = new AddOrEditOrder();

            if (addeditOrder.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void Border_MouseLeftButtonDown_1(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is Order order)
            {
                var addeditOrder = new AddOrEditOrder(order);

                if (addeditOrder.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }

        }
    }
}
