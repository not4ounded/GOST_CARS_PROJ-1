using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TestDealershipApi.Api;
using TestDealershipApi.Models;

namespace GOST_CARS_PROJ
{
    /// <summary>
    /// Логика взаимодействия для AddCarWindow.xaml
    /// </summary>
    public partial class AddCarWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        public AddCarWindow()
        {
            InitializeComponent();
        }

        private async void CreateBtn_Click(object sender, RoutedEventArgs e)
        {

            bool hasError = false;

            int parsedYear = 0;
            decimal parsedPrice = 0;

            string yearInput = YearTB.Text.Trim();
            string yearPattern = @"^\d{4}$";

            string priceInput = PriceTB.Text.Trim().Replace(',', '.');
            string pricePattern = @"^\d+(\.\d{1,2})?$";

            if (string.IsNullOrEmpty(yearInput))
            {
                YearTB.BorderBrush = Brushes.Red;
                hasError = true;
            }
            else if (!Regex.IsMatch(yearInput, yearPattern) ||
                     !int.TryParse(yearInput, out parsedYear) ||
                     parsedYear < 1900 || parsedYear > 2026)
            {
                YearTB.BorderBrush = Brushes.Red;
                MessageBox.Show("Пожалуйста, введите корректный год выпуска (4 цифры от 1900 до 2026).", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(priceInput))
            {
                PriceTB.BorderBrush = Brushes.Red;
                hasError = true;
            }
            else if (!Regex.IsMatch(priceInput, pricePattern) ||
                     !decimal.TryParse(priceInput, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedPrice) ||
                     parsedPrice <= 0)
            {
                PriceTB.BorderBrush = Brushes.Red;
                MessageBox.Show("Пожалуйста, введите корректную цену (положительное число, допускается до 2 знаков после запятой).", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var addResponse = await _apiService.AddCarAsync(
                BrandTB.Text.Trim(),
                ModelTB.Text.Trim(),
                parsedYear,
                ColorTb.Text.Trim(),
                parsedPrice,
                ConditionTB.Text.Trim()
                );

            if (addResponse.IsSuccess)
            {
                MessageBox.Show($"Авто успешно добавленио", "Успех!", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show($"Ошибка созранения: {addResponse.ErrorMessage}", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.ClearValue(TextBox.BorderBrushProperty);
            }
        }
    }
}
