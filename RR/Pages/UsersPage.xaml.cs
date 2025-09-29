using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Data;
using System.Linq;

namespace RR.Pages
{
    public partial class UsersPage : Page
    {
        private Frame _mainFrame;
        private bool _isAdmin;
        private List<User> _users;

        public UsersPage(Frame mainFrame, bool isAdmin)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            _isAdmin = isAdmin;
            _users = GetDemoUsers();
            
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
            LoadUsers();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            _mainFrame.Navigate(new AddUserPage(_mainFrame));
        }

        private void LoadUsers()
        {
            try
            {
                var dataTable = new DataTable();
                dataTable.Columns.Add("ID", typeof(int));
                dataTable.Columns.Add("Имя", typeof(string));
                dataTable.Columns.Add("Фамилия", typeof(string));
                dataTable.Columns.Add("Должность", typeof(string));

                foreach (var user in _users)
                {
                    dataTable.Rows.Add(user.Id, user.Name, user.Surname, user.Role);
                }

                UsersDataGrid.ItemsSource = dataTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDataGrid.SelectedItem != null)
            {
                var row = ((DataRowView)UsersDataGrid.SelectedItem).Row;
                var id = (int)row["ID"];
                _users.RemoveAll(u => u.Id == id);
                LoadUsers();
                MessageBox.Show("Пользователь успешно удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDataGrid.SelectedItem != null)
            {
                var row = ((DataRowView)UsersDataGrid.SelectedItem).Row;
                var id = (int)row["ID"];
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    MessageBox.Show($"Редактирование пользователя: {user.Name} {user.Surname}", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция поиска будет реализована позже", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private List<User> GetDemoUsers()
        {
            return new List<User>
            {
                new User { Id = 1, Name = "Иван", Surname = "Иванов", Role = "Администратор" },
                new User { Id = 2, Name = "Петр", Surname = "Петров", Role = "Оператор" },
                new User { Id = 3, Name = "Анна", Surname = "Сидорова", Role = "Менеджер" }
            };
        }

        public class User 
        { 
            public int Id { get; set; } 
            public string Name { get; set; } 
            public string Surname { get; set; }
            public string Role { get; set; } 
        }
    }
} 