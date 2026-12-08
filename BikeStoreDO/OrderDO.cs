using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using BikeStore;

namespace BikeStoreDO
{
    public static class OrderDO
    {
        private static IQueryable<OrderData> GetOrderQuery(
            BikeStoreEntities db)
        {
            return
                from order in db.SalesOrderHeaders.AsNoTracking()
                join customer in db.Customers.AsNoTracking()
                    on order.CustomerID equals customer.CustomerID
                select new OrderData
                {
                    SalesOrderID = order.SalesOrderID,
                    SalesOrderNumber = order.SalesOrderNumber,

                    FirstName = customer.FirstName,
                    MiddleName = customer.MiddleName,
                    LastName = customer.LastName,

                    OrderDate = order.OrderDate,
                    DueDate = order.DueDate,
                    ShipDate = order.ShipDate,
                    Status = order.Status,
                    TotalDue = order.TotalDue
                };
        }

        public static OrderData GetOrderByID(int salesOrderId)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return GetOrderQuery(db)
                    .FirstOrDefault(o =>
                        o.SalesOrderID == salesOrderId);
            }
        }

        public static List<OrderData> GetOrders()
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return GetOrderQuery(db)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();
            }
        }

        public static List<OrderData> SearchOrders(
            string orderNumber,
            string customerName,
            byte? status,
            DateTime? dateFrom,
            DateTime? dateTo)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                var query = GetOrderQuery(db);

                if (!string.IsNullOrWhiteSpace(orderNumber))
                {
                    string value = orderNumber.Trim();

                    query = query.Where(o =>
                        o.SalesOrderNumber.Contains(value));
                }

                if (!string.IsNullOrWhiteSpace(customerName))
                {
                    string value = customerName.Trim();

                    query = query.Where(o =>
                        (o.FirstName + " " +
                         o.LastName).Contains(value) ||
                        o.FirstName.Contains(value) ||
                        o.LastName.Contains(value));
                }

                if (status.HasValue)
                {
                    query = query.Where(o =>
                        o.Status == status.Value);
                }

                if (dateFrom.HasValue)
                {
                    DateTime start = dateFrom.Value.Date;

                    query = query.Where(o =>
                        o.OrderDate >= start);
                }

                if (dateTo.HasValue)
                {
                    DateTime endExclusive =
                        dateTo.Value.Date.AddDays(1);

                    query = query.Where(o =>
                        o.OrderDate < endExclusive);
                }

                return query
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();
            }
        }

        public static void UpdateOrderStatus(
            int salesOrderId,
            byte newStatus,
            DateTime? shipDateIfMissing)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                var order = db.SalesOrderHeaders
                    .FirstOrDefault(o =>
                        o.SalesOrderID == salesOrderId);

                if (order == null)
                {
                    throw new InvalidOperationException(
                        "Order not found.");
                }

                order.Status = newStatus;

                if (shipDateIfMissing.HasValue &&
                    !order.ShipDate.HasValue)
                {
                    order.ShipDate = shipDateIfMissing.Value;
                }

                order.ModifiedDate = DateTime.Now;

                db.SaveChanges();
            }
        }

        public static void DeleteOrder(int salesOrderId)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var order = db.SalesOrderHeaders
                        .FirstOrDefault(o =>
                            o.SalesOrderID == salesOrderId);

                    if (order == null)
                    {
                        throw new InvalidOperationException(
                            "Order not found.");
                    }

                    var details = db.SalesOrderDetails
                        .Where(d =>
                            d.SalesOrderID == salesOrderId)
                        .ToList();

                    db.SalesOrderDetails.RemoveRange(details);
                    db.SalesOrderHeaders.Remove(order);

                    db.SaveChanges();

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public static ReceiptData GetReceipt(int salesOrderId)
        {
            using (var db = new BikeStoreEntities())
            {
                var order = db.SalesOrderHeaders.AsNoTracking()
                    .FirstOrDefault(o =>
                        o.SalesOrderID == salesOrderId);

                if (order == null)
                {
                    return null;
                }

                var customer = db.Customers.AsNoTracking()
                    .FirstOrDefault(c =>
                        c.CustomerID == order.CustomerID);

                var billing = db.Addresses.AsNoTracking()
                    .FirstOrDefault(a =>
                        a.AddressID == order.BillToAddressID);

                var shipping = db.Addresses.AsNoTracking()
                    .FirstOrDefault(a =>
                        a.AddressID == order.ShipToAddressID);

                var items = (
                    from detail in db.SalesOrderDetails.AsNoTracking()
                    join product in db.Products.AsNoTracking()
                        on detail.ProductID equals product.ProductID
                    where detail.SalesOrderID == salesOrderId
                    orderby detail.SalesOrderDetailID
                    select new ReceiptItemData
                    {
                        Product = product.Name,
                        Qty = detail.OrderQty,
                        UnitPrice = detail.UnitPrice,
                        Amount = detail.LineTotal
                    }).ToList();

                return new ReceiptData
                {
                    SalesOrderNumber = order.SalesOrderNumber,
                    OrderDate = order.OrderDate,
                    ShipDate = order.ShipDate,
                    Status = order.Status,
                    OnlineOrderFlag = order.OnlineOrderFlag,

                    FirstName = customer?.FirstName,
                    MiddleName = customer?.MiddleName,
                    LastName = customer?.LastName,

                    BillingAddress = billing,
                    ShippingAddress = shipping,

                    SubTotal = order.SubTotal,
                    TaxAmt = order.TaxAmt,
                    Freight = order.Freight,
                    TotalDue = order.TotalDue,

                    CreditCardApprovalCode =
                        order.CreditCardApprovalCode,

                    Items = items
                };
            }
        }
        public static OrderDetailsData GetOrderDetails(int salesOrderId)
        {
            using (var db = new BikeStoreEntities())
            {
                var order = db.SalesOrderHeaders.AsNoTracking().FirstOrDefault(o => o.SalesOrderID == salesOrderId);
                if (order == null) return null;
                var items = db.SalesOrderDetails.AsNoTracking().Where(d => d.SalesOrderID == salesOrderId)
                    .Select(d => new OrderItemData { SalesOrderDetailID = d.SalesOrderDetailID, UnitPriceDiscount = d.UnitPriceDiscount, ProductID = d.ProductID, ProductName = d.Product.Name, Quantity = d.OrderQty, UnitPrice = d.UnitPrice }).ToList();
                return new OrderDetailsData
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
                    HistoricalBillingAddress = FormatHistoricalAddress(db.Addresses.Find(order.BillToAddressID.GetValueOrDefault())),
                    HistoricalShippingAddress = FormatHistoricalAddress(db.Addresses.Find(order.ShipToAddressID.GetValueOrDefault())),
                    ShipMethod = order.ShipMethod,
                    Comment = order.Comment,
                    CreditCardApprovalCode = order.CreditCardApprovalCode,
                    Items = items
                };
            }
        }

        private static string FormatHistoricalAddress(Address address)
        {
            return address == null ? null : string.Join(", ", new[] { address.AddressLine1, address.AddressLine2, address.City, address.StateProvince, address.PostalCode }.Where(x => !string.IsNullOrWhiteSpace(x)));
        }

        public static int SaveOrder(int? orderId, OrderDetailsData data, decimal subtotal, decimal tax, decimal freight)
        {
            using (var db = new BikeStoreEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                var order = orderId.HasValue
                    ? db.SalesOrderHeaders.FirstOrDefault(o => o.SalesOrderID == orderId.Value)
                    : new SalesOrderHeader();
                if (order == null) throw new InvalidOperationException("The selected order no longer exists.");
                bool sameCustomer = orderId.HasValue && order.CustomerID == data.CustomerID;
                bool validBill = data.BillToAddressID.HasValue && ((sameCustomer && order.BillToAddressID == data.BillToAddressID) || db.CustomerAddresses.Any(a => a.CustomerID == data.CustomerID && a.AddressID == data.BillToAddressID));
                bool validShip = data.ShipToAddressID.HasValue && ((sameCustomer && order.ShipToAddressID == data.ShipToAddressID) || db.CustomerAddresses.Any(a => a.CustomerID == data.CustomerID && a.AddressID == data.ShipToAddressID));
                if (!validBill || !validShip)
                    throw new InvalidOperationException("Billing and shipping addresses must belong to the selected customer or be the original order addresses.");
                order.CustomerID = data.CustomerID;
                order.OrderDate = data.OrderDate;
                order.DueDate = data.DueDate;
                order.ShipDate = data.ShipDate;
                order.OnlineOrderFlag = data.OnlineOrderFlag;
                order.Status = data.Status;
                order.BillToAddressID = data.BillToAddressID;
                order.ShipToAddressID = data.ShipToAddressID;
                order.ShipMethod = data.ShipMethod;
                order.CreditCardApprovalCode = data.CreditCardApprovalCode;
                order.Comment = data.Comment;
                order.SubTotal = subtotal;
                order.TaxAmt = tax;
                order.Freight = freight;
                order.ModifiedDate = DateTime.Now;
                if (!orderId.HasValue)
                {
                    order.rowguid = Guid.NewGuid();
                    db.SalesOrderHeaders.Add(order);
                }
                db.SaveChanges();
                var existing = db.SalesOrderDetails.Where(d => d.SalesOrderID == order.SalesOrderID).ToList();
                var retained = new HashSet<int>();
                foreach (var item in data.Items)
                {
                    if (item.SalesOrderDetailID.HasValue)
                    {
                        var detail = existing.SingleOrDefault(d => d.SalesOrderDetailID == item.SalesOrderDetailID.Value);
                        if (detail == null || !retained.Add(detail.SalesOrderDetailID) || detail.ProductID != item.ProductID || detail.UnitPrice != item.UnitPrice || detail.UnitPriceDiscount != item.UnitPriceDiscount)
                            throw new InvalidOperationException("An existing order item has changed. Reload the order before saving.");
                        if (detail.OrderQty != item.Quantity)
                        {
                            detail.OrderQty = checked((short)item.Quantity);
                            detail.ModifiedDate = DateTime.Now;
                        }
                    }
                    else
                    {
                        if (item.UnitPriceDiscount != 0m) throw new InvalidOperationException("New items cannot have a discount.");
                        db.SalesOrderDetails.Add(new SalesOrderDetail
                        {
                            SalesOrderID = order.SalesOrderID,
                            ProductID = item.ProductID,
                            OrderQty = checked((short)item.Quantity),
                            UnitPrice = item.UnitPrice,
                            UnitPriceDiscount = 0m,
                            rowguid = Guid.NewGuid(),
                            ModifiedDate = DateTime.Now
                        });
                    }
                }
                db.SalesOrderDetails.RemoveRange(existing.Where(d => !retained.Contains(d.SalesOrderDetailID)));
                db.SaveChanges();
                transaction.Commit();
                return order.SalesOrderID;
            }
        }

    }
}