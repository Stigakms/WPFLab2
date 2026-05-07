using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WPFLab2
{
    /// <summary>
    /// Логика взаимодействия для StatisticsWindow.xaml
    /// </summary>
   
    // Вспомогательный класс для таблицы статистики
    public class TypeStat { public string Type { get; set; } public int Count { get; set; } }
    public partial class StatisticsWindow : Window
    {
 
        private readonly List<RepairRequest> _requests;
        public StatisticsWindow(IEnumerable<RepairRequest> requests)
        {
            InitializeComponent();
            // Копируем в список, чтобы не зависеть от изменений в основной коллекции во время расчёта
            _requests = requests?.ToList() ?? new List<RepairRequest>();
            CalculateStatistics();
        }
        private void CalculateStatistics()
        {
            // 1. Количество выполненных заявок
            var completed = _requests.Where(r => r.Status == "Завершена").ToList();
            TxtCompletedCount.Text = $"✅ Выполнено заявок: {completed.Count}";

            // 2. Среднее время выполнения (в днях)
            if (completed.Any())
            {
                double totalDays = 0;
                int count = 0;

                foreach (var r in completed)
                {
                    if (DateTime.TryParseExact(r.Date, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                               DateTimeStyles.None, out DateTime addDate))
                    {
                        // Если даты завершения нет, считаем до текущего момента
                        DateTime endDate = r.CompletionDate ?? DateTime.Now;
                        totalDays += (endDate - addDate).TotalDays;
                        count++;
                    }
                }

                double avgDays = count > 0 ? totalDays / count : 0;
                TxtAvgTime.Text = $"⏱ Среднее время выполнения: {avgDays:F1} дн.";
            }
            else
            {
                TxtAvgTime.Text = "⏱ Среднее время выполнения: нет завершённых заявок";
            }

            // 3. Статистика по типам неисправностей (группировка по типу оборудования)
            var typeStats = _requests
                .GroupBy(r => string.IsNullOrWhiteSpace(r.Type) ? "Не указан" : r.Type)
                .Select(g => new TypeStat { Type = g.Key, Count = g.Count() })
                .OrderByDescending(t => t.Count)
                .ToList();

            DgTypeStats.ItemsSource = typeStats;
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
