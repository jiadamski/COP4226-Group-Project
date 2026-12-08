using System;
using System.Collections.Generic;

namespace BikeStore.Classes
{
    public class OrderReceipt
    {
        public string SalesOrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ShipDate { get; set; }
        public string Status { get; set; }
        public bool OnlineOrderFlag { get; set; }

        public string CustomerName { get; set; }
        public string BillingAddress { get; set; }
        public string ShippingAddress { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TaxAmt { get; set; }
        public decimal Freight { get; set; }
        public decimal TotalDue { get; set; }

        public string CreditCardApprovalCode { get; set; }

        public List<OrderReceiptItem> Items { get; set; }
            = new List<OrderReceiptItem>();
    }

    public class OrderReceiptItem
    {
        public string Product { get; set; }
        public short Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}