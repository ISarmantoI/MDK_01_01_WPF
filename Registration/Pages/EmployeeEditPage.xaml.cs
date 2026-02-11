using Registration.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Registration.Pages
{
    public partial class EmployeeEditPage : Page
    {
        private Users _user;
        private int? _employeeId;

        public EmployeeEditPage(Users user, int? employeeId)
        {
            InitializeComponent();
            _user = user;
            _employeeId = employeeId;

            if (_employeeId.HasValue)
            {
                tbTitle.Text = "Редактирование сотрудника";
                LoadEmployee();
            }
        }

        private void LoadEmployee()
        {
            using (var context = new LeasingSystemEntities())
            {
                var employee = context.Employees.FirstOrDefault(e => e.EmployeeID == _employeeId);
                if (employee != null)
                {
                    tbLastName.Text = employee.LastName;
                    tbFirstName.Text = employee.FirstName;
                    tbMiddleName.Text = employee.MiddleName;
                    tbPosition.Text = employee.Position;
                    tbPhone.Text = employee.Phone;
                    tbEmail.Text = employee.Email;
                    dpHireDate.SelectedDate = employee.HireDate;
                    cbIsActive.IsChecked = employee.IsActive ?? true;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbLastName.Text) ||
                string.IsNullOrWhiteSpace(tbFirstName.Text) ||
                string.IsNullOrWhiteSpace(tbPosition.Text) ||
                string.IsNullOrWhiteSpace(tbPhone.Text) ||
                string.IsNullOrWhiteSpace(tbEmail.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new LeasingSystemEntities())
            {
                Employees employee;

                if (_employeeId.HasValue)
                {
                    employee = context.Employees.FirstOrDefault(emp => emp.EmployeeID == _employeeId);
                    if (employee == null)
                    {
                        MessageBox.Show("Сотрудник не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
                else
                {
                    employee = new Employees();
                    context.Employees.Add(employee);
                }

                employee.LastName = tbLastName.Text.Trim();
                employee.FirstName = tbFirstName.Text.Trim();
                employee.MiddleName = tbMiddleName.Text.Trim();
                employee.Position = tbPosition.Text.Trim();
                employee.Phone = tbPhone.Text.Trim();
                employee.Email = tbEmail.Text.Trim();
                employee.HireDate = dpHireDate.SelectedDate;
                employee.IsActive = cbIsActive.IsChecked ?? true;

                context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
