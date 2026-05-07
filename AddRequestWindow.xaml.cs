using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для AddRequestWindow.xaml
    /// </summary>
    public partial class AddRequestWindow : Window
    {
        public RepairRequest CreatedRequest { get; private set; }
        public AddRequestWindow()
        {
            InitializeComponent();
            InitializeDefaults();
        }
        private void InitializeDefaults()
        {
            TxtId.Text = $"REQ-{DateTime.Now:yyMMddHHmmss}";
            TxtDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var errors = new List<string>();

            // 1. Дата
            if (!Regex.IsMatch(TxtDate.Text.Trim(), @"^\d{2}\.\d{2}\.\d{4}$"))
                errors.Add("❌ Неверный формат даты. Используйте ДД.ММ.ГГГГ");

            // 2. Тип оборудования
            if (string.IsNullOrEmpty(CmbType.Text))
                errors.Add("❌ Выберите тип оборудования");

            // 3. Модель
            if (string.IsNullOrWhiteSpace(TxtModel.Text))
                errors.Add("❌ Укажите модель оборудования");

            // 4. Описание проблемы
            if (string.IsNullOrWhiteSpace(TxtProblem.Text))
                errors.Add("❌ Заполните описание проблемы");

            // 5. ФИО клиента
            if (string.IsNullOrWhiteSpace(TxtClient.Text))
                errors.Add("❌ Укажите ФИО клиента");

            // 6. Телефон (только 10 или 11 цифр)
            string phoneDigits = Regex.Replace(TxtPhone.Text.Trim(), @"\D", "");
            if (phoneDigits.Length != 10 && phoneDigits.Length != 11)
                errors.Add("❌ Неверный номер телефона (должно быть 10 или 11 цифр)");

            // Обработка ошибок
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Ошибка валидации",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // ✅ Успех
            // Создаём объект заявки из формы
            CreatedRequest = new RepairRequest
            {
                Id = TxtId.Text,
                Date = TxtDate.Text,
                Type = CmbType.Text,
                Model = TxtModel.Text,
                Problem = TxtProblem.Text,
                Client = TxtClient.Text,
                Phone = TxtPhone.Text,
                Status = CmbStatus.Text,
                Stage = "Ожидание запчастей",
                Responsible = ""
            };

            MessageBox.Show($"Заявка {TxtId.Text} успешно добавлена.", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
