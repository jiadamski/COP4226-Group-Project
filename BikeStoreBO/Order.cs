using System;
using System.Collections.Generic;
using System.Linq;
using BikeStoreDO;

namespace BikeStore.Classes
{
    public class Order
    {
        public int SalesOrderID { get; set; }
        public string SalesOrderNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ShipDate { get; set; }
        public string Status { get; set; }
        public decimal TotalDue { get; set; }

        public Order()
        {
            OrderDate = DateTime.Now;
            DueDate = DateTime.Now.AddDays(7);
            Status = "In Process";
            TotalDue = 0;
        }

        public Order(int salesOrderId) : this()
        {
            LoadOrder(salesOrderId);
        }

        public void LoadOrder(int salesOrderId)
        {
            OrderData order =
                OrderDO.GetOrderByID(salesOrderId);

            if (order == null)
            {
                throw new Exception("Order not found.");
            }

            LoadOrderInfo(order);
        }

        private void LoadOrderInfo(OrderData order)
        {
            SalesOrderID = order.SalesOrderID;
            SalesOrderNumber = order.SalesOrderNumber;

            CustomerName = string.Join(" ", new[]
            {
                order.FirstName,
                order.MiddleName,
                order.LastName
            }.Where(n => !string.IsNullOrWhiteSpace(n)));

            OrderDate = order.OrderDate;
            DueDate = order.DueDate;
            ShipDate = order.ShipDate;
            Status = GetStatusDescription(order.Status);
            TotalDue = order.TotalDue;
        }

        public static List<Order> GetOrders()
        {
            return OrderDO.GetOrders()
                .Select(o =>
                {
                    Order order = new Order();

                    order.LoadOrderInfo(o);

                    return order;
                })
                .ToList();
        }

        public static List<Order> SearchOrders(
            string orderNumber,
            string customerName,
            byte? status,
            DateTime? dateFrom,
            DateTime? dateTo)
        {
            return OrderDO.SearchOrders(
                orderNumber,
                customerName,
                status,
                dateFrom,
                dateTo)
                .Select(o =>
                {
                    Order order = new Order();

                    order.LoadOrderInfo(o);

                    return order;
                })
                .ToList();
        }

        public static string GetStatusDescription(byte status)
        {
            switch (status)
            {
                case 1: return "In Process";
                case 2: return "Approved";
                case 3: return "Backordered";
                case 4: return "Rejected";
                case 5: return "Shipped";
                case 6: return "Cancelled";
                default: return "Unknown";
            }
        }

        public static void UpdateOrderStatus(
            int salesOrderId,
            byte newStatus)
        {
            if (newStatus < 1 || newStatus > 6)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(newStatus));
            }

            DateTime? shipDateIfMissing = null;

            if (newStatus == 5)
            {
                shipDateIfMissing = DateTime.Today;
            }

