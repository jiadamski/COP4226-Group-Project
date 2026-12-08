
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using BikeStore;
using dbCustomer = BikeStore.Customer;

namespace BikeStoreDO
{
    public class CustomerDO
    {
        public static List<dbCustomer> GetCustomers()
        {
            using (var db = new BikeStoreEntities())
            {
                return db.Customers
                    .AsNoTracking()
                    .OrderBy(c => c.CustomerID)
                    .ToList();
            }
        }

        public static dbCustomer GetCustomerByID(int customerId)
        {
            using (var db = new BikeStoreEntities())
            {
                return db.Customers
                    .AsNoTracking()
                    .FirstOrDefault(c =>
                        c.CustomerID == customerId);
            }
        }

        public static dbCustomer AddCustomer(
            dbCustomer customer,
            List<CustomerAddressData> addresses)
        {
            using (var db = new BikeStoreEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Customers.Add(customer);
                    db.SaveChanges();

                    foreach (var info in addresses)
                    {
                        AddCustomerAddress(
                            db, customer.CustomerID, info);
                    }

                    db.SaveChanges();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }

                return customer;
            }
        }

        public static dbCustomer UpdateCustomer(
            dbCustomer updatedCustomer,
            List<CustomerAddressData> addresses)
        {
            using (var db = new BikeStoreEntities())
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var customer = db.Customers.FirstOrDefault(c =>
                        c.CustomerID == updatedCustomer.CustomerID);

                    if (customer == null)
                    {
                        throw new Exception("Customer not found.");
                    }

                    customer.NameStyle = updatedCustomer.NameStyle;
                    customer.Title = updatedCustomer.Title;
                    customer.FirstName = updatedCustomer.FirstName;
                    customer.MiddleName = updatedCustomer.MiddleName;
                    customer.LastName = updatedCustomer.LastName;
                    customer.Suffix = updatedCustomer.Suffix;
                    customer.CompanyName = updatedCustomer.CompanyName;
                    customer.SalesPerson = updatedCustomer.SalesPerson;
                    customer.EmailAddress = updatedCustomer.EmailAddress;
                    customer.Phone = updatedCustomer.Phone;
                    customer.ModifiedDate = DateTime.Now;

                    var existingLinks = db.CustomerAddresses
                        .Where(ca =>
                            ca.CustomerID == customer.CustomerID)
                        .ToList();

                    // Remove relationships that no longer exist
                    // in the customer's address list.
                    foreach (var link in existingLinks)
                    {
                        bool stillExists = addresses.Any(a =>
                            a.AddressId == link.AddressID);

                        if (!stillExists)
                        {
                            db.CustomerAddresses.Remove(link);
                        }
                    }

                    foreach (var info in addresses)
                    {
                        if (info.AddressId == 0)
                        {
                            AddCustomerAddress(
                                db, customer.CustomerID, info);
                        }
                        else
                        {
                            var link = existingLinks.FirstOrDefault(
                                ca => ca.AddressID == info.AddressId);

                            if (link == null)
                            {
                                throw new Exception(
                                    "Address relationship not found.");
                            }

                            var address = db.Addresses.FirstOrDefault(
                                a => a.AddressID == info.AddressId);

                            if (address == null)
                            {
                                throw new Exception(
                                    "Address not found.");
                            }

                            bool isShared = db.CustomerAddresses.Any(
                                ca => ca.AddressID == info.AddressId &&
                                ca.CustomerID != customer.CustomerID);

                            bool addressChanged =
                                address.AddressLine1 != info.AddressLine1 ||
                                address.AddressLine2 != info.AddressLine2 ||
                                address.City != info.City ||
                                address.StateProvince != info.StateProvince ||
                                address.CountryRegion != info.CountryRegion ||
                                address.PostalCode != info.PostalCode;

                            bool usedByOrder = db.SalesOrderHeaders.Any(o => o.BillToAddressID == info.AddressId || o.ShipToAddressID == info.AddressId);

                            if ((isShared || usedByOrder) && addressChanged)
                            {
                                // Do not modify an address that
                                // belongs to another customer or historical order.
                                db.CustomerAddresses.Remove(link);

                                AddCustomerAddress(
                                    db, customer.CustomerID, info);
                            }
                            else
                            {
                                if (addressChanged)
                                {
                                    address.AddressLine1 = info.AddressLine1;
                                    address.AddressLine2 = info.AddressLine2;
                                    address.City = info.City;
                                    address.StateProvince = info.StateProvince;
                                    address.CountryRegion = info.CountryRegion;
                                    address.PostalCode = info.PostalCode;
                                    address.ModifiedDate = DateTime.Now;
                                }

                                if (link.AddressType != info.AddressType)
                                {
                                    link.AddressType = info.AddressType;
                                    link.ModifiedDate = DateTime.Now;
                                }
                            }
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    return customer;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private static void AddCustomerAddress(
            BikeStoreEntities db,
            int customerId,
            CustomerAddressData info)
        {
            var address = new Address
            {
                AddressLine1 = info.AddressLine1,
                AddressLine2 = info.AddressLine2,
                City = info.City,
                StateProvince = info.StateProvince,
                CountryRegion = info.CountryRegion,
                PostalCode = info.PostalCode,
                rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };

            db.Addresses.Add(address);
            db.SaveChanges();

            var customerAddress = new CustomerAddress
            {
                CustomerID = customerId,
                AddressID = address.AddressID,
                AddressType = info.AddressType,
                rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            };

            db.CustomerAddresses.Add(customerAddress);
        }

        public static bool HasOrders(int customerId)
        {
            using (var db = new BikeStoreEntities())
            {
                return db.SalesOrderHeaders.Any(o =>
                    o.CustomerID == customerId);
            }
        }

        public static bool HasAddresses(int customerId)
        {
            using (var db = new BikeStoreEntities())
            {
                return db.CustomerAddresses.Any(a =>
                    a.CustomerID == customerId);
            }
        }

        public static void DeleteCustomer(int customerId)
        {
            using (var db = new BikeStoreEntities())
            {
                var customer = db.Customers.FirstOrDefault(c =>
                    c.CustomerID == customerId);

                if (customer == null)
                {
                    throw new Exception("Customer not found.");
                }

                db.Customers.Remove(customer);
                db.SaveChanges();
            }
        }

        public static List<dbCustomer> SearchCustomers(
            string customerId = "",
            string firstName = "",
            string middleName = "",
            string lastName = "",
            string companyName = "",
            string address = "",
            string phone = "",
            string emailAddress = "")
        {
            using (var db = new BikeStoreEntities())
            {
                var query = db.Customers
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(customerId))
                {
                    int id;

                    if (!int.TryParse(customerId.Trim(), out id))
                    {
                        return new List<dbCustomer>();
                    }

                    query = query.Where(c => c.CustomerID == id);
                }

                if (!string.IsNullOrWhiteSpace(firstName))
                {
                    string value = firstName.Trim();

                    query = query.Where(c =>
                        c.FirstName.Contains(value));
                }

                if (!string.IsNullOrWhiteSpace(middleName))
                {
                    string value = middleName.Trim();

                    query = query.Where(c =>
                        c.MiddleName != null &&
                        c.MiddleName.Contains(value));
                }

                if (!string.IsNullOrWhiteSpace(lastName))
                {
                    string value = lastName.Trim();

                    query = query.Where(c =>
                        c.LastName.Contains(value));
                }

                if (!string.IsNullOrWhiteSpace(companyName))
                {
                    string value = companyName.Trim();

                    query = query.Where(c =>
                        c.CompanyName != null &&
                        c.CompanyName.Contains(value));
                }

                if (!string.IsNullOrWhiteSpace(address))
                {
                    string value = address.Trim();

                    query = query.Where(c =>
                        db.CustomerAddresses.Any(ca =>
                            ca.CustomerID == c.CustomerID &&
                            db.Addresses.Any(a =>
                                a.AddressID == ca.AddressID &&
                                (
                                    a.AddressLine1.Contains(value) ||
                                    (a.AddressLine2 != null &&
                                     a.AddressLine2.Contains(value))
                                )
                            )
                        )
                    );
                }

                string phoneDigits = new string(
                    (phone ?? "").Where(char.IsDigit).ToArray());

                if (!string.IsNullOrWhiteSpace(phoneDigits))
                {
                    query = query.Where(c =>
                        c.Phone != null &&
                        c.Phone
                            .Replace("(", "")
                            .Replace(")", "")
                            .Replace("-", "")
                            .Replace(" ", "")
                            .Replace(".", "")
                            .Contains(phoneDigits));
                }

                if (!string.IsNullOrWhiteSpace(emailAddress))
                {
                    string value = emailAddress.Trim();

                    query = query.Where(c =>
                        c.EmailAddress != null &&
                        c.EmailAddress.Contains(value));
                }

                return query
                    .OrderBy(c => c.CustomerID)
                    .ToList();
            }
        }

        public static List<CustomerAddressData> GetAddresses(
            int customerId)
        {
            using (var db = new BikeStoreEntities())
            {
                return (
                    from ca in db.CustomerAddresses
                    join a in db.Addresses
                        on ca.AddressID equals a.AddressID
                    where ca.CustomerID == customerId
                    select new CustomerAddressData
                    {
                        AddressId = a.AddressID,
                        AddressType = ca.AddressType,
                        AddressLine1 = a.AddressLine1,
                        AddressLine2 = a.AddressLine2,
                        City = a.City,
                        StateProvince = a.StateProvince,
                        CountryRegion = a.CountryRegion,
                        PostalCode = a.PostalCode
                    }
                ).ToList();
            }
        }
    }
}