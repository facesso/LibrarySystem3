// Form1.cs
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LibrarySystem; // Подключаем пространство имен нашей библиотечной системы

namespace LibrarySystem // Убедитесь, что namespace совпадает с именем проекта
{
    // Объявляем класс Form1, наследуемый от Form
    public partial class Form1 : Form
    {
        // Объявляем элементы управления (кнопки)
        private Button btnSaveText;
        private Button btnLoadText;
        private Button btnSaveJson;
        private Button btnLoadJson;
        private TextBox textBoxOutput; // Добавим текстовое поле для вывода информации

        // Объявляем экземпляр данных библиотеки
        private DataService.LibraryData libraryData;

        // Конструктор формы
        public Form1()
        {
            // Инициализируем экземпляр данных
            libraryData = new DataService.LibraryData();

            // Вызываем метод для инициализации компонентов (кнопок, текстбокса)
            InitializeComponent();

            // Загружаем данные из JSON при запуске формы (аналогично Program.cs из Отчета 2)
            LoadDataOnStartup();
        }

        // Метод для инициализации компонентов формы
        private void InitializeComponent()
        {
            this.Text = "Библиотечная Система - GUI";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Инициализация текстового поля для вывода
            textBoxOutput = new TextBox();
            textBoxOutput.Multiline = true;
            textBoxOutput.ScrollBars = ScrollBars.Vertical;
            textBoxOutput.ReadOnly = true;
            textBoxOutput.Location = new Point(10, 10);
            textBoxOutput.Size = new Size(this.ClientSize.Width - 20, 200);
            this.Controls.Add(textBoxOutput);

            int buttonWidth = 100;
            int buttonHeight = 30;
            int buttonSpacing = 10;
            int startX = 10;
            int startY = textBoxOutput.Bottom + buttonSpacing;

            // Кнопка Сохранить в JSON
            btnSaveJson = new Button();
            btnSaveJson.Text = "Сохранить JSON";
            btnSaveJson.Size = new Size(buttonWidth, buttonHeight);
            btnSaveJson.Location = new Point(startX, startY);
            btnSaveJson.Click += BtnSaveJson_Click; // Привязываем обработчик
            this.Controls.Add(btnSaveJson);

            // Кнопка Загрузить из JSON
            btnLoadJson = new Button();
            btnLoadJson.Text = "Загрузить JSON";
            btnLoadJson.Size = new Size(buttonWidth, buttonHeight);
            btnLoadJson.Location = new Point(btnSaveJson.Right + buttonSpacing, startY);
            btnLoadJson.Click += BtnLoadJson_Click; // Привязываем обработчик
            this.Controls.Add(btnLoadJson);

            // Кнопка Сохранить в текст
            btnSaveText = new Button();
            btnSaveText.Text = "Сохранить Text";
            btnSaveText.Size = new Size(buttonWidth, buttonHeight);
            btnSaveText.Location = new Point(btnLoadJson.Right + buttonSpacing, startY);
            btnSaveText.Click += BtnSaveText_Click; // Привязываем обработчик
            this.Controls.Add(btnSaveText);

            // Кнопка Загрузить из текста
            // Примечание: В предоставленном коде из Отчета 2 нет метода LoadDataFromText.
            // Для выполнения задания, мы реализуем загрузку из JSON в этой кнопке,
            // так как полноценная реализация парсера текста не предусмотрена.
            btnLoadText = new Button();
            btnLoadText.Text = "Загрузить Text (JSON)";
            btnLoadText.Size = new Size(buttonWidth, buttonHeight);
            btnLoadText.Location = new Point(btnSaveText.Right + buttonSpacing, startY);
            btnLoadText.Click += BtnLoadText_Click; // Привязываем обработчик
            this.Controls.Add(btnLoadText);

            // Обновляем размеры, если форма изменяется
            this.Resize += (s, e) =>
            {
                textBoxOutput.Width = this.ClientSize.Width - 20;
                textBoxOutput.Height = this.ClientSize.Height - btnLoadText.Bottom - 20;
                // Переставляем кнопки при изменении размера (базовая логика)
                int totalButtonWidth = btnLoadText.Right - btnSaveJson.Left;
                int startXNew = (this.ClientSize.Width - totalButtonWidth) / 2;
                int offset = startXNew - btnSaveJson.Left;
                btnSaveJson.Location = new Point(btnSaveJson.Left + offset, btnSaveJson.Top);
                btnLoadJson.Location = new Point(btnLoadJson.Left + offset, btnLoadJson.Top);
                btnSaveText.Location = new Point(btnSaveText.Left + offset, btnSaveText.Top);
                btnLoadText.Location = new Point(btnLoadText.Left + offset, btnLoadText.Top);
                textBoxOutput.Width = this.ClientSize.Width - 20;
                textBoxOutput.Height = this.ClientSize.Height - btnLoadText.Bottom - 20;
            };
        }

