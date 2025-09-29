using System;
using System.Windows;
using System.Windows.Controls;
using System.Data;
using Microsoft.Win32;
using System.IO;
using ClosedXML.Excel;

namespace RR.Pages
{
    public partial class MenuPage : Page
    {
        private Frame _mainFrame;
        private bool _isAdmin;

        public MenuPage(Frame mainFrame, bool isAdmin)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            _isAdmin = isAdmin;

            // Navigation buttons
            UsersButton.Click += UsersButton_Click;
            ClientsButton.Click += ClientsButton_Click;
            RequestsButton.Click += RequestsButton_Click;
            ReportsButton.Click += ReportsButton_Click;
            CalculationsButton.Click += CalculationsButton_Click;
            UserStatsButton.Click += UserStatsButton_Click;

            // Export buttons
            ExportUsersButton.Click += (s, e) => ExportToExcel("Users", GetDemoUsersData());
            ExportClientsButton.Click += (s, e) => ExportToExcel("Clients", GetDemoClientsData());
            ExportRequestsButton.Click += (s, e) => ExportToExcel("Requests", GetDemoRequestsData());
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new UsersPage(_mainFrame, _isAdmin));
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new ClientsPage(_mainFrame, _isAdmin));
        }

        private void RequestsButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new RequestsPage(_mainFrame, _isAdmin));
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new ReportsPage(_mainFrame, _isAdmin));
        }

        private void CalculationsButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new CalculationsPage());
        }

        private void UserStatsButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new UserStatsPage());
        }

        private DataTable GetDemoUsersData()
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Имя", typeof(string));
            table.Columns.Add("Фамилия", typeof(string));
            table.Columns.Add("Должность", typeof(string));

            table.Rows.Add(1, "Иван", "Иванов", "Администратор");
            table.Rows.Add(2, "Петр", "Петров", "Оператор");
            table.Rows.Add(3, "Анна", "Сидорова", "Менеджер");
            return table;
        }

        private DataTable GetDemoClientsData()
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Название", typeof(string));
            table.Columns.Add("Адрес", typeof(string));
            table.Columns.Add("Телефон", typeof(string));

            table.Rows.Add(1, "ООО Компания 1", "ул. Ленина, 1", "+7(999)111-22-33");
            table.Rows.Add(2, "ИП Иванов", "пр. Мира, 10", "+7(999)444-55-66");
            table.Rows.Add(3, "АО Предприятие", "ул. Гагарина, 5", "+7(999)777-88-99");
            return table;
        }

        private DataTable GetDemoRequestsData()
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Клиент", typeof(string));
            table.Columns.Add("Тип заявки", typeof(string));
            table.Columns.Add("Статус", typeof(string));
            table.Columns.Add("Дата", typeof(DateTime));

            table.Rows.Add(1, "ООО Компания 1", "Подключение", "В работе", DateTime.Now.AddDays(-2));
            table.Rows.Add(2, "ИП Иванов", "Ремонт", "Завершена", DateTime.Now.AddDays(-5));
            table.Rows.Add(3, "АО Предприятие", "Консультация", "Новая", DateTime.Now);
            return table;
        }

        private void ExportToExcel(string tableName, DataTable dataTable)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    FileName = $"{tableName}_Report_{DateTime.Now:yyyy-MM-dd}"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add(dataTable, tableName);
                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show($"Отчет успешно сохранен в файл: {saveFileDialog.FileName}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
} 