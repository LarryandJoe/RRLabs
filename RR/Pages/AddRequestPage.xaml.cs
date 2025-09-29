using System;
using System.Windows;
using System.Windows.Controls;

namespace RR.Pages
{
    public partial class AddRequestPage : Page
    {
        private Frame _mainFrame;

        public AddRequestPage(Frame mainFrame)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            BackButton.Click += (s, e) => _mainFrame.GoBack();
            SaveButton.Click += SaveButton_Click;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ClientTextBox.Text) || 
                string.IsNullOrWhiteSpace(TypeTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newRequest = new RequestsPage.Request
            {
                Id = DateTime.Now.Millisecond, // Простой способ генерации уникального ID
                Client = ClientTextBox.Text,
                Type = TypeTextBox.Text,
                Status = "Новая",
                Date = DateTime.Now
            };

            // Получаем предыдущую страницу и добавляем новую заявку
            if (_mainFrame.NavigationService.CanGoBack)
            {
                var previousPage = _mainFrame.NavigationService.Content as RequestsPage;
                if (previousPage != null)
                {
                    // Используем рефлексию для доступа к приватному полю _requests
                    var requestsField = typeof(RequestsPage).GetField("_requests", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (requestsField != null)
                    {
                        var requests = requestsField.GetValue(previousPage) as System.Collections.Generic.List<RequestsPage.Request>;
                        if (requests != null)
                        {
                            requests.Add(newRequest);
                            MessageBox.Show("Заявка успешно добавлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            _mainFrame.GoBack();
                        }
                    }
                }
            }
        }
    }
} 