        // Метод, вызываемый при запуске формы
        private void LoadDataOnStartup()
        {
            try
            {
                // Пытаемся загрузить данные из JSON файла при запуске
                libraryData = DataService.LoadDataFromJson();
                textBoxOutput.AppendText("Данные загружены из JSON при запуске.\n");
                textBoxOutput.AppendText($"Загружено: {libraryData.Books.Count} книг, {libraryData.Readers.Count} читателей, {libraryData.Loans.Count} выдач, {libraryData.Returns.Count} возвратов.\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных при запуске: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxOutput.AppendText($"Ошибка при загрузке данных при запуске: {ex.Message}\n");
            }
        }

        // Обработчик события нажатия кнопки "Сохранить JSON"
        private void BtnSaveJson_Click(object sender, EventArgs e)
        {
            try
            {
                DataService.SaveDataToJson(libraryData);
                textBoxOutput.AppendText("Данные сохранены в JSON.\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении в JSON: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxOutput.AppendText($"Ошибка при сохранении в JSON: {ex.Message}\n");
            }
        }

        // Обработчик события нажатия кнопки "Загрузить JSON"
        private void BtnLoadJson_Click(object sender, EventArgs e)
        {
            try
            {
                // Загружаем данные из JSON файла
                var loadedData = DataService.LoadDataFromJson();
                // Присваиваем загруженные данные нашему экземпляру
                libraryData = loadedData;
                textBoxOutput.AppendText("Данные загружены из JSON.\n");
                textBoxOutput.AppendText($"Загружено: {libraryData.Books.Count} книг, {libraryData.Readers.Count} читателей, {libraryData.Loans.Count} выдач, {libraryData.Returns.Count} возвратов.\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке из JSON: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxOutput.AppendText($"Ошибка при загрузке из JSON: {ex.Message}\n");
            }
        }

        // Обработчик события нажатия кнопки "Сохранить Text"
        private void BtnSaveText_Click(object sender, EventArgs e)
        {
            try
            {
                DataService.SaveDataToText(libraryData);
                textBoxOutput.AppendText("Данные сохранены в текстовый файл.\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении в текст: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxOutput.AppendText($"Ошибка при сохранении в текст: {ex.Message}\n");
            }
        }

        // Обработчик события нажатия кнопки "Загрузить Text"
        // ВАЖНО: В текущей реализации DataService нет метода LoadDataFromText.
        // Как указано в задании и в предыдущем обсуждении, мы реализуем загрузку из JSON
        // в качестве альтернативы, так как текстовый файл не структурирован для простого парсинга.
        private void BtnLoadText_Click(object sender, EventArgs e)
        {
            // Показываем сообщение пользователю
            MessageBox.Show("Метод загрузки из текстового файла не реализован.\n" +
                            "Вместо этого, загружаем данные из JSON файла 'library_data.json'.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Вызываем логику загрузки из JSON
            BtnLoadJson_Click(sender, e);
        }
    }
}