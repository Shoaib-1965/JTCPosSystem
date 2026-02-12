using System;
using System.Collections.Generic;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using JTC.POS.Models.DTOs;

namespace JTC.POS.UI.Views.Receipt;

/// <summary>
/// Receipt window - Shows a printable thermal-style receipt after sale completion
/// </summary>
public partial class ReceiptWindow : Window
{
    public ReceiptWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Load receipt data from a completed sale
    /// </summary>
    public void LoadReceipt(SaleSessionDto session, SaleResultDto result,
        string paymentMethod, decimal tenderedAmount, string cashierName)
    {
        // Bill info
        txtBillCode.Text = result.SaleCode ?? "N/A";
        txtDate.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
        txtCashier.Text = cashierName;
        txtCustomer.Text = session.CustomerName ?? "Walking Customer";

        // Items
        itemsList.ItemsSource = session.CartItems;

        // Totals
        txtSubTotal.Text = $"Rs. {session.SubTotal:N0}";

        // Discount
        var totalDiscount = session.DiscountAmount + session.TotalDiscount;
        if (totalDiscount > 0)
        {
            rowDiscount.Visibility = Visibility.Visible;
            txtDiscount.Text = $"-Rs. {totalDiscount:N0}";
        }

        // Tax
        if (session.TaxAmount > 0)
        {
            rowTax.Visibility = Visibility.Visible;
            txtTax.Text = $"Rs. {session.TaxAmount:N0}";
        }

        // Net total
        txtTotal.Text = $"Rs. {session.NetAmount:N0}";

        // Payment info
        txtPaymentMethod.Text = paymentMethod;
        txtPaid.Text = $"Rs. {tenderedAmount:N0}";

        // Change
        if (result.ChangeAmount > 0)
        {
            rowChange.Visibility = Visibility.Visible;
            txtChange.Text = $"Rs. {result.ChangeAmount:N0}";
        }
    }

    private void PrintReceipt_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var printDialog = new PrintDialog();

            if (printDialog.ShowDialog() == true)
            {
                // Scale the receipt content to fit the page
                var receipt = ReceiptContent;

                // Measure and arrange the visual
                receipt.Measure(new Size(printDialog.PrintableAreaWidth, double.PositiveInfinity));
                receipt.Arrange(new Rect(new Size(printDialog.PrintableAreaWidth, receipt.DesiredSize.Height)));

                printDialog.PrintVisual(receipt, "JTC POS Receipt");

                MessageBox.Show("Receipt sent to printer!", "Print", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Print failed: {ex.Message}", "Print Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
