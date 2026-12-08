using System;
using System.Collections.Generic;
using BikeStore;

namespace BikeStoreDO
{
    public class ReceiptData
    {
        public string SalesOrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ShipDate { get; set; }
        public byte Status { get; set; }
        public bool OnlineOrderFlag { get; set; }

        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public Address BillingAddress { get; set; }
        public Address ShippingAddress { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TaxAmt { get; set; }
        public decimal Freight { get; set; }
        public decimal TotalDue { get; set; }

        public string CreditCardApprovalCode { get; set; }

        public List<ReceiptItemData> Items { get; set; }
            = new List<ReceiptItemData>();
    }

    public class ReceiptItemData
    {
        public string Product { get; set; }
        public short Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}