using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using BikeStore;
using dbProduct = BikeStore.Product;

namespace BikeStoreDO
{
    public static class ProductDO
    {
        public static List<dbProduct> SearchProducts(
            string productId = "",
            string name = "",
            string productNumber = "",
            int? categoryId = null,
            int? modelId = null,
            string color = "")
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                var query = db.Products
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(productId))
                {
                    int id;

                    if (!int.TryParse(productId.Trim(), out id))
                    {
                        return new List<dbProduct>();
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
                    .Include(p => p.ProductCategory)
                    .Include(p => p.ProductModel)
                    .OrderBy(p => p.ProductID)
                    .ToList();
            }
        }

        public static dbProduct GetProductByID(int productId)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return db.Products
                    .AsNoTracking()
                    .Include(p => p.ProductCategory)
                    .Include(p => p.ProductModel)
                    .FirstOrDefault(p => p.ProductID == productId);
            }
        }

        public static bool ProductNameExists(
            string name, int productId)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return db.Products.Any(p =>
                    p.Name == name &&
                    p.ProductID != productId);
            }
        }

        public static bool ProductNumberExists(
            string productNumber, int productId)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return db.Products.Any(p =>
                    p.ProductNumber == productNumber &&
                    p.ProductID != productId);
            }
        }

        public static dbProduct AddProduct(dbProduct product)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                product.rowguid = Guid.NewGuid();
                product.ModifiedDate = DateTime.Now;

                db.Products.Add(product);
                db.SaveChanges();

                return product;
            }
        }

        public static dbProduct UpdateProduct(dbProduct updatedProduct)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                dbProduct product = db.Products
                    .FirstOrDefault(p =>
                        p.ProductID == updatedProduct.ProductID);

                if (product == null)
                {
                    throw new Exception("Product not found.");
                }

                product.Name = updatedProduct.Name;
                product.ProductNumber = updatedProduct.ProductNumber;
                product.Color = updatedProduct.Color;
                product.StandardCost = updatedProduct.StandardCost;
                product.ListPrice = updatedProduct.ListPrice;
                product.Size = updatedProduct.Size;
                product.Weight = updatedProduct.Weight;
                product.ProductCategoryID = updatedProduct.ProductCategoryID;
                product.ProductModelID = updatedProduct.ProductModelID;
                product.SellStartDate = updatedProduct.SellStartDate;
                product.SellEndDate = updatedProduct.SellEndDate;
                product.DiscontinuedDate = updatedProduct.DiscontinuedDate;
                product.ThumbNailPhoto = updatedProduct.ThumbNailPhoto;
                product.ThumbnailPhotoFileName = updatedProduct.ThumbnailPhotoFileName;
                product.ModifiedDate = DateTime.Now;

                db.SaveChanges();

                return product;
            }
        }

        public static bool HasOrders(int productId)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                return db.SalesOrderDetails
                    .Any(o => o.ProductID == productId);
            }
        }

        public static void DeleteProduct(int productId)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                dbProduct product = db.Products
                    .FirstOrDefault(p => p.ProductID == productId);

                if (product == null)
                {
                    throw new Exception("Product not found.");
                }

                db.Products.Remove(product);
                db.SaveChanges();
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
    }
}