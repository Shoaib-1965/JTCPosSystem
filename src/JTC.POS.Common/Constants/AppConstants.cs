namespace JTC.POS.Common.Constants;

/// <summary>
/// Application-wide constants
/// </summary>
public static class AppConstants
{
    // Application Info
    public const string AppName = "JTC POS System";
    public const string CompanyName = "JTC Solutions";
    public const string ShopName = "JUNAID TELECOM";
    public const string ShopNameUrdu = "جوناید ٹیلی کام";
    public const string Phone1 = "03457701965";
    public const string Phone2 = "03488651965";
    public const string ContactName1 = "Altaf Hussain";
    public const string ContactName2 = "Mansoor Ul Haq";

    // Customer Types
    public static class CustomerTypes
    {
        public const string WalkingCustomer = "WalkingCustomer";
        public const string Shopkeeper = "Shopkeeper";
        public const string Salesman = "Salesman";
    }

    // Payment Methods
    public static class PaymentMethods
    {
        public const string Cash = "Cash";
        public const string Card = "Card";
        public const string Online = "Online";
        public const string Credit = "Credit";
        public const string Mixed = "Mixed";
    }

    // Sale Status
    public static class SaleStatus
    {
        public const string Completed = "Completed";
        public const string OnHold = "OnHold";
        public const string Voided = "Voided";
        public const string Cancelled = "Cancelled";
    }

    // Repair Status
    public static class RepairStatus
    {
        public const string Received = "Received";
        public const string Diagnosed = "Diagnosed";
        public const string WaitingParts = "WaitingParts";
        public const string InProgress = "InProgress";
        public const string Completed = "Completed";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";
    }

    // Stock Movement Types
    public static class MovementTypes
    {
        public const string Purchase = "Purchase";
        public const string Sale = "Sale";
        public const string Return = "Return";
        public const string Adjustment = "Adjustment";
        public const string Transfer = "Transfer";
        public const string VoidReversal = "VoidReversal";
    }

    // Roles
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string Cashier = "Cashier";
    }

    // Bill Code Format
    public const string BillCodePrefix = "JTC#";
    public const string BillCodeFormat = "JTC#{0:yyyyMMdd}-{1:D4}";

    // Keyboard Shortcuts
    public static class Shortcuts
    {
        public const string NewSale = "Ctrl+N";
        public const string SaveSale = "F9";
        public const string HoldSale = "F8";
        public const string PrintReceipt = "F10";
        public const string SearchProduct = "F3";
        public const string NewCustomer = "F4";
        public const string ApplyDiscount = "F5";
        public const string Payment = "F9";
        public const string Void = "F12";
    }
}
