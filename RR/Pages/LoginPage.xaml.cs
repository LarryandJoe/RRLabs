using System.Windows;
using System.Windows.Controls;

namespace RR.Pages
{
    public partial class LoginPage : Page
    {
        private Frame _mainFrame;
        public LoginPage(Frame mainFrame)
        {
            InitializeComponent();
            _mainFrame = mainFrame;
            AdminButton.Click += (s, e) => _mainFrame.Navigate(new MenuPage(_mainFrame, true));
            UserButton.Click += (s, e) => _mainFrame.Navigate(new MenuPage(_mainFrame, false));
        }
    }
} 