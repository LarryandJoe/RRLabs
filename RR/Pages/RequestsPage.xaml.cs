using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Data;
using System.Linq;

namespace RR.Pages
{
    public partial class RequestsPage : Page
    {
        private Frame _mainFrame;
        private bool _isAdmin;
        private List<Request> _requests;

        public RequestsPage(Frame mainFrame, bool isAdmin)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            _isAdmin = isAdmin;
            _requests = GetDemoRequests();
            
            BackButton.Click += (s, e) => _mainFrame.GoBack();
            AddButton.Click += AddButton_Click;
            DeleteButton.Click += DeleteButton_Click;
            EditButton.Click += EditButton_Click;
            SearchButton.Click += SearchButton_Click;

            if (!_isAdmin)
            {
                AddButton.IsEnabled = false;
                DeleteButton.IsEnabled = false;
                EditButton.IsEnabled = false;
            }
            LoadRequests();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new AddRequestPage(_mainFrame));
        }

        private void LoadRequests()
        {
            try
            {
                var dataTable = new DataTable();
                dataTable.Columns.Add("ID", typeof(int));
                dataTable.Columns.Add("Клиент", typeof(string));
                dataTable.Columns.Add("Тип заявки", typeof(string));
                dataTable.Columns.Add("Статус", typeof(string));
                dataTable.Columns.Add("Дата", typeof(DateTime));

                foreach (var request in _requests)
                {
                    dataTable.Rows.Add(request.Id, request.Client, request.Type, request.Status, request.Date);
                }

                RequestsDataGrid.ItemsSource = dataTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsDataGrid.SelectedItem != null)
            {
                var row = ((DataRowView)RequestsDataGrid.SelectedItem).Row;
                var id = (int)row["ID"];
                _requests.RemoveAll(r => r.Id == id);
                LoadRequests();
                MessageBox.Show("Заявка успешно удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите заявку для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsDataGrid.SelectedItem != null)
            {
                var row = ((DataRowView)RequestsDataGrid.SelectedItem).Row;
                var id = (int)row["ID"];
                var request = _requests.FirstOrDefault(r => r.Id == id);
                if (request != null)
                {
                    MessageBox.Show($"Редактирование заявки: {request.Client} - {request.Type}", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите заявку для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция поиска будет реализована позже", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private List<Request> GetDemoRequests()
        {
            return new List<Request>
            {
                new Request { Id = 1, Client = "ООО Компания 1", Type = "Подключение", Status = "В работе", Date = DateTime.Now.AddDays(-2) },
                new Request { Id = 2, Client = "ИП Иванов", Type = "Ремонт", Status = "Завершена", Date = DateTime.Now.AddDays(-5) },
                new Request { Id = 3, Client = "АО Предприятие", Type = "Консультация", Status = "Новая", Date = DateTime.Now }
            };
        }

        public class Request
        {
            public int Id { get; set; }
            public string Client { get; set; }
            public string Type { get; set; }
            public string Status { get; set; }
            public DateTime Date { get; set; }
        }
    }
} 