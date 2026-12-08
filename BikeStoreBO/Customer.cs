
using System;
using System.Collections.Generic;
using System.Linq;
using BikeStoreDO;
using dbCustomer = BikeStore.Customer;

namespace BikeStore.Classes
{
    public class Customer : Person
    {
        public int CustomerId { get; private set; }
        public string Title { get; set; }
        public string Suffix { get; set; }
        public string CompanyName { get; set; }
        public string SalesPerson { get; set; }
        public bool NameStyle { get; set; }
        public DateTime ModifiedDate { get; private set; }

        public List<CustomerAddressInfo> Addresses
        { get; private set; } = new List<CustomerAddressInfo>();

        public Customer()
        {
            CustomerId = 0;
            NameStyle = false;
        }

        public static List<Customer> GetCustomers()
        {
            var dbCustomers = CustomerDO.GetCustomers();

            return ConvertCustomers(dbCustomers);
        }

        public void GetCustomerByID(int customerId)
        {
            var customer = CustomerDO.GetCustomerByID(customerId);

            if (customer == null)
            {
                throw new Exception("Customer not found.");
            }

            LoadCustomerInfo(customer);
        }

        private void LoadCustomerInfo(dbCustomer customer)
        {
            CustomerId = customer.CustomerID;
            NameStyle = customer.NameStyle;
            Title = customer.Title;
            FirstName = customer.FirstName;
            MiddleName = customer.MiddleName;
            LastName = customer.LastName;
            Suffix = customer.Suffix;
            CompanyName = customer.CompanyName;
            SalesPerson = customer.SalesPerson;
            EmailAddress = customer.EmailAddress;
            Phone = customer.Phone;
            ModifiedDate = customer.ModifiedDate;
        }

        private static List<Customer> ConvertCustomers(
            List<dbCustomer> dbCustomers)
        {
            List<Customer> customers = new List<Customer>();

            foreach (var record in dbCustomers)
            {
                Customer customer = new Customer();

                customer.LoadCustomerInfo(record);

                customers.Add(customer);
            }

            return customers;
        }

        private dbCustomer CreateCustomerEntity()
        {
            return new dbCustomer
            {
                CustomerID = CustomerId,
                NameStyle = NameStyle,
                Title = Title,
                FirstName = FirstName,
                MiddleName = MiddleName,
                LastName = LastName,
                Suffix = Suffix,
                CompanyName = CompanyName,
                SalesPerson = SalesPerson,
                EmailAddress = EmailAddress,
                Phone = Phone,
                ModifiedDate = DateTime.Now
            };
        }

        private List<CustomerAddressData> ConvertAddresses()
        {
            return Addresses.Select(info =>
                new CustomerAddressData
                {
                    AddressId = info.AddressId,
                    AddressType = info.AddressType,
                    AddressLine1 = info.AddressLine1,
                    AddressLine2 = info.AddressLine2,
                    City = info.City,
                    StateProvince = info.StateProvince,
                    CountryRegion = info.CountryRegion,
                    PostalCode = info.PostalCode
                }).ToList();
        }

        public void AddCustomer()
        {
            ValidateCustomerInfo();
            ValidateAddresses();

            var customer = CreateCustomerEntity();

            string password = Guid.NewGuid().ToString("N");
            string salt = BCrypt.Net.BCrypt.GenerateSalt();

            customer.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(password, salt);

            customer.PasswordSalt = salt.Substring(0, 10);
            customer.rowguid = Guid.NewGuid();

            customer = CustomerDO.AddCustomer(
                customer, ConvertAddresses());

            LoadCustomerInfo(customer);
            LoadAddresses();
        }

        public void UpdateCustomer()
        {
            ValidateCustomerInfo();
            ValidateAddresses();

            var customer = CreateCustomerEntity();

            customer = CustomerDO.UpdateCustomer(
                customer, ConvertAddresses());

            LoadCustomerInfo(customer);
            LoadAddresses();
        }

