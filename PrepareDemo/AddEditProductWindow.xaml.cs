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
    /// Логика взаимодействия для AddEditProductWindow.xaml
    /// </summary>
    public partial class AddEditProductWindow : Window
    {
        // Подключение базы данных
        private Entities _db = new Entities();

        // Класс для вывода сообщений
        private MsgHelper _mh = new MsgHelper();

        // Проверка: создание или редактирование
        private bool _isEditing;

        // Объект товара
        private Product _product;

        // Конструктор окна
        public AddEditProductWindow(int? id)
        {
            InitializeComponent(); // Загрузка интерфейса

            // Если id нет — создаём новый товар
            if (id == null)
            {
                _isEditing = false;
            }
            else
            {
                // Если id есть — редактируем товар
                _isEditing = true;

                // Ищем товар в базе данных
                _product = _db.Product.Find(id);
            }

            // Загружаем данные
            LoadData();
        }

        // Загрузка данных в ComboBox
        private void LoadData()
        {
            // Получаем данные из таблиц
            var units = _db.Unit.ToList();
            var providers = _db.Provider.ToList();
            var categories = _db.Category.ToList();
            var producers = _db.Producer.ToList();

            // Заполняем ComboBox единиц измерения
            ProductUnit.ItemsSource = units;
            ProductUnit.SelectedIndex = 0;
            ProductUnit.DisplayMemberPath = "name";
            ProductUnit.SelectedValuePath = "id";

            // Заполняем ComboBox поставщиков
            ProductProvider.ItemsSource = providers;
            ProductProvider.SelectedIndex = 0;
            ProductProvider.DisplayMemberPath = "name";
            ProductProvider.SelectedValuePath = "id";

            // Заполняем ComboBox категорий
            ProductCategory.ItemsSource = categories;
            ProductCategory.SelectedIndex = 0;
            ProductCategory.DisplayMemberPath = "name";
            ProductCategory.SelectedValuePath = "id";

            // Заполняем ComboBox производителей
            ProductProducer.ItemsSource = producers;
            ProductProducer.SelectedIndex = 0;
            ProductProducer.DisplayMemberPath = "name";
            ProductProducer.SelectedValuePath = "id";

            // Если редактируем товар
            if (_isEditing == true)
            {
                // Заполняем поля данными товара
                FillData();
            }
        }

        // Заполнение полей данными товара
        private void FillData()
        {
            ProductArticle.Text = _product.article;
            ProductName.Text = _product.Name;
            ProductPrice.Text = _product.Price.ToString();
            ProductDIscount.Text = _product.DIscount.ToString();
            ProductStockQuantity.Text = _product.StockQuantity.ToString();
            ProductDesc.Text = _product.Description.ToString();
            ProductPhoto.Text = _product.Photo;

            // Выбираем нужные значения в ComboBox
            ProductUnit.SelectedValue = _product.UnitId;
            ProductCategory.SelectedValue = _product.CategoryId;
            ProductProvider.SelectedValue = _product.ProviderId;
            ProductProducer.SelectedValue = _product.ProducerId;
        }

        // Кнопка отмены
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно товаров
            new ProductWindow().Show();

            // Закрываем текущее окно
            Close();
        }

        // Кнопка сохранения
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Если редактируем товар
            if (_isEditing == true)
            {
                UpdateProduct();
            }
            else
            {
                // Если создаём новый товар
                CreateProduct();
            }
        }

        /// <summary>
        /// Метод обновления товара.
        /// Изменяет данные товара и сохраняет их в базе.
        /// </summary>
        private void UpdateProduct()
        {
            // Получаем данные из полей
            string article = ProductArticle.Text;
            string name = ProductName.Text;
            string desc = ProductDesc.Text;

            // Проверка пустых полей
            if (string.IsNullOrWhiteSpace(article) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(desc))
            {
                _mh.ShowError("Проверьте заполнение полей");
                return;
            }

            // Проверка цены
            if (!int.TryParse(ProductPrice.Text, out int price))
            {
                _mh.ShowError("Проверьте правильность введенной цены");
            }

            // Проверка скидки
            if (!int.TryParse(ProductDIscount.Text, out int dicount))
            {
                _mh.ShowError("Проверьте правильность введенной скидки");
            }

            // Проверка количества
            if (!int.TryParse(ProductStockQuantity.Text, out int quantity))
            {
                _mh.ShowError("Проверьте правильность введенного количества");
            }

            // Заполняем объект товара
            _product.article = article;
            _product.Name = name;
            _product.Price = price;
            _product.StockQuantity = quantity;
            _product.Description = desc;
            _product.DIscount = dicount;

            // Получаем выбранные значения
            _product.UnitId = (int)ProductUnit.SelectedValue;
            _product.ProducerId = (int)ProductProducer.SelectedValue;
            _product.ProviderId = (int)ProductProvider.SelectedValue;
            _product.CategoryId = (int)ProductCategory.SelectedValue;

            // Обновляем товар в базе
            _db.Product.AddOrUpdate(_product);

            // Сохраняем изменения
            _db.SaveChanges();

            // Возвращаемся назад
            CancelButton_Click(null, null);
        }

        /// <summary>
        /// Метод создания нового товара.
        /// Создаёт объект Product и сохраняет его в базе.
        /// </summary>
        private void CreateProduct()
        {
            // Создаём новый объект товара
            Product product = new Product();

            // Получаем данные из полей
            string article = ProductArticle.Text;
            string name = ProductName.Text;
            string desc = ProductDesc.Text;

            // Проверка пустых полей
            if (string.IsNullOrWhiteSpace(article) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(desc))
            {
                _mh.ShowError("Проверьте заполнение полей");
                return;
            }

            // Проверка цены
            if (!int.TryParse(ProductPrice.Text, out int price))
            {
                _mh.ShowError("Проверьте правильность введенной цены");
            }

            // Проверка скидки
            if (!int.TryParse(ProductDIscount.Text, out int dicount))
            {
                _mh.ShowError("Проверьте правильность введенной скидки");
            }

            // Проверка количества
            if (!int.TryParse(ProductStockQuantity.Text, out int quantity))
            {
                _mh.ShowError("Проверьте правильность введенного количества");
            }

            // Заполняем объект товара
            product.article = article;
            product.Name = name;
            product.Price = price;
            product.StockQuantity = quantity;
            product.Description = desc;
            product.DIscount = dicount;

            // Получаем выбранные значения
            product.UnitId = (int)ProductUnit.SelectedValue;
            product.ProducerId = (int)ProductProducer.SelectedValue;
            product.ProviderId = (int)ProductProvider.SelectedValue;
            product.CategoryId = (int)ProductCategory.SelectedValue;

            // Добавляем товар в базу
            _db.Product.AddOrUpdate(product);

            // Сохраняем изменения
            _db.SaveChanges();

            // Возвращаемся назад
            CancelButton_Click(null, null);
        }
    }
}