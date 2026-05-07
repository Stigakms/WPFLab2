using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFLab2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;
        private ObservableCollection<RepairRequest> _allRequests;
        private ListCollectionView _view; // Обёртка для фильтрации без изменения исходной коллекции
        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            ApplyRolePermissions();
            InitializeData();
            this.Title += $" | {_currentUser.Role} ({_currentUser.Login})";
        }
        private void ApplyRolePermissions()
        {
            switch (_currentUser.Role)
            {
                case "Инженер":
                    // Инженер работает только с заявками, не добавляет новые и не видит статистику
                    BtnAdd.IsEnabled = false;
                    BtnStats.IsEnabled = false;
                    break;
                case "Оператор":
                    // Оператор создаёт заявки и видит список, но не меняет технические детали
                    BtnEdit.IsEnabled = false;
                    break;
                    // "Администратор": все кнопки доступны по умолчанию
            }
        }
        private void InitializeData()
        {
            _allRequests = new ObservableCollection<RepairRequest>
                {
                    new RepairRequest { Id = "REQ-250501", Date = "01.05.2025", Type = "УЗИ", Model = "Mindray DC-80", Problem = "Нет изображения", Client = "Иванов И.И.", Phone = "89991112233", Status = "Завершена", Stage = "Готово к выдаче", Responsible = "Петров А.С.", CompletionDate = DateTime.Now.AddDays(-2) },
                    new RepairRequest { Id = "REQ-250502", Date = "02.05.2025", Type = "Рентген", Model = "Siemens Ysio", Problem = "Шум при сканировании", Client = "Сидоров В.В.", Phone = "89992223344", Status = "В процессе ремонта", Stage = "В процессе ремонта", Responsible = "Кузнецов Д.Е." },
                    new RepairRequest { Id = "REQ-250503", Date = "03.05.2025", Type = "УЗИ", Model = "Philips EPIQ 7", Problem = "Сброс настроек", Client = "Смирнова Е.К.", Phone = "89993334455", Status = "Завершена", Stage = "Готово к выдаче", Responsible = "Петров А.С.", CompletionDate = DateTime.Now.AddDays(-1) }
                };

            _view = new ListCollectionView(_allRequests);
            DgRequests.ItemsSource = _view;
        }
        // 🔍 Поиск по номеру или параметрам
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string filter = TxtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filter))
            {
                ClearSearch_Click(sender, e);
                return;
            }

            _view.Filter = item =>
            {
                var req = (RepairRequest)item;
                return req.Id.ToLower().Contains(filter) ||
                       req.Type.ToLower().Contains(filter) ||
                       req.Model.ToLower().Contains(filter) ||
                       req.Client.ToLower().Contains(filter) ||
                       req.Status.ToLower().Contains(filter);
            };
        }
        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            _view.Filter = null;
        }
        // Автоматический поиск при вводе (убираем необходимость кнопки "Найти")
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Search_Click(sender, e); // Переиспользуем существующую логику поиска
        }

        // ➕ Добавление
        private void OpenAddWindow_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddRequestWindow();
            if (addWindow.ShowDialog() == true) // Ждём, пока пользователь нажмёт "Сохранить"
            {
                _allRequests.Add(addWindow.CreatedRequest); // Добавляем в коллекцию
                ClearSearch_Click(sender, e); // Сбрасываем фильтр, чтобы новую заявку было видно
            }
        }

        // ✏️ Редактирование + Уведомление о смене статуса
        private void OpenEditWindow_Click(object sender, RoutedEventArgs e)
        {
            if (DgRequests.SelectedItem is not RepairRequest selectedRequest)
            {
                MessageBox.Show("Выберите заявку из списка для редактирования.", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string originalStatus = selectedRequest.Status; // Запоминаем статус ДО редактирования

            var editWindow = new EditRequestWindow(selectedRequest);
            editWindow.ShowDialog();

            // 📢 Уведомление о смене статуса (по ТЗ)
            if (originalStatus != selectedRequest.Status)
            {
                MessageBox.Show(
                    $"⚠️ Уведомление: Статус заявки {selectedRequest.Id} изменён!\n" +
                    $"Было: {originalStatus}\n" +
                    $"Стало: {selectedRequest.Status}",
                    "Смена статуса", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void OpenStatistics_Click(object sender, RoutedEventArgs e)
        {
            var statsWindow = new StatisticsWindow(_allRequests);
            statsWindow.ShowDialog();
        }
    }
}