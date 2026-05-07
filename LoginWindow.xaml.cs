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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public User LoggedUser { get; private set; }
        // Демо-база пользователей
        private readonly Dictionary<string, (string Pass, string Role)> _users = new()
        {
            { "admin", ("admin", "Администратор") },
            { "eng",   ("eng",   "Инженер") },
            { "op",    ("op",    "Оператор") }
        };
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string pass = PwbPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                TxtError.Text = "Заполните все поля";
                return;
            }

            if (_users.TryGetValue(login, out var userData) && userData.Pass == pass)
            {
                LoggedUser = new User { Login = login, Role = userData.Role };
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                TxtError.Text = "Неверный логин или пароль";
                PwbPassword.Clear();
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
