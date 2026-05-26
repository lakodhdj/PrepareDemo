using System; // Базовые классы C#
using System.Collections.Generic;
using System.Linq; // Нужен для работы с LINQ-запросами
using System.Text;
using System.Threading.Tasks;
using System.Windows; // Основные классы WPF
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PrepareDemo.Helper; // Подключение папки Helper

namespace PrepareDemo
{
    // Главное окно программы
    public partial class MainWindow : Window
    {
        // Подключение базы данных
        private Entities _db = new Entities();

        // Объект для вывода сообщений об ошибках
        private MsgHelper _mh = new MsgHelper();

        public MainWindow()
        {
            InitializeComponent();
        }

        // Срабатывает при нажатии кнопки "Войти"
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем логин из текстового поля
            string login = LoginEnter.Text;

            // Получаем пароль из PasswordBox
            string password = PasswordEnter.Password;

            // Ищем пользователя в базе данных
            // Проверяем совпадение логина и пароля
            var user = _db.User
                .Where(u => u.Login == login && u.Password == password)
                .FirstOrDefault();

            // Если пользователь не найден
            if (user == null)
            {
                // Показываем сообщение об ошибке
                _mh.ShowError("Неверный логин или пароль");
            }
            else
            {
                // Сохраняем текущего пользователя в сессию
                CurrentSession.CurrentUser = user;

                // Открываем окно с товарами
                new ProductWindow().Show();

                // Закрываем текущее окно авторизации
                Close();
            }
        }

        // Срабатывает при нажатии кнопки "Гость"
        private void QuestButton_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно с товарами без авторизации
            new ProductWindow().Show();

            // Закрываем текущее окно
            Close();
        }
    }
}