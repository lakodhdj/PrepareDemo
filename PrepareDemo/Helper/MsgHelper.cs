using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows; // Нужен для MessageBox

namespace PrepareDemo.Helper
{
    // Класс для вывода сообщений пользователю
    public class MsgHelper
    {
        // Метод для вывода обычной информации
        public void ShowInfo(string msg)
        {
            MessageBox.Show(
                msg, // Текст сообщения
                "Информация", // Заголовок окна
                MessageBoxButton.OK, // Кнопка OK
                MessageBoxImage.Information // Значок информации
            );
        }

        // Метод для вывода ошибки
        public void ShowError(string msg)
        {
            MessageBox.Show(
                msg, // Текст сообщения
                "Ошибка", // Заголовок окна
                MessageBoxButton.OK, // Кнопка OK
                MessageBoxImage.Error // Значок ошибки
            );
        }

        // Метод для вывода предупреждения
        public void ShowWarning(string msg)
        {
            MessageBox.Show(
                msg, // Текст сообщения
                "Внимание", // Заголовок окна
                MessageBoxButton.OK, // Кнопка OK
                MessageBoxImage.Warning // Значок предупреждения
            );
        }
    }
}