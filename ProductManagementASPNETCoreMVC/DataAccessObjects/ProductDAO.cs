using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
namespace DataAccessObjects
{
    public class ProductDAO
    {
        public static List<Product> GetProducts()
        {
            var listProducts = new List<Product>();
            try
            {
                using var db = new MyDbContext();
                listProducts = db.Products.Include(f=>f.Category).ToList();
                //using Microsoft. EntityFramework Core in order to use Include()
            }
            catch (Exception e){}

            return listProducts;
        }
        public static void SaveProduct(Product p) 
        {
            try
            {
                using var context = new MyDbContext();
                context.Products.Add(p); // Add to Product collection  
                context.SaveChanges(); // Update Database
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);    
            }
        }
        public static void UpdateProduct(Product p)
        {
            try
            {
                using var context = new MyDbContext();
                context.Entry<Product>(p).State
                    = Microsoft.EntityFrameworkCore.EntityState.Modified;
                context.SaveChanges(); // Update Database
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static void DeleteProduct(Product p)
        {
            try
            {
                using var context = new MyDbContext();
                var p1 =
                context.Products.SingleOrDefault(c => c.ProductId == p.ProductId);
                context.Products.Remove(p1);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Product GetProductById(int id)
        {
            using var db = new MyDbContext();
            return db.Products.FirstOrDefault(c => c.ProductId.Equals(id));
        }
    }
}

