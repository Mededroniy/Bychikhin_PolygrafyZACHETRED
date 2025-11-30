using System;
using System.Windows;
using System.Windows.Controls;

namespace Bychikhin_Polygrafy
{
    public partial class SupplyEditWindow : Window
    {
        public Supply NewSupply { get; private set; }

        public SupplyEditWindow()
        {
            InitializeComponent();
            InitializeComboBoxes();
        }

        private void InitializeComboBoxes()
        {
            // Устройства
            DeviceComboBox.Items.Add(new ComboBoxItem { Content = "LaserJet Pro M404dn" });
            DeviceComboBox.Items.Add(new ComboBoxItem { Content = "ImagePROGRAF PRO-1000" });
            DeviceComboBox.Items.Add(new ComboBoxItem { Content = "WorkForce Pro WF-4740" });
            DeviceComboBox.SelectedIndex = 0;

            // Типы материалов
            SupplyTypeComboBox.Items.Add(new ComboBoxItem { Content = "Тонер" });
            SupplyTypeComboBox.Items.Add(new ComboBoxItem { Content = "Чернила" });
            SupplyTypeComboBox.Items.Add(new ComboBoxItem { Content = "Бумага" });
            SupplyTypeComboBox.Items.Add(new ComboBoxItem { Content = "Барабан" });
            SupplyTypeComboBox.Items.Add(new ComboBoxItem { Content = "Воск" });
            SupplyTypeComboBox.SelectedIndex = 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                !int.TryParse(CurrentLevelTextBox.Text, out int currentLevel) ||
                !int.TryParse(MinLevelTextBox.Text, out int minLevel))
            {
                MessageBox.Show("Заполните все поля корректно",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewSupply = new Supply
            {
                DeviceModel = (DeviceComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                SupplyType = (SupplyTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Name = NameTextBox.Text.Trim(),
                CurrentLevel = currentLevel,
                MinLevel = minLevel,
                LastReplacementDate = LastReplacementDatePicker.SelectedDate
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
        public Supply GetNewSupply()
        {
            return NewSupply;
        }
    }
}