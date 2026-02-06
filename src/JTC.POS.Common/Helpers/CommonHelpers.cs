using System.Media;

namespace JTC.POS.Common.Helpers;

/// <summary>
/// Sound helper for audio feedback
/// </summary>
public static class SoundHelper
{
    /// <summary>
    /// Play beep sound when item is added
    /// </summary>
    public static void PlayItemAddedSound()
    {
        try
        {
            SystemSounds.Asterisk.Play();
        }
        catch
        {
            // Ignore sound errors
        }
    }

    /// <summary>
    /// Play error sound
    /// </summary>
    public static void PlayErrorSound()
    {
        try
        {
            SystemSounds.Hand.Play();
        }
        catch
        {
            // Ignore sound errors
        }
    }

    /// <summary>
    /// Play success sound
    /// </summary>
    public static void PlaySuccessSound()
    {
        try
        {
            SystemSounds.Exclamation.Play();
        }
        catch
        {
            // Ignore sound errors
        }
    }
}

/// <summary>
/// Number formatting helper
/// </summary>
public static class FormatHelper
{
    /// <summary>
    /// Format as currency (PKR)
    /// </summary>
    public static string ToCurrency(this decimal amount)
    {
        return amount.ToString("N0");
    }

    /// <summary>
    /// Format as currency with symbol
    /// </summary>
    public static string ToPKR(this decimal amount)
    {
        return $"Rs. {amount:N0}";
    }

    /// <summary>
    /// Format as short date
    /// </summary>
    public static string ToShortDate(this DateTime date)
    {
        return date.ToString("dd/MM/yyyy");
    }

    /// <summary>
    /// Format as date time
    /// </summary>
    public static string ToDateTime(this DateTime date)
    {
        return date.ToString("dd/MM/yyyy HH:mm:ss");
    }

    /// <summary>
    /// Format as time only
    /// </summary>
    public static string ToTimeOnly(this DateTime date)
    {
        return date.ToString("HH:mm:ss");
    }
}

/// <summary>
/// Calculation helper for POS operations
/// </summary>
public static class CalculationHelper
{
    /// <summary>
    /// Calculate line total
    /// </summary>
    public static decimal CalculateLineTotal(decimal unitPrice, int quantity, decimal discountPercent = 0, decimal discountAmount = 0)
    {
        var gross = unitPrice * quantity;
        var percentDiscount = gross * (discountPercent / 100);
        return gross - percentDiscount - discountAmount;
    }

    /// <summary>
    /// Calculate tax amount
    /// </summary>
    public static decimal CalculateTax(decimal amount, decimal taxPercent)
    {
        return amount * (taxPercent / 100);
    }

    /// <summary>
    /// Calculate change amount
    /// </summary>
    public static decimal CalculateChange(decimal totalAmount, decimal tenderedAmount)
    {
        var change = tenderedAmount - totalAmount;
        return change > 0 ? change : 0;
    }

    /// <summary>
    /// Round to nearest 5 (for cash handling)
    /// </summary>
    public static decimal RoundToNearest5(decimal amount)
    {
        return Math.Round(amount / 5) * 5;
    }
}