        public void DeleteCustomer()
        {
            var customer = CustomerDO.GetCustomerByID(CustomerId);

            if (customer == null)
            {
                throw new Exception("Customer not found.");
            }

            if (CustomerDO.HasOrders(CustomerId))
            {
                throw new Exception(
                    "This customer cannot be deleted because " +
                    "they have existing sales orders.");
            }

            if (CustomerDO.HasAddresses(CustomerId))
            {
                throw new Exception(
                    "This customer cannot be deleted because " +
                    "they have associated addresses.");
            }

            CustomerDO.DeleteCustomer(CustomerId);

            CustomerId = 0;
        }

        public static List<Customer> SearchCustomers(
            string customerId = "",
            string firstName = "",
            string middleName = "",
            string lastName = "",
            string companyName = "",
            string address = "",
            string phone = "",
            string emailAddress = "")
        {
            var dbCustomers = CustomerDO.SearchCustomers(
                customerId,
                firstName,
                middleName,
                lastName,
                companyName,
                address,
                phone,
                emailAddress);

            return ConvertCustomers(dbCustomers);
        }

        private void ValidateCustomerInfo()
        {
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                throw new Exception("First name is required.");
            }

            if (string.IsNullOrWhiteSpace(LastName))
            {
                throw new Exception("Last name is required.");
            }

            if (FirstName.Length > 50)
            {
                throw new Exception(
                    "First name cannot exceed 50 characters.");
            }

            if (LastName.Length > 50)
            {
                throw new Exception(
                    "Last name cannot exceed 50 characters.");
            }

            if (!string.IsNullOrWhiteSpace(EmailAddress))
            {
                try
                {
                    var email =
                        new System.Net.Mail.MailAddress(EmailAddress);

                    if (email.Address != EmailAddress)
                    {
                        throw new Exception();
                    }
                }
                catch
                {
                    throw new Exception("Invalid email address.");
                }
            }

            FirstName = FirstName.Trim();
            LastName = LastName.Trim();

            MiddleName = string.IsNullOrWhiteSpace(MiddleName)
                ? null : MiddleName.Trim();

            EmailAddress = string.IsNullOrWhiteSpace(EmailAddress)
                ? null : EmailAddress.Trim();

            Phone = string.IsNullOrWhiteSpace(Phone)
                ? null : Phone.Trim();

            CompanyName = string.IsNullOrWhiteSpace(CompanyName)
                ? null : CompanyName.Trim();
        }

        private void ValidateAddresses()
        {
            if (Addresses == null || Addresses.Count == 0)
            {
                throw new Exception(
                    "Please add at least one address before saving.");
            }

            foreach (var address in Addresses)
            {
                if (address == null ||
                    string.IsNullOrWhiteSpace(address.AddressType) ||
                    string.IsNullOrWhiteSpace(address.AddressLine1) ||
                    string.IsNullOrWhiteSpace(address.City) ||
                    string.IsNullOrWhiteSpace(address.StateProvince) ||
                    string.IsNullOrWhiteSpace(address.CountryRegion) ||
                    string.IsNullOrWhiteSpace(address.PostalCode))
                {
                    throw new Exception(
                        "Please complete all required address fields.");
                }
            }

            bool duplicateAddressIds = Addresses
                .Where(a => a.AddressId != 0)
                .GroupBy(a => a.AddressId)
                .Any(g => g.Count() > 1);

            if (duplicateAddressIds)
            {
                throw new Exception(
                    "The same existing address cannot be added twice.");
            }
        }

        public void LoadAddresses()
        {
            var dbAddresses =
                CustomerDO.GetAddresses(CustomerId);

            Addresses = dbAddresses.Select(info =>
                new CustomerAddressInfo
                {
                    AddressId = info.AddressId,
                    AddressType = info.AddressType,
                    AddressLine1 = info.AddressLine1,
                    AddressLine2 = info.AddressLine2,
                    City = info.City,
                    StateProvince = info.StateProvince,
                    CountryRegion = info.CountryRegion,
                    PostalCode = info.PostalCode
                }).ToList();
        }
    }
}