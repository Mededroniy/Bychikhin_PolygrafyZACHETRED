using System;
using System.Windows;
using System.Windows.Controls;

namespace Bychikhin_Polygrafy
{
    public partial class PrintJobEdit : Window
    {
        public PrintJob NewPrintJob { get; private set; }

        public PrintJobEdit()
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

            // Сотрудники
            EmployeeComboBox.Items.Add(new ComboBoxItem { Content = "Иван Петров" });
            EmployeeComboBox.Items.Add(new ComboBoxItem { Content = "Мария Сидорова" });
            EmployeeComboBox.Items.Add(new ComboBoxItem { Content = "Елена Николаева" });
            EmployeeComboBox.SelectedIndex = 0;

            // Типы заданий
            JobTypeComboBox.Items.Add(new ComboBoxItem { Content = "Документ" });
            JobTypeComboBox.Items.Add(new ComboBoxItem { Content = "Презентация" });
            JobTypeComboBox.Items.Add(new ComboBoxItem { Content = "Чертеж" });
            JobTypeComboBox.Items.Add(new ComboBoxItem { Content = "Фотография" });
            JobTypeComboBox.SelectedIndex = 0;

            // Статусы
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "In Progress" });
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "Completed" });
            StatusComboBox.Items.Add(new ComboBoxItem { Content = "Failed" });
            StatusComboBox.SelectedIndex = 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PagesTextBox.Text, out int pages) || pages <= 0)
            {
                MessageBox.Show("Введите корректное количество страниц",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewPrintJob = new PrintJob
            {
                DeviceModel = (DeviceComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                EmployeeName = (EmployeeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                JobType = (JobTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                PagesCount = pages,
                JobDate = DateTime.Now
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
        public PrintJob GetNewPrintJob()
        {
            return NewPrintJob;
        }
    }
}