            OrderDO.UpdateOrderStatus(
                salesOrderId,
                newStatus,
                shipDateIfMissing);
        }

        public static void DeleteOrder(int salesOrderId)
        {
            OrderDO.DeleteOrder(salesOrderId);
        }

        public static OrderReceipt GetReceipt(int salesOrderId)
        {
            var receipt = OrderDO.GetReceipt(salesOrderId);

            if (receipt == null)
            {
                return null;
            }

            return new OrderReceipt
            {
                SalesOrderNumber = receipt.SalesOrderNumber,
                OrderDate = receipt.OrderDate,
                ShipDate = receipt.ShipDate,
                Status = GetStatusDescription(receipt.Status),
                OnlineOrderFlag = receipt.OnlineOrderFlag,

                CustomerName = string.Join(" ", new[]
                {
            receipt.FirstName,
            receipt.MiddleName,
            receipt.LastName
        }.Where(n => !string.IsNullOrWhiteSpace(n))),

                BillingAddress =
                    FormatReceiptAddress(receipt.BillingAddress),

                ShippingAddress =
                    FormatReceiptAddress(receipt.ShippingAddress),

                SubTotal = receipt.SubTotal,
                TaxAmt = receipt.TaxAmt,
                Freight = receipt.Freight,
                TotalDue = receipt.TotalDue,

                CreditCardApprovalCode =
                    receipt.CreditCardApprovalCode,

                Items = receipt.Items.Select(item =>
                    new OrderReceiptItem
                    {
                        Product = item.Product,
                        Qty = item.Qty,
                        UnitPrice = item.UnitPrice,
                        Amount = item.Amount
                    }).ToList()
            };
        }

        private static string FormatReceiptAddress(global::BikeStore.Address address)
        {
            if (address == null)
            {
                return "Address not available";
            }

            string street = address.AddressLine1 ?? "";

            if (!string.IsNullOrWhiteSpace(address.AddressLine2))
            {
                street += Environment.NewLine
                    + address.AddressLine2;
            }

            return street
                + Environment.NewLine
                + address.City + ", "
                + address.StateProvince + " "
                + address.PostalCode
                + Environment.NewLine
                + address.CountryRegion;
        }
        public const decimal SALES_TAX_RATE = 0.08m;
        public const decimal SHIPPING_RATE = 0.025m;
        public const int MAX_PRODUCT_QUANTITY = 1000;
        public static decimal CalculateLineTotal(decimal unitPrice, int quantity, decimal discount = 0m) => unitPrice * quantity * (1m - discount);
        public static bool ValidateQuantity(int quantity) => quantity >= 1 && quantity <= MAX_PRODUCT_QUANTITY;
        public static bool IsCreditCardPayment(string paymentMethod) => string.Equals(paymentMethod?.Trim(), "Credit Card", StringComparison.OrdinalIgnoreCase);
        public static OrderTotals CalculateTotals(IEnumerable<OrderDetailItem> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            decimal subtotal = items.Sum(i => i.LineTotal);
            return new OrderTotals { Subtotal = subtotal, Tax = Math.Round(subtotal * SALES_TAX_RATE, 2, MidpointRounding.AwayFromZero), Shipping = Math.Round(subtotal * SHIPPING_RATE, 2, MidpointRounding.AwayFromZero) };
        }
        public static OrderValidationError ValidateOrder(OrderValidation order, IEnumerable<OrderDetailItem> items)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (items == null) throw new ArgumentNullException(nameof(items));
            if (!order.CustomerID.HasValue || order.CustomerID.Value <= 0) return OrderValidationError.MissingCustomer;
            if (!order.BillToAddressID.HasValue || !order.ShipToAddressID.HasValue) return OrderValidationError.MissingAddress;
            if (!items.Any()) return OrderValidationError.EmptyOrder;
            if (!order.Status.HasValue || order.Status.Value < 1 || order.Status.Value > 6) return OrderValidationError.MissingStatus;
            if (order.DueDate.Date < order.OrderDate.Date) return OrderValidationError.InvalidDueDate;
            if (string.IsNullOrWhiteSpace(order.PaymentMethod)) return OrderValidationError.MissingPaymentMethod;
            if (IsCreditCardPayment(order.PaymentMethod) && string.IsNullOrWhiteSpace(order.CreditCardApprovalCode)) return OrderValidationError.MissingApprovalCode;
            if (string.IsNullOrWhiteSpace(order.ShippingMethod)) return OrderValidationError.MissingShippingMethod;
            if (order.ShipDate.HasValue && order.ShipDate.Value.Date < order.OrderDate.Date) return OrderValidationError.InvalidShippingDate;
            if (items.Any(i => i == null || !ValidateQuantity(i.Quantity))) return OrderValidationError.InvalidQuantity;
            return OrderValidationError.None;
        }
        public static OrderDetails GetOrderDetails(int salesOrderId)
        {
            var order = OrderDO.GetOrderDetails(salesOrderId);
            if (order == null) throw new InvalidOperationException("The selected order could not be found.");
            return new OrderDetails
            {
                SalesOrderID = order.SalesOrderID,
                SalesOrderNumber = order.SalesOrderNumber,
                OrderDate = order.OrderDate,
                DueDate = order.DueDate,
                ShipDate = order.ShipDate,
                Status = order.Status,
                OnlineOrderFlag = order.OnlineOrderFlag,
                CustomerID = order.CustomerID,
                BillToAddressID = order.BillToAddressID,
                ShipToAddressID = order.ShipToAddressID,
                HistoricalBillingAddress = order.HistoricalBillingAddress,
                HistoricalShippingAddress = order.HistoricalShippingAddress,
                ShipMethod = order.ShipMethod,
                Comment = order.Comment ?? "",
                CreditCardApprovalCode = order.CreditCardApprovalCode == "N/A" ? "" : order.CreditCardApprovalCode ?? "",
                Items = order.Items.Select(i => new OrderDetailItem { SalesOrderDetailID = i.SalesOrderDetailID, UnitPriceDiscount = i.UnitPriceDiscount, ProductID = i.ProductID, ProductName = i.ProductName, Quantity = i.Quantity, UnitPrice = i.UnitPrice }).ToList()
            };
        }
        public static int SaveOrder(int? orderId, OrderValidation input, bool onlineOrder, string comment, IEnumerable<OrderDetailItem> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            var list = items.ToList();
            var error = ValidateOrder(input, list);
            if (error != OrderValidationError.None) throw new InvalidOperationException("Invalid order: " + error);
            if (list.Any(i => i.ProductID <= 0 || i.UnitPrice < 0 || i.UnitPriceDiscount < 0 || i.UnitPriceDiscount > 1 || (!i.SalesOrderDetailID.HasValue && i.UnitPriceDiscount != 0m))) throw new InvalidOperationException("Invalid product or price.");
            if (list.GroupBy(i => i.ProductID).Any(g => g.Sum(i => i.Quantity) > MAX_PRODUCT_QUANTITY)) throw new InvalidOperationException("Maximum quantity per product exceeded.");
            var totals = CalculateTotals(list);
            var data = new OrderDetailsData
            {
                CustomerID = input.CustomerID.Value,
                BillToAddressID = input.BillToAddressID,
                ShipToAddressID = input.ShipToAddressID,
                OrderDate = input.OrderDate,
                DueDate = input.DueDate,
                ShipDate = input.ShipDate,
                Status = input.Status.Value,
                OnlineOrderFlag = onlineOrder,
                ShipMethod = input.ShippingMethod.Trim(),
                Comment = (comment ?? "").Trim(),
                CreditCardApprovalCode = IsCreditCardPayment(input.PaymentMethod) ? input.CreditCardApprovalCode.Trim() : "N/A",
                Items = list.Select(i => new OrderItemData { SalesOrderDetailID = i.SalesOrderDetailID, UnitPriceDiscount = i.UnitPriceDiscount, ProductID = i.ProductID, ProductName = i.ProductName, Quantity = i.Quantity, UnitPrice = i.UnitPrice }).ToList()
            };
            return OrderDO.SaveOrder(orderId, data, totals.Subtotal, totals.Tax, totals.Shipping);
        }

    }
}