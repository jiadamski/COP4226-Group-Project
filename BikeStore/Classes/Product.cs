
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using dbProduct = BikeStore.Product;

namespace BikeStore.Classes
{
    public class Product
    {
        public int ProductId { get; private set; }
        public string Name { get; set; }
        public string ProductNumber { get; set; }
        public string Color { get; set; }
        public decimal StandardCost { get; set; }
        public decimal ListPrice { get; set; }
        public string Size { get; set; }
        public decimal? Weight { get; set; }
        public int? ProductCategoryId { get; set; }
        public string CategoryName { get; private set; }
        public int? ProductModelId { get; set; }
        public string ModelName { get; private set; }
        public DateTime SellStartDate { get; set; }
        public DateTime? SellEndDate { get; set; }
        public DateTime? DiscontinuedDate { get; set; }
        public byte[] ThumbNailPhoto { get; set; }
        public string ThumbnailPhotoFileName { get; set; }
        public DateTime ModifiedDate { get; private set; }

        public Product()
        {
            ProductId = 0;
            SellStartDate = DateTime.Today;
        }

        public static List<Product> GetProducts()
        {
            return SearchProducts();
        }

        public static List<Product> SearchProducts(
            string productId = "",
            string name = "",
            string productNumber = "",
            int? categoryId = null,
            int? modelId = null,
            string color = "")
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                var query = db.Products.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(productId))
                {
                    int id;

                    if (!int.TryParse(productId.Trim(), out id))
                    {
                        return new List<Product>();
                    }

                    query = query.Where(p => p.ProductID == id);
                }

                if (!string.IsNullOrWhiteSpace(name))
                {
                    string value = name.Trim();

                    query = query.Where(p => p.Name.Contains(value));
                }

                if (!string.IsNullOrWhiteSpace(productNumber))
                {
                    string value = productNumber.Trim();

                    query = query.Where(p => p.ProductNumber.Contains(value));
                }

                if (categoryId.HasValue)
                {
                    query = query.Where(p => p.ProductCategoryID == categoryId.Value);
                }

                if (modelId.HasValue)
                {
                    query = query.Where(p => p.ProductModelID == modelId.Value);
                }

                if (!string.IsNullOrWhiteSpace(color))
                {
                    string value = color.Trim();

                    query = query.Where(p => p.Color == value);
                }

