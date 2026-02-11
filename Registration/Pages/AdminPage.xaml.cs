using Registration.Helpers;
using Registration.Model;
using System.Windows;
using System;
using System.Windows.Controls;

namespace Registration.Pages
{
    public partial class AdminPage : Page
    {
        private Users _user;

        public AdminPage(Users user, string roleName)
        {
            InitializeComponent();
            _user = user;
            DisplayGreeting();
        }

        private void DisplayGreeting()
        {
            if (_user != null)
            {
                string greeting = TimeHelper.GetFullGreeting(_user.LastName, _user.FirstName, _user.MiddleName);
                tbGreeting.Text = greeting;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void BtnEmployees_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EmployeesListPage(_user));
        }
    }
}