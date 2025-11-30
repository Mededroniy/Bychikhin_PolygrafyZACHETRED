using System.Windows;
using System.Windows.Controls;

namespace Bychikhin_Polygrafy
{
    public partial class ReportWindow : Window
    {
        public ReportWindow()
        {
            InitializeComponent();
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            var reportType = (ReportTypeCombo.SelectedItem as ComboBoxItem)?.Content.ToString();
            ReportContent.Children.Clear();

            var title = new TextBlock
            {
                Text = $"ОТЧЕТ: {reportType}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 15),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            ReportContent.Children.Add(title);

          
            switch (reportType)
            {
                case "Отчет по устройствам":
                    GenerateDeviceReport();
                    break;
                case "Отчет по обслуживанию":
                    GenerateMaintenanceReport();
                    break;
                case "Статистика печати":
                    GeneratePrintStatsReport();
                    break;
                case "Расходные материалы":
                    GenerateSuppliesReport();
                    break;
            }
        }

        private void GenerateDeviceReport()
        {
            var content = new TextBlock
            {
                Text = "Отчет по устройствам:\n\n" +
                       "• Всего устройств: 5\n" +
                       "• Активных: 4\n" +
                       "• На обслуживании: 1\n" +
                       "• Общая стоимость оборудования: 215,000 руб.",
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap
            };
            ReportContent.Children.Add(content);
        }

        private void GenerateMaintenanceReport()
        {
            var content = new TextBlock
            {
                Text = "Отчет по обслуживанию:\n\n" +
                       "• Всего записей ТО: 8\n" +
                       "• Запланировано: 2\n" +
                       "• Выполнено: 6\n" +
                       "• Общая стоимость ТО: 18,500 руб.",
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap
            };
            ReportContent.Children.Add(content);
        }

        private void GeneratePrintStatsReport()
        {
            var content = new TextBlock
            {
                Text = "Статистика печати:\n\n" +
                       "• Всего заданий: 45\n" +
                       "• Выполнено: 42\n" +
                       "• В процессе: 2\n" +
                       "• Ошибок: 1\n" +
                       "• Всего страниц: 1,245",
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap
            };
            ReportContent.Children.Add(content);
        }

        private void GenerateSuppliesReport()
        {
            var content = new TextBlock
            {
                Text = "Отчет по расходным материалам:\n\n" +
                       "• Требуют замены: 2\n" +
                       "• Нормальный уровень: 8\n" +
                       "• Критические: HP 83X Black Toner (15%)\n" +
                       "• Всего материалов: 10",
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap
            };
            ReportContent.Children.Add(content);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}