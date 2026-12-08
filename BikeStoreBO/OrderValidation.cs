using System;

namespace BikeStore.Classes
{
    public enum OrderValidationError
    {
        None,
        MissingCustomer,
        MissingAddress,
        EmptyOrder,
        MissingStatus,
        InvalidDueDate,
        MissingPaymentMethod,
        MissingApprovalCode,
        MissingShippingMethod,
        InvalidShippingDate,
        InvalidQuantity
    }

    public class OrderValidation
    {
        public bool IsEditing { get; set; }

        public int? CustomerID { get; set; }
        public int? BillToAddressID { get; set; }
        public int? ShipToAddressID { get; set; }

        public int ItemCount { get; set; }
        public byte? Status { get; set; }

        public DateTime OrderDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ShipDate { get; set; }

        public string PaymentMethod { get; set; }
        public string CreditCardApprovalCode { get; set; }
        public string ShippingMethod { get; set; }
    }
}