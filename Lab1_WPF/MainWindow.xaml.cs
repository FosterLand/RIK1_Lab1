using Microsoft.Win32;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab1_WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // ===== ДЕПОЗИТ =====
    private void CalculateDeposit_Click(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(DepositAmount.Text, out double amount) ||
            !double.TryParse(DepositRate.Text, out double percent) ||
            !int.TryParse(DepositMonths.Text, out int term))
        {
            MessageBox.Show("Некоректні дані");
            return;
        }

        if (amount <= 0 || percent <= 0 || term <= 0)
        {
            MessageBox.Show("Значення повинні бути більше 0");
            return;
        }

        double rate = percent / 100;
        double totalAmount = amount * Math.Pow(1 + rate / 12, term);
        double interest = totalAmount - amount;

        string result =
            $"Дата розрахунку: {DateTime.Now}\n\n" +
            $"Початкова сума: {amount.ToString("C", new CultureInfo("uk-UA"))}\n" +
            $"Ставка: {percent}%\n" +
            $"Термін: {term} місяців\n\n" +
            $"Загальна сума надходжень: {totalAmount.ToString("C", new CultureInfo("uk-UA"))}\n" +
            $"Отримані відсотки: {interest.ToString("C", new CultureInfo("uk-UA"))}";

        ResultBox.Text = result;
    }

    // ===== КРЕДИТ =====
    private void CalculateLoan_Click(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(LoanAmount.Text, out double amount) ||
            !double.TryParse(LoanRate.Text, out double percent) ||
            !int.TryParse(LoanMonths.Text, out int term))
        {
            MessageBox.Show("Некоректні дані");
            return;
        }

        if (amount <= 0 || percent <= 0 || term <= 0)
        {
            MessageBox.Show("Значення повинні бути більше 0");
            return;
        }

        double rate = percent / 100;
        double monthly = (amount * (rate / 12)) /
            (1 - Math.Pow(1 + (rate / 12), -term));

        double totalPayment = monthly * term;
        double interest = totalPayment - amount;

        string result =
            $"Дата розрахунку: {DateTime.Now}\n\n" +
            $"Сума кредиту: {amount.ToString("C", new CultureInfo("uk-UA"))}\n" +
            $"Ставка: {percent}%\n" +
            $"Термін: {term} місяців\n\n" +
            $"Щомісячний платіж: {monthly.ToString("C", new CultureInfo("uk-UA"))}\n" +
            $"Загальна сума виплат: {totalPayment.ToString("C", new CultureInfo("uk-UA"))}\n" +
            $"Загальна сума відсотків: {interest.ToString("C", new CultureInfo("uk-UA"))}";

        ResultBox.Text = result;
    }

    // ===== ЗБЕРЕЖЕННЯ =====
    private void SaveToFileButton_Click(object sender, RoutedEventArgs e)
    {
        SaveToFile(ResultBox.Text);
    }

    private void SaveToFile(string text)
    {
        SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "Text files (*.txt)|*.txt";

        if (dialog.ShowDialog() == true)
        {
            File.WriteAllText(dialog.FileName, text);
        }
    }
}