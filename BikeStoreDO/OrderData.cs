
using System;

namespace BikeStoreDO
{
    public class OrderData
    {
        public int SalesOrderID { get; set; }
        public string SalesOrderNumber { get; set; }

        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public DateTime OrderDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ShipDate { get; set; }

        public byte Status { get; set; }
        public decimal TotalDue { get; set; }
    }
}