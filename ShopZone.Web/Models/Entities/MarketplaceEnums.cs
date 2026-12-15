namespace ShopZone.Web.Models.Entities
{
    public enum SellerApprovalStatus
    {
        Pending = 1,
        UnderReview = 2,
        Approved = 3,
        Rejected = 4,
        Suspended = 5
    }

    public enum ProductStatus
    {
        Draft = 1,
        PendingApproval = 2,
        Active = 3,
        Inactive = 4,
        Archived = 5
    }

    public enum OfferCondition
    {
        New = 1,
        Refurbished = 2,
        OpenBox = 3
    }

    public enum StockMovementType
    {
        InitialStock = 1,
        PurchaseOrder = 2,
        CustomerSale = 3,
        StockReservation = 4,
        ReservationRelease = 5,
        CustomerReturn = 6,
        ManualAdjustment = 7,
        WarehouseTransferOut = 8,
        WarehouseTransferIn = 9
    }

    public enum OrderStatus
    {
        Pending = 1,
        Confirmed = 2,
        Processing = 3,
        Packed = 4,
        Shipped = 5,
        OutForDelivery = 6,
        Delivered = 7,
        Cancelled = 8,
        Returned = 9,
        Refunded = 10
    }

    public enum PaymentMethodType
    {
        CashOnDelivery = 1,
        CreditDebitCard = 2,
        JazzCash = 3,
        EasyPaisa = 4,
        BankTransfer = 5,
        WalletOrGiftCard = 6
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Authorized = 2,
        Paid = 3,
        Failed = 4,
        PartiallyRefunded = 5,
        Refunded = 6
    }

    public enum DiscountType
    {
        Percentage = 1,
        FixedAmount = 2,
        BuyOneGetOne = 3
    }

    public enum PayoutStatus
    {
        Pending = 1,
        Approved = 2,
        Processing = 3,
        Paid = 4,
        Rejected = 5
    }

    public enum TicketPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Urgent = 4
    }

    public enum TicketStatus
    {
        Open = 1,
        InProgress = 2,
        WaitingForCustomer = 3,
        Resolved = 4,
        Closed = 5
    }
}