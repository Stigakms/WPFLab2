using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для EditRequestWindow.xaml
    /// </summary>
    public partial class EditRequestWindow : Window
    {
        private readonly RepairRequest _currentRequest;
        public EditRequestWindow(RepairRequest request)
        {
            InitializeComponent();
            if (request == null)
                throw new ArgumentNullException(nameof(request));
            _currentRequest = request;
            LoadData();
        }
        private void LoadData()
        {
            TxtId.Text = _currentRequest.Id;
            TxtDate.Text = _currentRequest.Date;
            TxtDeviceInfo.Text = $"{_currentRequest.Type} | {_currentRequest.Model}";
            TxtClientPhone.Text = $"{_currentRequest.Client} | {_currentRequest.Phone}";
            TxtStatus.Text = _currentRequest.Status;

            TxtProblem.Text = _currentRequest.Problem;
            TxtResponsible.Text = _currentRequest.Responsible;

            // Выбор этажа выполнения
            foreach (ComboBoxItem item in CmbStage.Items)
            {
                if (item.Content.ToString() == _currentRequest.Stage)
                {
                    CmbStage.SelectedItem = item;
                    break;
                }
            }
            if (CmbStage.SelectedItem == null && CmbStage.Items.Count > 0)
                CmbStage.SelectedIndex = 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var errors = new List<string>();

            // Валидация редактируемых полей (строго по ТЗ)
            if (string.IsNullOrWhiteSpace(TxtProblem.Text))
                errors.Add("❌ Описание проблемы не может быть пустым");

            if (CmbStage.SelectedItem == null || string.IsNullOrEmpty((CmbStage.SelectedItem as ComboBoxItem).Content.ToString()))
                errors.Add("❌ Выберите этап выполнения");

            if (string.IsNullOrWhiteSpace(TxtResponsible.Text))
                errors.Add("❌ Укажите ответственного инженера");

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Ошибка валидации",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // ✅ Применение изменений к объекту
            _currentRequest.Problem = TxtProblem.Text.Trim();
            _currentRequest.Stage = (CmbStage.SelectedItem as ComboBoxItem).Content.ToString();
            _currentRequest.Responsible = TxtResponsible.Text.Trim();

            MessageBox.Show($"Изменения заявки {_currentRequest.Id} сохранены.", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
