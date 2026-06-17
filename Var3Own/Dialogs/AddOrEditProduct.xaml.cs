using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using Var3Own.Database;

namespace Var3Own.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для AddOrEditProduct.xaml
    /// </summary>
    public partial class AddOrEditProduct : Window
    {
        public Product editingProduct;
        public bool isEdit;
        public string selectedImagePath;
        public string originalImagePath;
        public AddOrEditProduct()
        {
            InitializeComponent();
            isEdit = false;
            DialogNameText.Text = "Создание товара";
            LoadComboBox();
            SetDefaultImage();
        }
        public AddOrEditProduct(Product product)
        {
            InitializeComponent();
            isEdit = true;
            editingProduct = product;
            DialogNameText.Text = "Редактирование товара";
            LoadComboBox();
            LoadProductData();
        }
        private void LoadComboBox()
        {
            try
            {
                var categories = ConnectionDb.db.ProductCategory.ToList();
                CategoryCombo.ItemsSource = categories;
                var manufs = ConnectionDb.db.Manufacturer.ToList
                    ();
                ManufacturerCombo.ItemsSource = manufs;
                var supps = ConnectionDb.db.Supplier.ToList();
                SupplierCombo.ItemsSource = supps;
                var units = ConnectionDb.db.Unit.ToList();
                UnitCombo.ItemsSource = units;



            }

            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetDefaultImage()
        {
            var imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "picture.png");
            if (File.Exists(imagePath))
            {
                LoadImageToControl(imagePath);
            }
        }

        private void LoadImageToControl(string imagePath)
        {
            ProductImage.Source = new BitmapImage(new Uri(imagePath));
        }
        private void LoadProductData()
        {
            if (!isEdit) return;
            try
            {
                ArticleText.Text = editingProduct.article;
                NameText.Text = editingProduct.name;
                DescText.Text = editingProduct.description;
                PriceText.Text = editingProduct.price.ToString();
                DiscountText.Text = editingProduct.discount.ToString();
                InStockText.Text = editingProduct.inStock.ToString();

                SupplierCombo.SelectedItem = ConnectionDb.db.Supplier.FirstOrDefault(x => x.id == editingProduct.supplierId);
                ManufacturerCombo.SelectedItem = ConnectionDb.db.Manufacturer.FirstOrDefault(x => x.id == editingProduct.manufacturerId);
                CategoryCombo.SelectedItem = ConnectionDb.db.ProductCategory.FirstOrDefault(x => x.id == editingProduct.categoryId);
                UnitCombo.SelectedItem = ConnectionDb.db.Unit.FirstOrDefault(x => x.id == editingProduct.unitId);
                if (!string.IsNullOrEmpty(editingProduct.photo))
                {
                    originalImagePath = editingProduct.photo;
                    var imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", editingProduct.photo);
                    if (File.Exists(imagePath))
                    {
                        LoadImageToControl(imagePath);
                    }
                    else
                    {
                        SetDefaultImage();
                    }
                }

            }
            catch
            {
                MessageBox.Show("Ошибка загрузки данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NameText.Text) || string.IsNullOrEmpty(DescText.Text)
                || string.IsNullOrEmpty(ArticleText.Text) || ManufacturerCombo.SelectedItem == null
                || SupplierCombo.SelectedItem == null || UnitCombo.SelectedItem == null || CategoryCombo.SelectedItem == null
                || PriceText.Text.Trim() == string.Empty|| DiscountText.Text==string.Empty||InStockText.Text==string.Empty)
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(!decimal.TryParse(PriceText.Text,out decimal price)|| price <= 0)
            {

                MessageBox.Show("Пожалуйста, введите корректную цену (не может быть отрицательной).",
                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if(!int.TryParse(DiscountText.Text,out int disc)||disc < 0 ||disc > 100)
            {
                MessageBox.Show("Пожалуйста, введите корректную скидку (не может быть отрицательной).",
                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(InStockText.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Пожалуйста, введите корректное количество (не может быть отрицательным).",
                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
             
                return;
            }

            try
            {
                var product = isEdit ? editingProduct : new Product();
                product.article = ArticleText.Text;
                product.name = NameText.Text;
                product.description = DescText.Text;
                product.price = decimal.Parse(PriceText.Text);
                product.discount = int.Parse(DiscountText.Text);
                product.inStock = int.Parse(InStockText.Text);

                var selectedCat = CategoryCombo.SelectedItem as ProductCategory;
                product.categoryId = selectedCat.id;
                var selectedManuf = ManufacturerCombo.SelectedItem as Manufacturer;
                product.manufacturerId= selectedManuf.id;
                var selectedSupp = SupplierCombo.SelectedItem   as Supplier;
                product.supplierId = selectedSupp.id;
                var selectedUnit = UnitCombo.SelectedItem as Unit;
                product.unitId = selectedUnit.id;
                if (!string.IsNullOrEmpty(selectedImagePath))
                {
                    string newImageName = SaveImage(selectedImagePath);
                    if(isEdit&&!string.IsNullOrEmpty(originalImagePath) &&originalImagePath!= newImageName)
                    {
                        DeleteOldImage(originalImagePath);
                    }
                    product.photo = newImageName;

                }
                else if (isEdit&&selectedImagePath==null&&!string.IsNullOrEmpty(originalImagePath))
                {
                    DeleteOldImage(originalImagePath);
                    product.photo = null;
                }
                if (!isEdit)
                {
                    ConnectionDb.db.Product.Add(product);
                }
                ConnectionDb.db.SaveChanges();
                MessageBox.Show(isEdit ? "Товар успешно обновлен" : "Товар успешно создан", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch
            {
                MessageBox.Show($"Ошибка при сохранении товара",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private string SaveImage(string selectedImagePath)
        {
            if (string.IsNullOrEmpty(selectedImagePath))
            {
                return "";
            }
            string folder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            
            }
            var fileName = System.IO.Path.GetFileName(selectedImagePath);
            File.Copy(selectedImagePath, System.IO.Path.Combine(folder, fileName), true);
            return fileName;

        }
        private void AddPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.png;*.jpeg;";
            if (dialog.ShowDialog() == true)
            {
                selectedImagePath = dialog.FileName;
                ProductImage.Source = new BitmapImage(new Uri(selectedImagePath));
            }
        }

        private void DeletePhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            selectedImagePath = null;
            SetDefaultImage();
        }
        private void DeleteOldImage(string imageName)
        {
            try
            {
                string imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", imageName);
                if (File.Exists(imagePath) && imageName != "picture.png")
                {
                    File.Delete(imagePath);
                }
            }
            catch
            {
            }

        }
    }
}
