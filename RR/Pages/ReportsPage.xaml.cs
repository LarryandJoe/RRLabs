using System;
using System.Windows;
using System.Windows.Controls;
using System.Data;
using Microsoft.Win32;
using ClosedXML.Excel;

namespace RR.Pages
{
    public partial class ReportsPage : Page
    {
        private Frame _mainFrame;
        private bool _isAdmin;

        public ReportsPage(Frame mainFrame, bool isAdmin)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            _isAdmin = isAdmin;
            BackButton.Click += (s, e) => _mainFrame.GoBack();
            GenerateReportButton.Click += GenerateReportButton_Click;
        }

        private void GenerateReportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    FileName = $"Отчет_{DateTime.Now:yyyy-MM-dd}"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        // Отчет по пользователям
                        var usersWorksheet = workbook.Worksheets.Add("Пользователи");
                        var usersTable = new DataTable();
                        usersTable.Columns.Add("ID", typeof(int));
                        usersTable.Columns.Add("Имя", typeof(string));
                        usersTable.Columns.Add("Фамилия", typeof(string));
                        usersTable.Columns.Add("Должность", typeof(string));

                        usersTable.Rows.Add(1, "Иван", "Иванов", "Администратор");
                        usersTable.Rows.Add(2, "Петр", "Петров", "Оператор");
                        usersTable.Rows.Add(3, "Анна", "Сидорова", "Менеджер");

                        usersWorksheet.Cell(1, 1).InsertTable(usersTable);
                        usersWorksheet.Columns().AdjustToContents();

                        // Отчет по клиентам
                        var clientsWorksheet = workbook.Worksheets.Add("Клиенты");
                        var clientsTable = new DataTable();
                        clientsTable.Columns.Add("ID", typeof(int));
                        clientsTable.Columns.Add("Название", typeof(string));
                        clientsTable.Columns.Add("Адрес", typeof(string));
                        clientsTable.Columns.Add("Телефон", typeof(string));

                        clientsTable.Rows.Add(1, "ООО Компания 1", "ул. Ленина, 1", "+7(999)111-22-33");
                        clientsTable.Rows.Add(2, "ИП Иванов", "пр. Мира, 10", "+7(999)444-55-66");
                        clientsTable.Rows.Add(3, "АО Предприятие", "ул. Гагарина, 5", "+7(999)777-88-99");

                        clientsWorksheet.Cell(1, 1).InsertTable(clientsTable);
                        clientsWorksheet.Columns().AdjustToContents();

                        // Отчет по заявкам
                        var requestsWorksheet = workbook.Worksheets.Add("Заявки");
                        var requestsTable = new DataTable();
                        requestsTable.Columns.Add("ID", typeof(int));
                        requestsTable.Columns.Add("Клиент", typeof(string));
                        requestsTable.Columns.Add("Тип заявки", typeof(string));
                        requestsTable.Columns.Add("Статус", typeof(string));
                        requestsTable.Columns.Add("Дата", typeof(DateTime));

                        requestsTable.Rows.Add(1, "ООО Компания 1", "Подключение", "В работе", DateTime.Now.AddDays(-2));
                        requestsTable.Rows.Add(2, "ИП Иванов", "Ремонт", "Завершена", DateTime.Now.AddDays(-5));
                        requestsTable.Rows.Add(3, "АО Предприятие", "Консультация", "Новая", DateTime.Now);

                        requestsWorksheet.Cell(1, 1).InsertTable(requestsTable);
                        requestsWorksheet.Columns().AdjustToContents();

                        // Сохраняем файл
                        workbook.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show($"Отчет успешно сохранен в файл: {saveFileDialog.FileName}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
} 