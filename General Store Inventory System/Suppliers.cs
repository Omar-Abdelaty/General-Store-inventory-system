using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_Management_System
{
    internal class Supplier
    {
        //fields

        private int _supplierID;
        private string _supplierName;
        private List<Product> _suppliedProducts;//private so only supplier class access it

        //constructor
        public Supplier()
        {
            _supplierID = 0;
            _supplierName = "n/a";
            _suppliedProducts = new List<Product>();
        }
        public Supplier(int id, string supplierName)
        {
            _supplierID = id;
            _supplierName = supplierName;
            _suppliedProducts = new List<Product>();
        }
        public int supplierID
        {
            get { return _supplierID; }
            set { if (value > 0) _supplierID = value; } // if condition to protect from bad data
        }
        public string supplierName
        {
            get { return _supplierName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _supplierName = value;
                }
            }

        }
        // add product to supplier
        public void Addproduct(Product product)
        { //product is data type
            foreach (Product p in _suppliedProducts)
            {
                if (p.ID == product.ID)
                {
                    Console.WriteLine($"product Id {product.ID} already exists for supplier '{_supplierName}' .");
                    return;
                }

            }
            _suppliedProducts.Add(product);
            Console.WriteLine($"Product '{product.Name}'linked to supplier '{_supplierName}");


        }
        //view all products
        public void viewsupplierproducts()
        {
            if (_suppliedProducts.Count == 0)
            {
                Console.WriteLine($" Supplier '{_supplierName}' has no products linked.");
                return;
            }
            Console.WriteLine($"\n products supplied by {_supplierName}(Id:{_supplierID})");
            foreach (Product p in _suppliedProducts)
            {
                Console.WriteLine($" ID : {p.ID} | Name: {p.Name} | price: ${p.Price} | Quantity: {p.Quantity}");
            }
        }

        public void RemoveProduct(int productID)
        {
            for (int i = 0; i < _suppliedProducts.Count; i++)
            {
                if (_suppliedProducts[i].ID == productID)
                {
                    _suppliedProducts.RemoveAt(i);

                    Console.WriteLine("Product removed.");
                    return;
                }
            }

            Console.WriteLine("Product not found.");
        }

        public Product SearchProduct(int productID)
        {
            foreach (Product p in _suppliedProducts)
            {
                if (p.ID == productID)
                {
                    return p;
                }
            }

            return null;
        }

        public int ProductCount()
        {
            return _suppliedProducts.Count;
        }

        public void SupplierInfo()
        {
            Console.WriteLine($"Supplier ID: {_supplierID}");
            Console.WriteLine($"Supplier Name: {_supplierName}");
        }


        public List<Product> getsuppliedproducts()
        {
            return _suppliedProducts;
        }
        //Because the list is private, no one outside Supplier can access it directly
        // so getsuppliedproducts to help to be accesed
    }
}