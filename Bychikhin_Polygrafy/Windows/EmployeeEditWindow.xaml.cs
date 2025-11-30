using System;
using System.Windows;
using System.Windows.Controls;

namespace Bychikhin_Polygrafy
{
    public partial class EmployeeEditWindow : Window
    {
        public Employee NewEmployee { get; private set; }

        public EmployeeEditWindow()
        {
            InitializeComponent();
            InitializeComboBoxes();
        }

        public EmployeeEditWindow(Employee employeeToEdit) : this()
        {
            // Заполняем поля данными для редактирования
            FirstNameTextBox.Text = employeeToEdit.FirstName;
            LastNameTextBox.Text = employeeToEdit.LastName;
            EmailTextBox.Text = employeeToEdit.Email;
            PhoneTextBox.Text = employeeToEdit.Phone;

            // Устанавливаем выбранные значения в комбобоксы
            SetComboBoxSelection(PositionComboBox, employeeToEdit.Position);
            SetComboBoxSelection(DepartmentComboBox, employeeToEdit.Department);
        }

        private void InitializeComboBoxes()
        {
            // Должности
            PositionComboBox.Items.Add(new ComboBoxItem { Content = "Системный администратор" });
            PositionComboBox.Items.Add(new ComboBoxItem { Content = "Инженер по обслуживанию" });
            PositionComboBox.Items.Add(new ComboBoxItem { Content = "Техник-электроник" });
            PositionComboBox.Items.Add(new ComboBoxItem { Content = "Менеджер по оборудованию" });
            PositionComboBox.Items.Add(new ComboBoxItem { Content = "Дизайнер" });
            PositionComboBox.SelectedIndex = 0;

            // Отделы
            DepartmentComboBox.Items.Add(new ComboBoxItem { Content = "IT отдел" });
            DepartmentComboBox.Items.Add(new ComboBoxItem { Content = "Технический отдел" });
            DepartmentComboBox.Items.Add(new ComboBoxItem { Content = "Отдел закупок" });
            DepartmentComboBox.Items.Add(new ComboBoxItem { Content = "Дизайн отдел" });
            DepartmentComboBox.Items.Add(new ComboBoxItem { Content = "Отдел маркетинга" });
            DepartmentComboBox.SelectedIndex = 0;
        }

        private void SetComboBoxSelection(ComboBox comboBox, string value)
        {
            foreach (ComboBoxItem item in comboBox.Items)
            {
                if (item.Content.ToString() == value)
                {
                    comboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Имя и Фамилия",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewEmployee = new Employee
            {
                FirstName = FirstNameTextBox.Text.Trim(),
                LastName = LastNameTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                Phone = PhoneTextBox.Text.Trim(),
                Position = (PositionComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Department = (DepartmentComboBox.SelectedItem as ComboBoxItem)?.Content.ToString()
            };

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Метод для получения данных
        public Employee GetNewEmployee()
        {
            return NewEmployee;
        }
    }
}