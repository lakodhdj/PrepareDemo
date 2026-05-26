using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations; // Нужен для AddOrUpdate()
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
using PrepareDemo.Helper; // Подключение вспомогательных классов

namespace PrepareDemo
{
    /// <summary>
    /// Логика взаимодействия для AddEditOrderWindow.xaml
    /// </summary>
    public partial class AddEditOrderWindow : Window
    {
        // Подключение базы данных
        private Entities _db = new Entities();

        // Класс для вывода сообщений
        private MsgHelper _mh = new MsgHelper();

        // Проверка: редактирование или создание
        private bool _isEditing;

        // Объект заказа
        private Order _order;

        // Конструктор окна
        public AddEditOrderWindow(int? id)
        {
            InitializeComponent(); // Загрузка интерфейса

            // Если id нет — создаём новый заказ
            if (id == null)
            {
                _isEditing = false;
            }
            else
            {
                // Если id есть — редактируем заказ
                _isEditing = true;

                // Ищем заказ в базе данных
                _order = _db.Order.Find(id);
            }

            // Загружаем данные
            LoadData();
        }

        // Загрузка данных в ComboBox
        private void LoadData()
        {
            // Получаем статусы заказа
            var statuses = _db.OrderStatus.ToList();

            // Получаем пункты выдачи
            var pickUpPoints = _db.PickUpPoint.ToList();

            // Заполняем ComboBox статусов
            OrderStatus.ItemsSource = statuses;

            // Выбираем первый элемент
            OrderStatus.SelectedIndex = 0;

            // Показываем название статуса
            OrderStatus.DisplayMemberPath = "name";

            // Значение будет id
            OrderStatus.SelectedValuePath = "id";

            // Заполняем ComboBox пунктов выдачи
            OrderPickUpPoint.ItemsSource = pickUpPoints;

            // Выбираем первый элемент
            OrderPickUpPoint.SelectedIndex = 0;

            // Показываем полный адрес
            OrderPickUpPoint.DisplayMemberPath = "FullAddress";

            // Значение будет id
            OrderPickUpPoint.SelectedValuePath = "id";

            // Если редактируем заказ
            if (_isEditing == true)
            {
                // Заполняем поля данными заказа
                FillData();
            }
        }

        // Заполнение полей данными заказа
        private void FillData()
        {
            // Код заказа
            OrderCode.Text = _order.Code.ToString();

            // Дата доставки
            OrderDataDelivery.SelectedDate = _order.OrderDelivery;

            // Дата заказа
            OrderDataOrder.SelectedDate = _order.OrderDate;

            // ID клиента
            OrderCustomerID.Text = _order.CustomerID.ToString();

            // Выбранный пункт выдачи
            OrderPickUpPoint.SelectedValue = _order.PickUpAdressID;

            // Выбранный статус
            OrderStatus.SelectedValue = _order.StatusID;
        }

        // Кнопка выхода
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно заказов
            new OrderWindow().Show();

            // Закрываем текущее окно
            Close();
        }

        // Кнопка сохранения
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Если редактируем
            if (_isEditing == true)
            {
                UpdateOrder();
            }
            else
            {
                // Если создаём новый заказ
                CreateOrder();
            }
        }

        // Метод редактирования заказа
        private void UpdateOrder()
        {
            // Получаем данные из полей
            int code = Convert.ToInt32(OrderCode.Text);

            DateTime? orderDelivery =
                OrderDataDelivery.SelectedDate;

            DateTime? orderDate =
                OrderDataOrder.SelectedDate;

            int orderCustomerId =
                Convert.ToInt32(OrderCustomerID.Text);

            // Заполняем объект заказа
            _order.Code = code;
            _order.OrderDelivery = orderDelivery;
            _order.OrderDate = orderDate;
            _order.CustomerID = orderCustomerId;

            // Получаем выбранный пункт выдачи
            _order.PickUpAdressID =
                (int)OrderPickUpPoint.SelectedValue;

            // Получаем выбранный статус
            _order.StatusID =
                (int)OrderStatus.SelectedValue;

            // Обновляем заказ в базе
            _db.Order.AddOrUpdate(_order);

            // Сохраняем изменения
            _db.SaveChanges();

            // Возвращаемся назад
            ExitButton_Click(null, null);
        }

        /// <summary>
        /// Метод создания нового заказа.
        /// Считывает данные из полей,
        /// создаёт объект Order
        /// и сохраняет его в базе данных.
        /// </summary>
        private void CreateOrder()
        {
            // Создаём новый заказ
            Order order = new Order();

            // Получаем данные из полей
            int code = Convert.ToInt32(OrderCode.Text);

            DateTime? orderDelivery =
                OrderDataDelivery.SelectedDate;

            DateTime? orderDate =
                OrderDataOrder.SelectedDate;

            int orderCustomerId =
                Convert.ToInt32(OrderCustomerID.Text);

            // Заполняем объект заказа
            order.Code = code;
            order.OrderDelivery = orderDelivery;
            order.OrderDate = orderDate;
            order.CustomerID = orderCustomerId;

            // Получаем выбранный пункт выдачи
            order.PickUpAdressID =
                (int)OrderPickUpPoint.SelectedValue;

            // Получаем выбранный статус
            order.StatusID =
                (int)OrderStatus.SelectedValue;

            // Добавляем заказ в базу
            _db.Order.AddOrUpdate(order);

            // Сохраняем изменения
            _db.SaveChanges();

            // Возвращаемся назад
            ExitButton_Click(null, null);
        }
    }
}