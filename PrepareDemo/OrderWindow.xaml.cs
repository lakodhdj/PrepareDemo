using System;
using System.Collections.Generic;
using System.Linq; // Нужен для LINQ-запросов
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
using PrepareDemo.Helper; // Подключение вспомогательных классов
using PrepareDemo.ViewModels; // Подключение ViewModel
using System.Data.Entity; // Нужен для Include()

namespace PrepareDemo
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        // Подключение базы данных
        private Entities _db = new Entities();

        // Класс для вывода сообщений
        private MsgHelper _mh = new MsgHelper();

        // Список всех заказов
        private List<OrderViewModels> _allOrders;

        // Варианты сортировки
        private string[] _sortingTypes = new string[]
        {
            "По умолчанию",
            "По убыванию",
            "По возрастанию"
        };

        // Варианты фильтрации
        private List<string> _filteringTypes = new List<string>
        {
            "Все пункты выдачи"
        };

        // Конструктор окна
        public OrderWindow()
        {
            InitializeComponent(); // Загрузка интерфейса

            LoadUI(); // Проверка прав пользователя
            LoadOrders(); // Загрузка заказов
            LoadData(); // Загрузка данных в ComboBox и информации о пользователе
        }

        // Срабатывает при изменении фильтра, поиска или сортировки
        private void FilterChanged(object sender, EventArgs e) => ApplyFilters();

        // Метод фильтрации, поиска и сортировки заказов
        private void ApplyFilters()
        {
            // Создаём запрос
            var query = _allOrders.AsQueryable();

            // Получаем текст поиска
            string text = SearchingTextBox.Text.ToLower();

            // Если строка поиска не пустая
            if (!string.IsNullOrWhiteSpace(text))
            {
                // Ищем совпадения
                query = query.Where(o =>
                    o.PickUpPoint.Street.ToLower().Contains(text) ||
                    o.PickUpPoint.City.ToLower().Contains(text) ||
                    o.PickUpPoint.House.ToString().ToLower().Contains(text) ||
                    o.Code.ToString().ToLower().Contains(text) ||
                    o.OrderStatus.name.ToLower().Contains(text));
            }

            // Получаем выбранный фильтр
            var filter = (FilteringComboBox.SelectedItem as string)?
                .Trim()
                .ToLower();

            // Если выбран конкретный пункт выдачи
            if (filter != null && filter != "все пункты выдачи")
            {
                // Показываем только нужные заказы
                query = query.Where(o =>
                    o.PickUpPoint.Street.ToLower() == filter);
            }

            // Проверяем выбранную сортировку
            switch (SortingComboBox.SelectedIndex)
            {
                // Сортировка по дате: новые сверху
                case 1:
                    query = query.OrderByDescending(o => o.OrderDate);
                    break;

                // Сортировка по дате: старые сверху
                case 2:
                    query = query.OrderBy(o => o.OrderDate);
                    break;
            }

            // Обновляем список заказов
            OrdersList.ItemsSource = query.ToList();
        }

        // Настройка интерфейса в зависимости от роли пользователя
        private void LoadUI()
        {
            User user = CurrentSession.CurrentUser;

            // Если пользователь не вошёл или это гость
            if (user == null || user.RoleId == 3)
            {
                // Скрываем панель администратора
                AdminPanelOrder.Visibility = Visibility.Collapsed;

                // Скрываем кнопку создания
                CreateButton.Visibility = Visibility.Collapsed;
            }
        }

        // Загрузка заказов из базы данных
        private void LoadOrders()
        {
            _allOrders = _db.Order

                // Подгружаем связанные таблицы
                .Include(o => o.PickUpPoint)
                .Include(o => o.OrderStatus)

                .ToList()

                // Преобразуем Order в OrderViewModels
                .Select(o => new OrderViewModels(o))
                .ToList();

            // Выводим список заказов
            OrdersList.ItemsSource = _allOrders;
        }

        // Загрузка данных в интерфейс
        private void LoadData()
        {
            // Заполняем ComboBox сортировки
            SortingComboBox.ItemsSource = _sortingTypes;

            // Добавляем улицы пунктов выдачи в фильтр
            _filteringTypes.AddRange(
                _db.PickUpPoint.Select(p => p.Street));

            // Заполняем ComboBox фильтрации
            FilteringComboBox.ItemsSource = _filteringTypes;

            // Получаем текущего пользователя
            var user = CurrentSession.CurrentUser;

            // Если пользователь авторизован
            if (user != null)
            {
                // Показываем имя и фамилию
                FullUserName.Text =
                    $"{user.FirstName} {user.LastName}";
            }
        }

        // Кнопка выхода назад в окно товаров
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно товаров
            new ProductWindow().Show();

            // Закрываем текущее окно
            Close();
        }

        // Удаление заказа
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем id заказа
            int id = (int)((Button)sender).Tag;

            // Получаем текущего пользователя
            var user = CurrentSession.CurrentUser;

            // Проверка прав
            if (user == null || user.RoleId == 3)
            {
                _mh.ShowWarning("Нет прав на создание");
                return;
            }

            // Подтверждение удаления
            if (MessageBox.Show(
                "Удалить товар?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question)
                != MessageBoxResult.Yes)

                return;

            try
            {
                // Ищем заказ в базе
                var order = _db.Order
                    .FirstOrDefault(o => o.id == id);

                // Если заказ не найден
                if (order == null)
                    return;

                // Удаляем заказ
                _db.Order.Remove(order);

                // Сохраняем изменения
                _db.SaveChanges();

                // Удаляем заказ из списка
                var item = _allOrders
                    .FirstOrDefault(o => o.id == id);

                if (item != null)
                {
                    _allOrders.Remove(item);

                    // Обновляем список заказов
                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                // Вывод ошибки
                _mh.ShowError("Ошибка удаления:\n" + ex.Message);
            }
        }

        // Открытие окна создания заказа
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            // null означает создание нового заказа
            new AddEditOrderWindow(null).Show();

            // Закрываем текущее окно
            Close();
        }

        // Редактирование заказа
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем текущего пользователя
            var user = CurrentSession.CurrentUser;

            // Проверка прав
            if (user == null || user.RoleId == 3)
            {
                _mh.ShowWarning("Нет прав на редактирование");
                return;
            }

            try
            {
                // Получаем id заказа
                int id = (int)((Button)sender).Tag;

                // Открываем окно редактирования
                new AddEditOrderWindow(id).Show();
            }

            catch (Exception ex)
            {
                // Вывод ошибки
                _mh.ShowError("Ошибка:\n" + ex.Message);
            }
        }
    }
}