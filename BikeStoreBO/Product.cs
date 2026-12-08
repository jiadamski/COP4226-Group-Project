using System;
using System.Collections.Generic;
using System.Linq;
using BikeStoreDO;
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
            return ProductDO.SearchProducts(
                productId,
                name,
                productNumber,
                categoryId,
                modelId,
                color)
                .Select(p =>
                {
                    Product product = new Product();

                    product.LoadProductInfo(p, false);

                    return product;
                })
                .ToList();
        }

        public void GetProductByID(int productId)
        {
            dbProduct product = ProductDO.GetProductByID(productId);

            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            LoadProductInfo(product);
        }

        private void LoadProductInfo(
            dbProduct product,
            bool includePhoto = true)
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
            ModifiedDate = product.ModifiedDate;

            if (includePhoto)
            {
                ThumbNailPhoto = product.ThumbNailPhoto;
                ThumbnailPhotoFileName = product.ThumbnailPhotoFileName;
            }
        }

        private void AssignProductInfo(dbProduct product)
        {
            product.ProductID = ProductId;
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
        }

        public void AddProduct()
        {
            ValidateProductInfo();
            ValidateUniqueProduct();

            dbProduct product = new dbProduct();

            AssignProductInfo(product);

            product = ProductDO.AddProduct(product);

            ProductId = product.ProductID;
            ModifiedDate = product.ModifiedDate;
        }

        public void UpdateProduct()
        {
            ValidateProductInfo();

            if (ProductDO.GetProductByID(ProductId) == null)
            {
                throw new Exception("Product not found.");
            }

            ValidateUniqueProduct();

            dbProduct product = new dbProduct();

            AssignProductInfo(product);

            product = ProductDO.UpdateProduct(product);

            ModifiedDate = product.ModifiedDate;
        }

        public void DeleteProduct()
        {
            if (ProductDO.GetProductByID(ProductId) == null)
            {
                throw new Exception("Product not found.");
            }

            if (ProductDO.HasOrders(ProductId))
            {
                throw new Exception(
                    "This product cannot be deleted because " +
                    "it is associated with existing sales orders.");
            }

            ProductDO.DeleteProduct(ProductId);

            ProductId = 0;
        }

        public static List<ProductCategoryInfo> GetCategories()
        {
            return ProductDO.GetCategories().Select(c => new ProductCategoryInfo
            { ProductCategoryID = c.ProductCategoryID, Name = c.Name }).ToList();
        }

        public static List<ProductModelInfo> GetModels()
        {
            return ProductDO.GetModels().Select(m => new ProductModelInfo
            { ProductModelID = m.ProductModelID, Name = m.Name }).ToList();
        }

        public static List<string> GetColors()
        {
            return ProductDO.GetColors();
        }

        private void ValidateUniqueProduct()
        {
            if (ProductDO.ProductNameExists(Name, ProductId))
            {
                throw new Exception(
                    "A product with this name already exists.");
            }

            if (ProductDO.ProductNumberExists(ProductNumber, ProductId))
            {
                throw new Exception(
                    "A product with this product number already exists.");
            }
        }

        private void ValidateProductInfo()
        {
            Name = Name?.Trim();
            ProductNumber = ProductNumber?.Trim();

            Color = string.IsNullOrWhiteSpace(Color)
                ? null
                : Color.Trim();

            Size = string.IsNullOrWhiteSpace(Size)
                ? null
                : Size.Trim();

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
                throw new Exception(
                    "Product name cannot exceed 50 characters.");
            }

            if (ProductNumber.Length > 25)
            {
                throw new Exception(
                    "Product number cannot exceed 25 characters.");
            }

            if (Color != null && Color.Length > 15)
            {
                throw new Exception(
                    "Color cannot exceed 15 characters.");
            }

            if (Size != null && Size.Length > 5)
            {
                throw new Exception(
                    "Size cannot exceed 5 characters.");
            }

            if (!ProductCategoryId.HasValue || ProductCategoryId.Value <= 0)
                throw new Exception("Product category is required.");

            if (!ProductModelId.HasValue || ProductModelId.Value <= 0)
                throw new Exception("Product model is required.");

            if (StandardCost < 0)
            {
                throw new Exception(
                    "Standard cost cannot be negative.");
            }

            if (ListPrice < 0)
            {
                throw new Exception(
                    "List price cannot be negative.");
            }

            if (Weight.HasValue &&
                (Weight.Value <= 0 || Weight.Value > 999999.99m))
            {
                throw new Exception(
                    "Weight must be greater than zero " +
                    "and cannot exceed 999999.99.");
            }

            if (SellEndDate.HasValue &&
                SellEndDate.Value < SellStartDate)
            {
                throw new Exception(
                    "Sell end date cannot be before sell start date.");
            }

            if (ThumbnailPhotoFileName != null &&
                ThumbnailPhotoFileName.Length > 50)
            {
                throw new Exception(
                    "Image filename cannot exceed 50 characters.");
            }
        }
    }
    public class ProductCategoryInfo
    {
        public int ProductCategoryID { get; set; }
        public string Name { get; set; }
    }

    public class ProductModelInfo
    {
        public int ProductModelID { get; set; }
        public string Name { get; set; }
    }
}