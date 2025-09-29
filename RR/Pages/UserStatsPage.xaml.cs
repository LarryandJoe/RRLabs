using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using ClosedXML.Excel;
using System.Data;

namespace RR.Pages
{
    public partial class UserStatsPage : Page
    {
        private class UserStats
        {
            public string UserName { get; set; }
            public string Role { get; set; }
            public int RequestCount { get; set; }
            public int CompletedRequests { get; set; }
            public int InProgressRequests { get; set; }
            public double Efficiency { get; set; }
        }

        private List<UserStats> _allStats;
        private UserStats _selectedStats;

        public UserStatsPage()
        {
            InitializeComponent();
            _allStats = new List<UserStats>();
            
            BackButton.Click += BackButton_Click;
            AddButton.Click += AddButton_Click;
            EditButton.Click += EditButton_Click;
            DeleteButton.Click += DeleteButton_Click;
            ExportButton.Click += ExportButton_Click;

            LoadData();
        }

        private void LoadData()
        {
            // Создаем демо-данные для статистики
            _allStats = new List<UserStats>
            {
                new UserStats 
                { 
                    UserName = "Иван Иванов",
                    Role = "Администратор",
                    RequestCount = 45,
                    CompletedRequests = 38,
                    InProgressRequests = 7,
                    Efficiency = 0.84
                },
                new UserStats 
                { 
                    UserName = "Петр Петров",
                    Role = "Оператор",
                    RequestCount = 32,
                    CompletedRequests = 25,
                    InProgressRequests = 7,
                    Efficiency = 0.78
                },
                new UserStats 
                { 
                    UserName = "Анна Сидорова",
                    Role = "Менеджер",
                    RequestCount = 28,
                    CompletedRequests = 22,
                    InProgressRequests = 6,
                    Efficiency = 0.79
                },
                new UserStats 
                { 
                    UserName = "Сергей Смирнов",
                    Role = "Оператор",
                    RequestCount = 35,
                    CompletedRequests = 30,
                    InProgressRequests = 5,
                    Efficiency = 0.86
                },
                new UserStats 
                { 
                    UserName = "Мария Кузнецова",
                    Role = "Менеджер",
                    RequestCount = 30,
                    CompletedRequests = 24,
                    InProgressRequests = 6,
                    Efficiency = 0.80
                }
            };

            StatsGrid.ItemsSource = _allStats;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления будет реализована позже", 
                          "Информация", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStats == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для редактирования", 
                              "Предупреждение", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show("Функция редактирования будет реализована позже", 
                          "Информация", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStats == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления", 
                              "Предупреждение", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?", 
                                       "Подтверждение", 
                                       MessageBoxButton.YesNo, 
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _allStats.Remove(_selectedStats);
                StatsGrid.ItemsSource = null;
                StatsGrid.ItemsSource = _allStats;
                _selectedStats = null;
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    FileName = $"UserStats_Report_{DateTime.Now:yyyy-MM-dd}"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Статистика пользователей");

                        // Добавляем заголовки
                        worksheet.Cell(1, 1).Value = "Пользователь";
                        worksheet.Cell(1, 2).Value = "Должность";
                        worksheet.Cell(1, 3).Value = "Количество заявок";
                        worksheet.Cell(1, 4).Value = "Выполнено заявок";
                        worksheet.Cell(1, 5).Value = "В работе";
                        worksheet.Cell(1, 6).Value = "Эффективность";

                        // Получаем данные из DataGrid
                        var stats = StatsGrid.ItemsSource as List<UserStats>;
                        if (stats != null)
                        {
                            for (int i = 0; i < stats.Count; i++)
                            {
                                worksheet.Cell(i + 2, 1).Value = stats[i].UserName;
                                worksheet.Cell(i + 2, 2).Value = stats[i].Role;
                                worksheet.Cell(i + 2, 3).Value = stats[i].RequestCount;
                                worksheet.Cell(i + 2, 4).Value = stats[i].CompletedRequests;
                                worksheet.Cell(i + 2, 5).Value = stats[i].InProgressRequests;
                                worksheet.Cell(i + 2, 6).Value = stats[i].Efficiency;
                                worksheet.Cell(i + 2, 6).Style.NumberFormat.Format = "0%";
                            }
                        }

                        // Форматируем таблицу
                        var range = worksheet.Range(1, 1, stats.Count + 1, 6);
                        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Columns().AdjustToContents();

                        // Сохраняем файл
                        workbook.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show($"Отчет успешно сохранен в файл: {saveFileDialog.FileName}", 
                                  "Успех", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте данных: {ex.Message}", 
                              "Ошибка", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        private void StatsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedStats = StatsGrid.SelectedItem as UserStats;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                StatsGrid.ItemsSource = _allStats;
                return;
            }

            var filteredStats = _allStats.Where(s =>
                s.UserName.ToLower().Contains(searchText) ||
                s.Role.ToLower().Contains(searchText)).ToList();

            StatsGrid.ItemsSource = filteredStats;
        }
    }
} 