using System;
using System.Collections.Generic;
namespace BikeStoreDO
{
    public class OrderDetailsData
    {
        public int SalesOrderID { get; set; }
        public string SalesOrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ShipDate { get; set; }
        public byte Status { get; set; }
        public bool OnlineOrderFlag { get; set; }
        public int CustomerID { get; set; }
        public int? BillToAddressID { get; set; }
        public int? ShipToAddressID { get; set; }
        public string HistoricalBillingAddress { get; set; }
        public string HistoricalShippingAddress { get; set; }
        public string ShipMethod { get; set; }
        public string Comment { get; set; }
        public string CreditCardApprovalCode { get; set; }
        public List<OrderItemData> Items { get; set; } = new List<OrderItemData>();
    }

    public class OrderItemData
    {
        public int? SalesOrderDetailID { get; set; }
        public decimal UnitPriceDiscount { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
