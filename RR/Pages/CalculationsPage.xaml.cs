using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RR.Pages
{
    public partial class CalculationsPage : Page
    {
        private class CalculationResult
        {
            public string Client { get; set; }
            public int RequestCount { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal AverageAmount { get; set; }
        }

        public CalculationsPage()
        {
            InitializeComponent();
            BackButton.Click += BackButton_Click;
            CalculateButton.Click += CalculateButton_Click;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            // Создаем демо-данные для расчетов
            var results = new List<CalculationResult>
            {
                new CalculationResult 
                { 
                    Client = "ООО 'ТехноПром'", 
                    RequestCount = 5, 
                    TotalAmount = 150000, 
                    AverageAmount = 30000 
                },
                new CalculationResult 
                { 
                    Client = "ИП Иванов", 
                    RequestCount = 3, 
                    TotalAmount = 75000, 
                    AverageAmount = 25000 
                },
                new CalculationResult 
                { 
                    Client = "АО 'СтройМонтаж'", 
                    RequestCount = 8, 
                    TotalAmount = 320000, 
                    AverageAmount = 40000 
                },
                new CalculationResult 
                { 
                    Client = "ООО 'Электро'", 
                    RequestCount = 4, 
                    TotalAmount = 120000, 
                    AverageAmount = 30000 
                },
                new CalculationResult 
                { 
                    Client = "ИП Петров", 
                    RequestCount = 2, 
                    TotalAmount = 45000, 
                    AverageAmount = 22500 
                }
            };

            CalculationsGrid.ItemsSource = results;
        }
    }
} 