using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Reflection.Metadata.BlobBuilder;

namespace UnitTests.MockClasses
{
    public class ProductMockManager : IProductDBManager
    {
        List<Product> products=new List<Product>();
        List<Product> InactiveProducts = new List<Product>();


        public void DeleteProduct(Product product)
        {
            foreach (Product product1 in products)
            {
                if (product.GetId() == product.GetId())
                {
                    products.Remove(product);
                    break;
                }
            }
        }

        public void EditProduct(Product product)
        {
            foreach (Product product1 in products)
            {
                if (product.GetId() == product1.GetId())
                {
                    products.Remove(product1);
                    products.Add(product);
                    break;
                }
            }
        }
        public void EditProductQuantity(Product product)
        {
            foreach (Product product1 in products)
            {
                if (product.GetId() == product1.GetId())
                {
                    products.Remove(product1);
                    products.Add(product);
                    break;
                }
            }
        }

        public List<Product> GetAllAudioBooks()
        {
            List<Product> audiobooks = new List<Product>();
            foreach (Product product in products)
            {
                if (product is AudioBook)
                {
                    audiobooks.Add(product);
                }
            }
            return audiobooks;
        }

        public List<Product> GetAllBooks()
        {
            List<Product> books = new List<Product>();
            foreach (Product product in products)
            {
                if (product is Book)
                {
                    books.Add(product);
                }
            }
            return books;
        }

        public List<Product> GetAllActiveProducts()
        {
            return products;
        }

        public Product GetProductById(int productId)
        {
            foreach (Product product in products)
            {
                if (product.GetId() == productId)
                {
                    return product;
                }
            }
            return null;
        }

        public List<Product> GetProductByName(string name)
        {
            List<Product > productsFound = new List<Product>();
            foreach (Product product in products)
            {
                if (product.GetTitle().ToLower() == name.ToLower())
                {
                    productsFound.Add(product);
                }
            }
            return productsFound;
        }

        public List<Product> GetProductsByGenre(string genre)
        {
            List<Product> productsFound = new List<Product>();
            foreach (Product product in products)
            {
                if (product.GetGenre().ToString() == genre)
                {
                    productsFound.Add(product);
                }
            }
            return productsFound;
        }

        public List<Product> GetProductsWithPagination(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetTop5PopularAudioBooks()
        {
            throw new NotImplementedException();
        }

        public Dictionary<Product, int> GetTop5PopularAudioBooksAndSoldCount()
        {
            throw new NotImplementedException();
        }

        public List<Product> GetTop5PopularBooks()
        {
            throw new NotImplementedException();
        }

        public Dictionary<Product, int> GetTop5PopularBooksAndSoldCount()
        {
            throw new NotImplementedException();
        }

        public int InsertProduct(Product product)
        {
            products.Add(product);
            return (int)product.GetId();
        }
        public void InsertInactiveProduct(Product product)
        {
            InactiveProducts.Add(product);
        }
        public List<Product> GetAllInactiveProducts()
        {
            return InactiveProducts;
        }

        public List<Product> GetInactiveProductsByName(string name)
        {
            List<Product> products = new List<Product>();

            foreach (Product product in InactiveProducts) 
            { 
                if(product.GetTitle() == name)
                {
                    products.Add(product);
                }
            }
            return products;
        }

        public List<Product> GetAllInactiveBooks()
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAllInactiveAudioBooks()
        {
            throw new NotImplementedException();
        }

        //{
        //    List<Product> products = new List<Product>();

        //    foreach (Product product in InactiveProducts)
        //    {
        //        if (product is Book)
        //        {
        //            products.Add(product);
        //        }
        //    }
        //    return products;
        //}

        //{
        //    List<Product> products = new List<Product>();

        //    foreach (Product product in InactiveProducts)
        //    {
        //        if (product is AudioBook)
        //        {
        //            products.Add(product);
        //        }
        //    }
        //    return products;
        //}
    }
}
