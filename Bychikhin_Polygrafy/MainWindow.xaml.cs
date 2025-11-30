using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Bychikhin_Polygrafy
{
    public partial class MainWindow : Window
    {
        private List<Device> devices;
        private List<Maintenance_win> maintenanceRecords;
        private List<Employee> employees;
        private List<PrintJob> printJobs;
        private List<Supply> supplies;

        public MainWindow()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            devices = GetSampleDevices();
            maintenanceRecords = GetSampleMaintenance();
            employees = GetSampleEmployees();
            printJobs = GetSamplePrintJobs();
            supplies = GetSampleSupplies();

            RefreshDataGrids();
            UpdateLowSuppliesCount();
        }

        private void RefreshDataGrids()
        {
            DevicesGrid.ItemsSource = null;
            DevicesGrid.ItemsSource = devices;

            MaintenanceGrid.ItemsSource = null;
            MaintenanceGrid.ItemsSource = maintenanceRecords;

            EmployeesGrid.ItemsSource = null;
            EmployeesGrid.ItemsSource = employees;

            PrintJobsGrid.ItemsSource = null;
            PrintJobsGrid.ItemsSource = printJobs;

            SuppliesGrid.ItemsSource = null;
            SuppliesGrid.ItemsSource = supplies;
        }

        private void UpdateLowSuppliesCount()
        {
            var lowSupplies = supplies.Count(s => s.CurrentLevel <= s.MinLevel + 10);
            LowSuppliesCount.Text = lowSupplies.ToString();
        }

        #region Sample Data Methods
        private List<Device> GetSampleDevices()
        {
            return new List<Device>
            {
                new Device { DeviceID = 1, ModelName = "LaserJet Pro M404dn", TypeName = "Лазерный принтер",
                           ManufacturerName = "HP", SerialNumber = "HP-LJ-2023-001",
                           PurchaseDate = new DateTime(2023, 1, 15), Status = "Active",
                           Location = "Офис 101", MaxResolution = "1200x1200 dpi", PrintSpeed = 40, Cost = 28500m },
                new Device { DeviceID = 2, ModelName = "ImagePROGRAF PRO-1000", TypeName = "Плоттер",
                           ManufacturerName = "Canon", SerialNumber = "CAN-IP-2023-002",
                           PurchaseDate = new DateTime(2023, 3, 20), Status = "Active",
                           Location = "Дизайн отдел", MaxResolution = "2400x1200 dpi", PrintSpeed = 0, Cost = 152000m },
                new Device { DeviceID = 3, ModelName = "WorkForce Pro WF-4740", TypeName = "МФУ",
                           ManufacturerName = "Epson", SerialNumber = "EPS-WF-2023-003",
                           PurchaseDate = new DateTime(2023, 2, 10), Status = "Active",
                           Location = "Бухгалтерия", MaxResolution = "1200x2400 dpi", PrintSpeed = 25, Cost = 32000m }
            };
        }

        private List<Maintenance_win> GetSampleMaintenance()
        {
            return new List<Maintenance_win>
            {
                new Maintenance_win { MaintenanceID = 1, DeviceModel = "LaserJet Pro M404dn",
                                    EmployeeName = "Иван Петров", MaintenanceDate = new DateTime(2024, 1, 15),
                                    NextMaintenanceDate = new DateTime(2024, 4, 15), Description = "Замена картриджей, чистка механизмов",
                                    Cost = 3500m, Status = "Запланировано" },
                new Maintenance_win { MaintenanceID = 2, DeviceModel = "ImagePROGRAF PRO-1000",
                                    EmployeeName = "Мария Сидорова", MaintenanceDate = new DateTime(2024, 2, 1),
                                    NextMaintenanceDate = new DateTime(2024, 5, 1), Description = "Профилактический осмотр, калибровка",
                                    Cost = 1500m, Status = "Выполнено" },
                new Maintenance_win { MaintenanceID = 3, DeviceModel = "WorkForce Pro WF-4740",
                                    EmployeeName = "Алексей Козлов", MaintenanceDate = new DateTime(2024, 1, 20),
                                    NextMaintenanceDate = new DateTime(2024, 4, 20), Description = "Замена чернил, прочистка головок",
                                    Cost = 2800m, Status = "В процессе" }
            };
        }

        private List<Employee> GetSampleEmployees()
        {
            return new List<Employee>
            {
                new Employee { EmployeeID = 1, FirstName = "Иван", LastName = "Петров",
                             Position = "Системный администратор", Department = "IT отдел",
                             Email = "i.petrov@company.com", Phone = "+7-495-111-2233" },
                new Employee { EmployeeID = 2, FirstName = "Мария", LastName = "Сидорова",
                             Position = "Инженер по обслуживанию", Department = "Технический отдел",
                             Email = "m.sidorova@company.com", Phone = "+7-495-111-2234" },
                new Employee { EmployeeID = 3, FirstName = "Алексей", LastName = "Козлов",
                             Position = "Техник-электроник", Department = "Технический отдел",
                             Email = "a.kozlov@company.com", Phone = "+7-495-111-2235" }
            };
        }

        private List<PrintJob> GetSamplePrintJobs()
        {
            return new List<PrintJob>
            {
                new PrintJob { JobID = 1, DeviceModel = "LaserJet Pro M404dn", EmployeeName = "Елена Николаева",
                             JobDate = new DateTime(2024, 1, 20, 9, 15, 0), PagesCount = 25,
                             JobType = "Документ", Status = "Completed" }
            };
        }

        private List<Supply> GetSampleSupplies()
        {
            return new List<Supply>
            {
                new Supply { SupplyID = 1, DeviceModel = "LaserJet Pro M404dn", SupplyType = "Тонер",
                           Name = "HP 83X Black Toner", CurrentLevel = 85, MinLevel = 10,
                           LastReplacementDate = new DateTime(2023, 12, 1) }
            };
        }
        #endregion

        #region Event Handlers - Устройства
        private void AddDevice_Click(object sender, RoutedEventArgs e)
        {
            var window = new DeviceEditWindow();
            if (window.ShowDialog() == true)
            {
                var newDevice = window.GetNewDevice();
                if (newDevice != null)
                {
                    newDevice.DeviceID = devices.Count > 0 ? devices.Max(d => d.DeviceID) + 1 : 1;
                    devices.Add(newDevice);
                    RefreshDataGrids();
                    MessageBox.Show("Устройство успешно добавлено!", "Успех");
                }
            }
        }

        private void EditDevice_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is Device selectedDevice)
            {
                var window = new DeviceEditWindow(selectedDevice);
                if (window.ShowDialog() == true)
                {
                    var updatedDevice = window.GetNewDevice();
                    if (updatedDevice != null)
                    {
                        var index = devices.FindIndex(d => d.DeviceID == selectedDevice.DeviceID);
                        if (index != -1)
                        {
                            devices[index] = updatedDevice;
                            RefreshDataGrids();
                            MessageBox.Show("Устройство успешно обновлено!", "Успех");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите устройство для редактирования", "Информация");
            }
        }

        private void DeleteDevice_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is Device device)
            {
                var result = MessageBox.Show($"Удалить устройство {device.ModelName}?", "Подтверждение",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    devices.Remove(device);
                    RefreshDataGrids();
                    MessageBox.Show("Устройство успешно удалено!", "Успех");
                }
            }
            else
            {
                MessageBox.Show("Выберите устройство для удаления", "Информация");
            }
        }

        private void DeviceSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = DeviceSearchBox.Text.ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                DevicesGrid.ItemsSource = devices;
            }
            else
            {
                DevicesGrid.ItemsSource = devices.Where(d =>
                    d.ModelName.ToLower().Contains(searchText) ||
                    d.SerialNumber.ToLower().Contains(searchText) ||
                    d.Location.ToLower().Contains(searchText));
            }
        }
        #endregion

        #region Event Handlers - Обслуживание (ОБНОВЛЕНО - добавлены редактирование и удаление)
        private void AddMaintenance_Click(object sender, RoutedEventArgs e)
        {
            var window = new MaintenanceEditWindow();
            if (window.ShowDialog() == true)
            {
                var newMaintenance = window.GetNewMaintenance();
                if (newMaintenance != null)
                {
                    newMaintenance.MaintenanceID = maintenanceRecords.Count > 0 ? maintenanceRecords.Max(m => m.MaintenanceID) + 1 : 1;
                    maintenanceRecords.Add(newMaintenance);
                    RefreshDataGrids();
                    MessageBox.Show("Запись обслуживания успешно добавлена!", "Успех");
                }
            }
        }

        private void EditMaintenance_Click(object sender, RoutedEventArgs e)
        {
            if (MaintenanceGrid.SelectedItem is Maintenance_win selectedMaintenance)
            {
                var window = new MaintenanceEditWindow(selectedMaintenance);
                if (window.ShowDialog() == true)
                {
                    var updatedMaintenance = window.GetNewMaintenance();
                    if (updatedMaintenance != null)
                    {
                        var index = maintenanceRecords.FindIndex(m => m.MaintenanceID == selectedMaintenance.MaintenanceID);
                        if (index != -1)
                        {
                            updatedMaintenance.MaintenanceID = selectedMaintenance.MaintenanceID;
                            maintenanceRecords[index] = updatedMaintenance;
                            RefreshDataGrids();
                            MessageBox.Show("Запись обслуживания успешно обновлена!", "Успех");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите запись обслуживания для редактирования", "Информация");
            }
        }

        private void CompleteMaintenance_Click(object sender, RoutedEventArgs e)
        {
            if (MaintenanceGrid.SelectedItem is Maintenance_win maintenance)
            {
                if (maintenance.Status != "Выполнено")
                {
                    maintenance.Status = "Выполнено";
                    maintenance.NextMaintenanceDate = DateTime.Now.AddMonths(3);
                    RefreshDataGrids();
                    MessageBox.Show("Обслуживание завершено!", "Успех");
                }
                else
                {
                    MessageBox.Show("Это обслуживание уже завершено", "Информация");
                }
            }
            else
            {
                MessageBox.Show("Выберите запись обслуживания для завершения", "Информация");
            }
        }

        private void DeleteMaintenance_Click(object sender, RoutedEventArgs e)
        {
            if (MaintenanceGrid.SelectedItem is Maintenance_win maintenance)
            {
                var result = MessageBox.Show($"Удалить запись обслуживания для устройства {maintenance.DeviceModel}?", "Подтверждение удаления",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    maintenanceRecords.Remove(maintenance);
                    RefreshDataGrids();
                    MessageBox.Show("Запись обслуживания успешно удалена!", "Успех");
                }
            }
            else
            {
                MessageBox.Show("Выберите запись обслуживания для удаления", "Информация");
            }
        }

        private void MaintenanceFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            var filter = (MaintenanceFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (filter == "Запланировано")
                MaintenanceGrid.ItemsSource = maintenanceRecords.Where(m => m.Status == "Запланировано");
            else if (filter == "Выполнено")
                MaintenanceGrid.ItemsSource = maintenanceRecords.Where(m => m.Status == "Выполнено");
            else
                MaintenanceGrid.ItemsSource = maintenanceRecords;
        }
        #endregion

        #region Event Handlers - Сотрудники
        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var window = new EmployeeEditWindow();
            if (window.ShowDialog() == true)
            {
                var newEmployee = window.GetNewEmployee();
                if (newEmployee != null)
                {
                    newEmployee.EmployeeID = employees.Count > 0 ? employees.Max(emp => emp.EmployeeID) + 1 : 1;
                    employees.Add(newEmployee);
                    RefreshDataGrids();
                    MessageBox.Show("Сотрудник успешно добавлен!", "Успех");
                }
            }
        }

        private void EditEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem is Employee selectedEmployee)
            {
                var window = new EmployeeEditWindow(selectedEmployee);
                if (window.ShowDialog() == true)
                {
                    var updatedEmployee = window.GetNewEmployee();
                    if (updatedEmployee != null)
                    {
                        var index = employees.FindIndex(emp => emp.EmployeeID == selectedEmployee.EmployeeID);
                        if (index != -1)
                        {
                            updatedEmployee.EmployeeID = selectedEmployee.EmployeeID;
                            employees[index] = updatedEmployee;
                            RefreshDataGrids();
                            MessageBox.Show("Данные сотрудника успешно обновлены!", "Успех");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Информация");
            }
        }

        private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem is Employee employee)
            {
                var result = MessageBox.Show($"Удалить сотрудника {employee.FirstName} {employee.LastName}?", "Подтверждение удаления",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    employees.Remove(employee);
                    RefreshDataGrids();
                    MessageBox.Show("Сотрудник успешно удален!", "Успех");
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Информация");
            }
        }

        private void EmployeeSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = EmployeeSearchBox.Text.ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                EmployeesGrid.ItemsSource = employees;
            }
            else
            {
                EmployeesGrid.ItemsSource = employees.Where(emp =>
                    emp.LastName.ToLower().Contains(searchText) ||
                    emp.FirstName.ToLower().Contains(searchText) ||
                    emp.Department.ToLower().Contains(searchText));
            }
        }
        #endregion

        #region Event Handlers - Задания печати
        private void AddPrintJob_Click(object sender, RoutedEventArgs e)
        {
            var window = new PrintJobEdit();
            if (window.ShowDialog() == true)
            {
                var newPrintJob = window.GetNewPrintJob();
                if (newPrintJob != null)
                {
                    newPrintJob.JobID = printJobs.Count > 0 ? printJobs.Max(p => p.JobID) + 1 : 1;
                    printJobs.Add(newPrintJob);
                    RefreshDataGrids();
                    MessageBox.Show("Задание печати успешно добавлено!", "Успех");
                }
            }
        }

        private void JobDateFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (JobDateFilter.SelectedDate.HasValue)
            {
                var date = JobDateFilter.SelectedDate.Value;
                PrintJobsGrid.ItemsSource = printJobs.Where(j => j.JobDate.Date == date.Date);
            }
            else
            {
                PrintJobsGrid.ItemsSource = printJobs;
            }
        }

        private void JobStatusFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            var filter = (JobStatusFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (filter == "Выполнено")
                PrintJobsGrid.ItemsSource = printJobs.Where(j => j.Status == "Completed");
            else if (filter == "В процессе")
                PrintJobsGrid.ItemsSource = printJobs.Where(j => j.Status == "In Progress");
            else if (filter == "Ошибка")
                PrintJobsGrid.ItemsSource = printJobs.Where(j => j.Status == "Failed");
            else
                PrintJobsGrid.ItemsSource = printJobs;
        }
        #endregion

        #region Event Handlers - Расходные материалы
        private void AddSupply_Click(object sender, RoutedEventArgs e)
        {
            var window = new SupplyEditWindow();
            if (window.ShowDialog() == true)
            {
                var newSupply = window.GetNewSupply();
                if (newSupply != null)
                {
                    newSupply.SupplyID = supplies.Count > 0 ? supplies.Max(s => s.SupplyID) + 1 : 1;
                    supplies.Add(newSupply);
                    RefreshDataGrids();
                    UpdateLowSuppliesCount();
                    MessageBox.Show("Расходный материал успешно добавлен!", "Успех");
                }
            }
        }

        private void RefreshSupplies_Click(object sender, RoutedEventArgs e)
        {
            var random = new Random();
            foreach (var supply in supplies)
            {
                if (supply.CurrentLevel > supply.MinLevel)
                    supply.CurrentLevel -= random.Next(1, 5);

                if (supply.CurrentLevel <= supply.MinLevel)
                {
                    supply.CurrentLevel = supply.MinLevel;
                }
            }
            RefreshDataGrids();
            UpdateLowSuppliesCount();
            MessageBox.Show("Уровни расходных материалов обновлены!", "Успех");
        }
        #endregion

        // Отчеты
        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            var reportWindow = new ReportWindow();
            reportWindow.ShowDialog();
        }
    }
}