                return query
                    .OrderBy(p => p.ProductID)
                    .Select(p => new Product
                    {
                        ProductId = p.ProductID,
                        Name = p.Name,
                        ProductNumber = p.ProductNumber,
                        Color = p.Color,
                        StandardCost = p.StandardCost,
                        ListPrice = p.ListPrice,
                        Size = p.Size,
                        Weight = p.Weight,
                        ProductCategoryId = p.ProductCategoryID,
                        CategoryName = p.ProductCategory != null  ? p.ProductCategory.Name : null,
                        ProductModelId = p.ProductModelID,
                        ModelName = p.ProductModel != null ? p.ProductModel.Name : null,
                        SellStartDate = p.SellStartDate,
                        SellEndDate = p.SellEndDate,
                        DiscontinuedDate = p.DiscontinuedDate,
                        ModifiedDate = p.ModifiedDate
                    })
                    .ToList();
            }
        }

        public void GetProductByID(int productId)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                dbProduct product = db.Products
                    .AsNoTracking()
                    .Include(p => p.ProductCategory)
                    .Include(p => p.ProductModel)
                    .FirstOrDefault(p => p.ProductID == productId);

                if (product == null)
                {
                    throw new Exception("Product not found.");
                }

                LoadProductInfo(product);
            }
        }

        private void LoadProductInfo(dbProduct product)
        {
            ProductId = product.ProductID;
            Name = product.Name;
            ProductNumber = product.ProductNumber;
            Color = product.Color;
            StandardCost = product.StandardCost;
            ListPrice = product.ListPrice;
            Size = product.Size;
            Weight = product.Weight;
            ProductCategoryId = product.ProductCategoryID;
            CategoryName = product.ProductCategory?.Name;
            ProductModelId = product.ProductModelID;
            ModelName = product.ProductModel?.Name;
            SellStartDate = product.SellStartDate;
            SellEndDate = product.SellEndDate;
            DiscontinuedDate = product.DiscontinuedDate;
            ThumbNailPhoto = product.ThumbNailPhoto;
            ThumbnailPhotoFileName = product.ThumbnailPhotoFileName;
            ModifiedDate = product.ModifiedDate;
        }

        private void AssignProductInfo(dbProduct product)
        {
            product.Name = Name;
            product.ProductNumber = ProductNumber;
            product.Color = Color;
            product.StandardCost = StandardCost;
            product.ListPrice = ListPrice;
            product.Size = Size;
            product.Weight = Weight;
            product.ProductCategoryID = ProductCategoryId;
            product.ProductModelID = ProductModelId;
            product.SellStartDate = SellStartDate;
            product.SellEndDate = SellEndDate;
            product.DiscontinuedDate = DiscontinuedDate;
            product.ThumbNailPhoto = ThumbNailPhoto;
            product.ThumbnailPhotoFileName = ThumbnailPhotoFileName;
            product.ModifiedDate = DateTime.Now;
        }

        public void AddProduct()
        {
            ValidateProductInfo();

            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                ValidateUniqueProduct(db);

                dbProduct product = new dbProduct();

                AssignProductInfo(product);

                product.rowguid = Guid.NewGuid();

                db.Products.Add(product);
                db.SaveChanges();

                ProductId = product.ProductID;
                ModifiedDate = product.ModifiedDate;
            }
        }

        public void UpdateProduct()
        {
            ValidateProductInfo();

            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                dbProduct product = db.Products.FirstOrDefault(p => p.ProductID == ProductId);

                if (product == null)
                {
                    throw new Exception("Product not found.");
                }

                ValidateUniqueProduct(db);
                AssignProductInfo(product);
                db.SaveChanges();

                ModifiedDate = product.ModifiedDate;
            }
        }

        public void DeleteProduct()
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                dbProduct product = db.Products.FirstOrDefault(p => p.ProductID == ProductId);

                if (product == null)
                {
                    throw new Exception("Product not found.");
                }

                bool hasOrders = db.SalesOrderDetails
                    .Any(o => o.ProductID == ProductId);

                if (hasOrders)
                {
                    throw new Exception("This product cannot be deleted because " + "it is associated with existing sales orders.");
                }

                db.Products.Remove(product);
                db.SaveChanges();

                ProductId = 0;
            }
        }

        public static List<ProductCategory> GetCategories()
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return db.ProductCategories
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .ToList();
            }
        }

        public static List<ProductModel> GetModels()
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return db.ProductModels
                    .AsNoTracking()
                    .OrderBy(m => m.Name)
                    .ToList();
            }
        }

        public static List<string> GetColors()
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return db.Products
                    .Where(p => p.Color != null && p.Color != "")
                    .Select(p => p.Color)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
            }
        }

        private void ValidateUniqueProduct(BikeStoreEntities db)
        {
            bool nameExists = db.Products.Any(p => p.Name == Name && p.ProductID != ProductId);

            if (nameExists)
            {
                throw new Exception("A product with this name already exists.");
            }

            bool numberExists = db.Products.Any(p => p.ProductNumber == ProductNumber && p.ProductID != ProductId);

            if (numberExists)
            {
                throw new Exception("A product with this product number already exists.");
            }
        }

        private void ValidateProductInfo()
        {
            Name = Name?.Trim();
            ProductNumber = ProductNumber?.Trim();
            Color = string.IsNullOrWhiteSpace(Color) ? null : Color.Trim();
            Size = string.IsNullOrWhiteSpace(Size) ? null : Size.Trim();

            if (string.IsNullOrWhiteSpace(Name))
            {
                throw new Exception("Product name is required.");
            }

            if (string.IsNullOrWhiteSpace(ProductNumber))
            {
                throw new Exception("Product number is required.");
            }

            if (Name.Length > 50)
            {
                throw new Exception("Product name cannot exceed 50 characters.");
            }

            if (ProductNumber.Length > 25)
            {
                throw new Exception("Product number cannot exceed 25 characters.");
            }

            if (Color != null && Color.Length > 15)
            {
                throw new Exception("Color cannot exceed 15 characters.");
            }

            if (Size != null && Size.Length > 5)
            {
                throw new Exception(
                    "Size cannot exceed 5 characters.");
            }

            if (StandardCost < 0)
            {
                throw new Exception("Standard cost cannot be negative.");
            }

            if (ListPrice < 0)
            {
                throw new Exception("List price cannot be negative.");
            }

            if (Weight.HasValue && (Weight.Value <= 0 || Weight.Value > 999999.99m))
            {
                throw new Exception("Weight must be greater than zero " + "and cannot exceed 999999.99.");
            }

            if (SellEndDate.HasValue && SellEndDate.Value < SellStartDate)
            {
                throw new Exception("Sell end date cannot be before sell start date.");
            }

            if (ThumbnailPhotoFileName != null && ThumbnailPhotoFileName.Length > 50)
            {
                throw new Exception("Image filename cannot exceed 50 characters.");
            }
        }
    }
}