// Program.cs
using System;
using System.Windows.Forms; // Необходимо для Application.EnableVisualStyles и STAThread

namespace LibrarySystem // Убедитесь, что namespace совпадает с именем проекта
{
    internal static class Program
    {
        /// <summary>
        ///  Главная точка входа для приложения.
        /// </summary>
        [STAThread] // Этот атрибут жизненно важен для Windows Forms
        static void Main()
        {
            // Используем старый способ инициализации для .NET 5.0
            Application.EnableVisualStyles(); // Включает визуальные стили Windows
            Application.SetCompatibleTextRenderingDefault(false); // Рекомендуется для Windows Forms
            Application.Run(new Form1()); // Запускаем нашу пользовательскую форму
        }
    }
}