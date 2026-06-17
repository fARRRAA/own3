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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Var3Own.Dialogs;

namespace Var3Own
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //MainFrame.NavigationService.Navigate(new SignIn());
            if (CurrentUser.User.Role.id == 4)
            {
                UserInfoText.Text = "Гость";
            }
            else
            {
                UserInfoText.Text = $"{CurrentUser.User.fullName} ({CurrentUser.User.Role.name})";

            }
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {

        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new SignIn();
            loginWindow.Show();
            this.Close();
        }
    }
}
