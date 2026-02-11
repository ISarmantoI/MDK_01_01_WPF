using Registration.Helpers;
using Registration.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Registration.Pages
{
    public partial class EmployeesListPage : Page
    {
        private Users _user;
        private List<EmployeeViewModel> _allEmployees;

        public EmployeesListPage(Users user)
        {
            InitializeComponent();
            _user = user;
            DisplayGreeting();
            LoadEmployees();
        }

        private void DisplayGreeting()
        {
            if (_user != null)
            {
                string greeting = TimeHelper.GetFullGreeting(_user.LastName, _user.FirstName, _user.MiddleName);
                tbGreeting.Text = greeting;
            }
        }

        private void LoadEmployees()
        {
            using (var context = new LeasingSystemEntities())
            {
                _allEmployees = context.Employees
                    .Select(e => new EmployeeViewModel
                    {
                        EmployeeID = e.EmployeeID,
                        FirstName = e.FirstName,
                        LastName = e.LastName,
                        MiddleName = e.MiddleName,
                        Position = e.Position,
                        Phone = e.Phone,
                        Email = e.Email,
                        IsActive = e.IsActive ?? true,
                        StatusText = (e.IsActive ?? true) ? "Активен" : "Неактивен"
                    }).ToList();
                
                ApplyFilters();
            }
        }

        private void ApplyFilters()
        {
            var filtered = _allEmployees.AsEnumerable();

            string searchText = tbSearch.Text.ToLower();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(e =>
                    (e.LastName?.ToLower().Contains(searchText) ?? false) ||
                    (e.FirstName?.ToLower().Contains(searchText) ?? false) ||
                    (e.MiddleName?.ToLower().Contains(searchText) ?? false));
            }

            if (cbFilter.SelectedIndex == 1)
                filtered = filtered.Where(e => e.IsActive);
            else if (cbFilter.SelectedIndex == 2)
                filtered = filtered.Where(e => !e.IsActive);

            dgEmployees.ItemsSource = filtered.ToList();
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_allEmployees != null)
                ApplyFilters();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new EmployeeEditPage(_user, null));
        }

        private void DgEmployees_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgEmployees.SelectedItem is EmployeeViewModel selected)
            {
                NavigationService?.Navigate(new EmployeeEditPage(_user, selected.EmployeeID));
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }

    public class EmployeeViewModel
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public string StatusText { get; set; }
    }
}
