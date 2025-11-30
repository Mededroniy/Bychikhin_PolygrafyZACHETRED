using System;
using System.Windows;
using System.Windows.Controls;

namespace Bychikhin_Polygrafy
{
    public partial class MaintenanceEditWindow : Window
    {
        public Maintenance_win NewMaintenance { get; private set; }
        private Maintenance_win _maintenanceToEdit;

        public MaintenanceEditWindow()
        {
            InitializeComponent();
            MaintenanceDatePicker.SelectedDate = DateTime.Now;
            InitializeComboBoxes();
        }

        public MaintenanceEditWindow(Maintenance_win maintenanceToEdit) : this()
        {
            _maintenanceToEdit = maintenanceToEdit;

            DeviceTextBox.Text = maintenanceToEdit.DeviceModel;
            EmployeeTextBox.Text = maintenanceToEdit.EmployeeName;
            MaintenanceDatePicker.SelectedDate = maintenanceToEdit.MaintenanceDate;
            NextMaintenanceDatePicker.SelectedDate = maintenanceToEdit.NextMaintenanceDate;
            DescriptionTextBox.Text = maintenanceToEdit.Description;
            CostTextBox.Text = maintenanceToEdit.Cost?.ToString();

            SetComboBoxSelection(StatusComboBox, maintenanceToEdit.Status);
        }

        private void InitializeComboBoxes()
        {
            // Статусы
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "Запланировано" });
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "В процессе" });
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "Выполнено" });
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "Отменено" });
            StatusComboBox.SelectedIndex = 0;
        }

        private void SetComboBoxSelection(ComboBox comboBox, string value)
        {
            if (string.IsNullOrEmpty(value)) return;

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
            if (string.IsNullOrWhiteSpace(DeviceTextBox.Text) ||
                string.IsNullOrWhiteSpace(EmployeeTextBox.Text) ||
                MaintenanceDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните обязательные поля: Устройство, Сотрудник, Дата обслуживания",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewMaintenance = new Maintenance_win
            {
                DeviceModel = DeviceTextBox.Text.Trim(),
                EmployeeName = EmployeeTextBox.Text.Trim(),
                MaintenanceDate = MaintenanceDatePicker.SelectedDate.Value,
                NextMaintenanceDate = NextMaintenanceDatePicker.SelectedDate,
                Description = DescriptionTextBox.Text.Trim(),
                Status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Запланировано"
            };

            if (decimal.TryParse(CostTextBox.Text, out decimal cost))
            {
                NewMaintenance.Cost = cost;
            }

            // Сохраняем ID при редактировании
            if (_maintenanceToEdit != null)
            {
                NewMaintenance.MaintenanceID = _maintenanceToEdit.MaintenanceID;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public Maintenance_win GetNewMaintenance()
        {
            return NewMaintenance;
        }
    }
}