using System;
using System.Windows;
using System.Windows.Controls;

namespace RR.Pages
{
    public partial class AddUserPage : Page
    {
        private Frame _mainFrame;

        public AddUserPage(Frame mainFrame)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            BackButton.Click += (s, e) => _mainFrame.GoBack();
            SaveButton.Click += SaveButton_Click;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || 
                string.IsNullOrWhiteSpace(SurnameTextBox.Text) || 
                string.IsNullOrWhiteSpace(RoleTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newUser = new UsersPage.User
            {
                Id = DateTime.Now.Millisecond, // Простой способ генерации уникального ID
                Name = NameTextBox.Text,
                Surname = SurnameTextBox.Text,
                Role = RoleTextBox.Text
            };

            // Получаем предыдущую страницу и добавляем нового пользователя
            if (_mainFrame.NavigationService.CanGoBack)
            {
                var previousPage = _mainFrame.NavigationService.Content as UsersPage;
                if (previousPage != null)
                {
                    // Используем рефлексию для доступа к приватному полю _users
                    var usersField = typeof(UsersPage).GetField("_users", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (usersField != null)
                    {
                        var users = usersField.GetValue(previousPage) as System.Collections.Generic.List<UsersPage.User>;
                        if (users != null)
                        {
                            users.Add(newUser);
                            MessageBox.Show("Пользователь успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            _mainFrame.GoBack();
                        }
                    }
                }
            }
        }
    }
} 