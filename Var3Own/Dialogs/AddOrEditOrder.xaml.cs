using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using Var3Own.Database;

namespace Var3Own.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для AddOrEditOrder.xaml
    /// </summary>
    public partial class AddOrEditOrder : Window
    {
        private Order editingOrder;
        private bool isEdit;

        public AddOrEditOrder()
        {
            InitializeComponent();
            isEdit = false;
            TitleDialog.Text = "Создание заказа";
            LoadComboBox();
        }
        public AddOrEditOrder(Order order)
        {
            InitializeComponent();
            editingOrder = order;
            isEdit = true;
            TitleDialog.Text = "Редактирование заказа";
            LoadComboBox();
            LoadOrder();
        }
        private void LoadComboBox()
        {
            try
            {
                var pickups = ConnectionDb.db.PickupPoint.Include(x => x.Street).Include(x => x.Street.City).ToList();
                PickupCombo.ItemsSource = pickups;
                var clients = ConnectionDb.db.User.Where(x => x.Role.name == "Авторизированный клиент").ToList();
                ClientCombo.ItemsSource = clients;
                var statuses = ConnectionDb.db.OrderStatus.ToList();
                StatusCombo.ItemsSource = statuses;
            }
            catch
            {
                MessageBox.Show("ooooo");
            }
        }
        private void LoadOrder()
        {

            try
            {
                var order = ConnectionDb.db.Order.Where(x => x.id == editingOrder.id);
                OrderNumberText.Text = editingOrder.orderNumber.ToString();
                OrderDateText.SelectedDate = editingOrder.orderDate;
                DeliveryDateText.SelectedDate = editingOrder.deliveryDate;
                CodeText.Text = editingOrder.code.ToString
                    ();
                ClientCombo.SelectedItem = ConnectionDb.db.User.FirstOrDefault(x => x.id == editingOrder.userId);
                StatusCombo.SelectedItem = ConnectionDb.db.OrderStatus.FirstOrDefault(x => x.id == editingOrder.statusId);
                PickupCombo.SelectedItem = ConnectionDb.db.PickupPoint.FirstOrDefault(x => x.id == editingOrder.pickupId);
            }
            catch
            {
                MessageBox.Show("sads");
            }
        }
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(OrderNumberText.Text) || string.IsNullOrEmpty(CodeText.Text)
                || !OrderDateText.SelectedDate.HasValue || !DeliveryDateText.SelectedDate.HasValue
                || PickupCombo.SelectedItem == null || ClientCombo.SelectedItem == null || StatusCombo.SelectedItem == null)
            {
                MessageBox.Show("заполните все поля");
                return;
            }
           try
            {
                var order = isEdit ? editingOrder : new Order();
                var ordernumber = int.Parse(OrderNumberText.Text);
                var check = ConnectionDb.db.Order.FirstOrDefault(x => x.id == ordernumber && (!isEdit || x.id != order.id));
                if (check != null)
                {
                    MessageBox.Show("Заказ с таким номером уже существует.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                order.orderNumber = ordernumber;
                order.orderDate = OrderDateText.SelectedDate.Value;
                order.deliveryDate = DeliveryDateText.SelectedDate.Value;
                order.code = int.Parse(CodeText.Text);

                var selUser = ClientCombo.SelectedItem as User;

                order.userId = selUser.id;
                var selPick = PickupCombo.SelectedItem as PickupPoint;
                order.pickupId = selPick.id;
                var selstatus = StatusCombo.SelectedItem as OrderStatus;
                if (!isEdit)
                {
                    ConnectionDb.db.Order.Add(order);

                }
                ConnectionDb.db.SaveChanges();
                MessageBox.Show(isEdit ? "redact" : "add");
                DialogResult = true;
                Close();
            }
            catch
            {
                MessageBox.Show("adsa");
            }
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
