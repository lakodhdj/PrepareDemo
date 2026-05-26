using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrepareDemo
{
    // Статический класс для хранения данных текущей сессии
    public static class CurrentSession
    {
        // Свойство для хранения текущего пользователя
        // После авторизации сюда сохраняется пользователь
        public static User CurrentUser { get; set; }
    }
}