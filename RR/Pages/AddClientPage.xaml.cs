using System;
using System.Windows;
using System.Windows.Controls;

namespace RR.Pages
{
    public partial class AddClientPage : Page
    {
        private Frame _mainFrame;

        public AddClientPage(Frame mainFrame)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            BackButton.Click += (s, e) => _mainFrame.GoBack();
            SaveButton.Click += SaveButton_Click;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || 
                string.IsNullOrWhiteSpace(AddressTextBox.Text) || 
                string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newClient = new ClientsPage.Client
            {
                Id = DateTime.Now.Millisecond, // Простой способ генерации уникального ID
                Name = NameTextBox.Text,
                Address = AddressTextBox.Text,
                Phone = PhoneTextBox.Text
            };

            // Получаем предыдущую страницу и добавляем нового клиента
            if (_mainFrame.NavigationService.CanGoBack)
            {
                var previousPage = _mainFrame.NavigationService.Content as ClientsPage;
                if (previousPage != null)
                {
                    // Используем рефлексию для доступа к приватному полю _clients
                    var clientsField = typeof(ClientsPage).GetField("_clients", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (clientsField != null)
                    {
                        var clients = clientsField.GetValue(previousPage) as System.Collections.Generic.List<ClientsPage.Client>;
                        if (clients != null)
                        {
                            clients.Add(newClient);
                            MessageBox.Show("Клиент успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            _mainFrame.GoBack();
                        }
                    }
                }
            }
        }
    }
} 