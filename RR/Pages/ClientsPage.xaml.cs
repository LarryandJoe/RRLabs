using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Data;
using System.Linq;

namespace RR.Pages
{
    public partial class ClientsPage : Page
    {
        private Frame _mainFrame;
        private bool _isAdmin;
        private List<Client> _clients;

        public ClientsPage(Frame mainFrame, bool isAdmin)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            _isAdmin = isAdmin;
            _clients = GetDemoClients();
            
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
            LoadClients();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new AddClientPage(_mainFrame));
        }

        private void LoadClients()
        {
            try
            {
                var dataTable = new DataTable();
                dataTable.Columns.Add("ID", typeof(int));
                dataTable.Columns.Add("Название", typeof(string));
                dataTable.Columns.Add("Адрес", typeof(string));
                dataTable.Columns.Add("Телефон", typeof(string));

                foreach (var client in _clients)
                {
                    dataTable.Rows.Add(client.Id, client.Name, client.Address, client.Phone);
                }

                ClientsDataGrid.ItemsSource = dataTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem != null)
            {
                var row = ((DataRowView)ClientsDataGrid.SelectedItem).Row;
                var id = (int)row["ID"];
                _clients.RemoveAll(c => c.Id == id);
                LoadClients();
                MessageBox.Show("Клиент успешно удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите клиента для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem != null)
            {
                var row = ((DataRowView)ClientsDataGrid.SelectedItem).Row;
                var id = (int)row["ID"];
                var client = _clients.FirstOrDefault(c => c.Id == id);
                if (client != null)
                {
                    MessageBox.Show($"Редактирование клиента: {client.Name}", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция поиска будет реализована позже", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private List<Client> GetDemoClients()
        {
            return new List<Client>
            {
                new Client { Id = 1, Name = "ООО Компания 1", Address = "ул. Ленина, 1", Phone = "+7(999)111-22-33" },
                new Client { Id = 2, Name = "ИП Иванов", Address = "пр. Мира, 10", Phone = "+7(999)444-55-66" },
                new Client { Id = 3, Name = "АО Предприятие", Address = "ул. Гагарина, 5", Phone = "+7(999)777-88-99" }
            };
        }

        public class Client
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public string Phone { get; set; }
        }
    }
} 