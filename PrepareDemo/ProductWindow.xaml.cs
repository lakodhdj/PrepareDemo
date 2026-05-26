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
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        // Подключение базы данных
        private Entities _db = new Entities();

        // Объект для вывода сообщений
        private MsgHelper _mh = new MsgHelper();

        // Список всех товаров
        private List<ProductViewModels> _allProducts;

        // Варианты сортировки
        private string[] _sortingTypes = new string[]
        {
            "По умолчанию",
            "По убыванию",
            "По возрастанию"
        };

        // Варианты фильтрации
        private List<string> _filteringTypes = new List<string>()
        {
            "Все поставщики"
        };

        // Конструктор окна
        public ProductWindow()
        {
            InitializeComponent(); // Загрузка интерфейса

            LoadUI(); // Проверка прав пользователя
            LoadProducts(); // Загрузка товаров
            LoadData(); // Загрузка данных в ComboBox и информации о пользователе
        }

        // Настройка интерфейса в зависимости от роли пользователя
        private void LoadUI()
        {
            User user = CurrentSession.CurrentUser;

            // Если пользователь не вошёл или это гость
            if (user == null || user.RoleId == 3)
            {
                // Скрываем админ-панель
                AdminPanel.Visibility = Visibility.Collapsed;

                // Скрываем кнопку создания товара
                CreateButton.Visibility = Visibility.Collapsed;
            }
        }

        // Загрузка данных в элементы интерфейса
        private void LoadData()
        {
            // Заполняем ComboBox сортировки
            SortingComboBox.ItemsSource = _sortingTypes;

            // Добавляем поставщиков в фильтр
            _filteringTypes.AddRange(_db.Provider.Select(p => p.name));

            // Заполняем ComboBox фильтрации
            FilteringComboBox.ItemsSource = _filteringTypes;

            // Получаем текущего пользователя
            var user = CurrentSession.CurrentUser;

            // Если пользователь авторизован
            if (user != null)
            {
                // Показываем имя и фамилию
                FullUserName.Text = $"{user.FirstName} {user.LastName}";
            }
        }

        // Загрузка товаров из базы данных
        private void LoadProducts()
        {
            _allProducts = _db.Product

                // Подгружаем связанные таблицы
                .Include(p => p.Provider)
                .Include(p => p.Producer)
                .Include(p => p.Category)
                .Include(p => p.Unit)

                .ToList()

                // Преобразуем Product в ProductViewModels
                .Select(p => new ProductViewModels(p))
                .ToList();

            // Выводим товары в список
            ProductList.ItemsSource = _allProducts;
        }

        // Срабатывает при изменении фильтра, поиска или сортировки
        private void FilterChanged(object sender, EventArgs e) => ApplyFilters();

        // Метод поиска, фильтрации и сортировки
        private void ApplyFilters()
        {
            // Создаём запрос
            var query = _allProducts.AsQueryable();

            // Получаем текст поиска
            string text = SearchingTextBox.Text.ToLower();

            // Если строка поиска не пустая
            if (!string.IsNullOrWhiteSpace(text))
            {
                // Ищем совпадения
                query = query.Where(p =>
                    p.Name.ToLower().Contains(text) ||
                    p.Description.ToLower().Contains(text) ||
                    p.Provider.name.ToLower().Contains(text) ||
                    p.Producer.name.ToLower().Contains(text));
            }

            // Получаем выбранный фильтр
            var filter = (FilteringComboBox.SelectedItem as string)?
                .Trim()
                .ToLower();

            // Если выбран конкретный поставщик
            if (!string.IsNullOrEmpty(filter) &&
                filter != "все поставщики")
            {
                // Оставляем товары только этого поставщика
                query = query.Where(p =>
                    p.Provider.name.ToLower() == filter);
            }

            // Проверяем выбранную сортировку
            switch (SortingComboBox.SelectedIndex)
            {
                // По убыванию количества
                case 1:
                    query = query.OrderByDescending(p => p.StockQuantity);
                    break;

                // По возрастанию количества
                case 2:
                    query = query.OrderBy(p => p.StockQuantity);
                    break;
            }

            // Обновляем список товаров
            ProductList.ItemsSource = query.ToList();
        }

        // Редактирование товара
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var user = CurrentSession.CurrentUser;

            // Проверка прав
            if (user == null || user.RoleId == 3)
            {
                _mh.ShowWarning("Нет прав на редактирование");
                return;
            }

            try
            {
                // Получаем id товара из кнопки
                int id = (int)((Button)sender).Tag;

                // Открываем окно редактирования
                new AddEditProductWindow(id).Show();

                // Закрываем текущее окно
                Close();
            }
            catch (Exception ex)
            {
                // Показываем ошибку
                _mh.ShowError("Ошибка:\n" + ex.Message);
            }
        }

        // Удаление товара
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем id товара
            int id = (int)((Button)sender).Tag;

            // Получаем текущего пользователя
            var user = CurrentSession.CurrentUser;

            // Проверка прав
            if (user == null || user.RoleId == 3)
            {
                _mh.ShowWarning("Нет прав на удаление");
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
                // Ищем товар в базе
                var product = _db.Product
                    .FirstOrDefault(p => p.id == id);

                // Если товар не найден
                if (product == null)
                    return;

                // Удаляем товар
                _db.Product.Remove(product);

                // Сохраняем изменения
                _db.SaveChanges();

                // Удаляем товар из списка
                var item = _allProducts
                    .FirstOrDefault(p => p.id == id);

                if (item != null)
                {
                    _allProducts.Remove(item);

                    // Обновляем список
                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                // Сообщение об ошибке
                MessageBox.Show(
                    "Ошибка удаления:\n" +
                    ex.InnerException?.Message ?? ex.Message);
            }
        }

        // Переход в окно заказов
        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            new OrderWindow().Show();

            // Закрываем текущее окно
            Close();
        }

        // Открытие окна добавления товара
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            // null означает создание нового товара
            new AddEditProductWindow(null).Show();

            Close();
        }

        // Выход из аккаунта
        private void LogOutButton_Click(object sender, RoutedEventArgs e)
        {
            // Удаляем текущего пользователя
            CurrentSession.CurrentUser = null;

            // Возвращаемся на окно авторизации
            new MainWindow().Show();

            Close();
        }
    }
}