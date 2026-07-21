using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_Management_System
{
    internal class Inventory
    {
        //list stores object of type Product
        // List<Product> is like a dynamic container that can hold multiple Product objects
        private List<Product> products = new List<Product>();

        //add product
        public void AddProduct(Product product)
        {
            //prevent duplicate IDs 
            foreach (Product p in products)//loop visit all the elements fi el list(products)
            {//check if the id is found in one of the elements in the list  
                if (p.ID == product.ID)
                {
                    Console.WriteLine("Product ID already exists!");
                    return;
                }
            }
            //else means that the id is not found so we will add the product 
            products.Add(product);
            Console.WriteLine("Product added successfully");
        }
        //removing a product
        public void RemoveProduct(int id)
        {
            //is a temporary variable used to store the product we found before removing it
            //because we can not remove items directly inside foreach loop this is unsafe
            Product productToRemove = null;
            foreach (Product p in products)
            {
                if (p.ID == id)
                {
                    productToRemove = p;
                    break;
                }
            }
            if (productToRemove != null)
            {
                products.Remove(productToRemove);
            }
            else
            {
                Console.WriteLine("Product not found ");
            }
        }
        //searching for a product
        public Product SearchProduct(int id)
        {
            foreach (Product p in products)
            {
                if (p.ID == id)
                {
                    return p;//return exits the entire function
                }
            }
            return null;
        }

        //update product
        public void UpdateProduct(int id, string name, double price, int quantity)
        {
            Product product = SearchProduct(id);
            if (product != null)
            {
                product.UpdateProduct(name, price, quantity);
                Console.WriteLine("Product updated successfully");
            }
            else  //product=null
            {
                Console.WriteLine("Product not found");
            }
        }
        public void ViewAllProducts()
        {
            if (products.Count == 0)//count is a property returns a value already stored in memory O(1)
            {
                Console.WriteLine("Inventory is empty");
                return;
            }
            foreach (Product p in products)
            {
                Console.WriteLine("-------------------");
                Console.WriteLine("ID:" + p.ID);
                Console.WriteLine("Name:" + p.Name);
                Console.WriteLine("Price:" + p.Price);
                Console.WriteLine("Quantity:" + p.Quantity);
            }

        }

        public List<Product> GetAllProducts()
        {
            return products;
        }

    }
}