using System;
using System.Windows;
using System.Windows.Controls;

namespace Bychikhin_Polygrafy
{
    public partial class DeviceEditWindow : Window
    {
        public Device NewDevice { get; private set; }

        public DeviceEditWindow()
        {
            InitializeComponent();
            InitializeComboBoxes();
        }

        public DeviceEditWindow(Device deviceToEdit) : this()
        {
            // Заполняем поля данными для редактирования
            ModelTextBox.Text = deviceToEdit.ModelName;
            SerialTextBox.Text = deviceToEdit.SerialNumber;
            LocationTextBox.Text = deviceToEdit.Location;
            ResolutionTextBox.Text = deviceToEdit.MaxResolution;
            PurchaseDatePicker.SelectedDate = deviceToEdit.PurchaseDate;
            SpeedTextBox.Text = deviceToEdit.PrintSpeed?.ToString();
            CostTextBox.Text = deviceToEdit.Cost?.ToString();

            // Устанавливаем выбранные значения в комбобоксы
            SetComboBoxSelection(TypeComboBox, deviceToEdit.TypeName);
            SetComboBoxSelection(ManufacturerComboBox, deviceToEdit.ManufacturerName);
            SetComboBoxSelection(StatusComboBox, deviceToEdit.Status);
        }

        private void InitializeComboBoxes()
        {
            // Типы устройств
            TypeComboBox.Items.Add(new ComboBoxItem { Content = "Лазерный принтер" });
            TypeComboBox.Items.Add(new ComboBoxItem { Content = "Струйный принтер" });
            TypeComboBox.Items.Add(new ComboBoxItem { Content = "МФУ" });
            TypeComboBox.Items.Add(new ComboBoxItem { Content = "Плоттер" });
            TypeComboBox.Items.Add(new ComboBoxItem { Content = "Фотопринтер" });
            TypeComboBox.SelectedIndex = 0;

            // Производители
            ManufacturerComboBox.Items.Add(new ComboBoxItem { Content = "HP" });
            ManufacturerComboBox.Items.Add(new ComboBoxItem { Content = "Canon" });
            ManufacturerComboBox.Items.Add(new ComboBoxItem { Content = "Epson" });
            ManufacturerComboBox.Items.Add(new ComboBoxItem { Content = "Xerox" });
            ManufacturerComboBox.Items.Add(new ComboBoxItem { Content = "Brother" });
            ManufacturerComboBox.SelectedIndex = 0;

            // Статусы
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "Active" });
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "На обслуживании" });
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "Неактивен" });
            StatusComboBox.SelectedIndex = 0;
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
            if (string.IsNullOrWhiteSpace(ModelTextBox.Text) ||
                string.IsNullOrWhiteSpace(SerialTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Модель и Серийный номер",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewDevice = new Device
            {
                ModelName = ModelTextBox.Text.Trim(),
                SerialNumber = SerialTextBox.Text.Trim(),
                Location = LocationTextBox.Text.Trim(),
                MaxResolution = ResolutionTextBox.Text.Trim(),
                PurchaseDate = PurchaseDatePicker.SelectedDate,
                TypeName = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                ManufacturerName = (ManufacturerComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString()
            };

            if (int.TryParse(SpeedTextBox.Text, out int speed))
                NewDevice.PrintSpeed = speed;

            if (decimal.TryParse(CostTextBox.Text, out decimal cost))
                NewDevice.Cost = cost;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Метод для получения данных
        public Device GetNewDevice()
        {
            return NewDevice;
        }
    }
}