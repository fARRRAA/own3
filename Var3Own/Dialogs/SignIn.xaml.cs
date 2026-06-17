using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.InteropServices;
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
using Var3Own.Pages;

namespace Var3Own.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для SignIn.xaml
    /// </summary>
    public partial class SignIn : Window
    {
        public SignIn()
        {
            InitializeComponent();
            LoginText.Text = "admin@mail.ru";
            PasswordText.Password = "admin";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginText.Text;
            string password = PasswordText.Password;
            if (String.IsNullOrEmpty(login) || String.IsNullOrEmpty(password))
            {
                MessageBox.Show("введите логин или пароль");
                return;
            }
            try
            {
                var user = ConnectionDb.db.User.Include(x => x.Role).FirstOrDefault(x => x.login == login && x.password == password);
                if (user == null)
                {
                    MessageBox.Show("неправильный логин или пароль");
                    return;
                }
                CurrentUser.User = user;
                var mw = new MainWindow();
                switch (user.Role.name)
                {
                    case "Администратор":
                        mw.MainFrame.NavigationService.Navigate(new AdminPage());
                        break;
                    case "Менеджер":
                        mw.MainFrame.NavigationService.Navigate(new AdminPage());
                        break;
                    case "Авторизированный клиент":
                        mw.MainFrame.NavigationService.Navigate(new AdminPage());
                        break;
                    default:return;
                }
                mw.Show();
               this.Close();
            }
            catch
            {
                MessageBox.Show("Произошла ошибка при попытке входа");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
    public static class CurrentUser
    {
        public static User User { get; set; }
    }
}
