using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory_Management_System
{

    internal class Product
    {
        // Fields
        private int _ID;
        private string _Name;
        private double _Price;
        private int _Quantity;
        private static int _counter = 1;

        public Product()
        {
            _ID = 2400 + _counter++;
            _Name = "N/A";
            _Price = 10.00;
            _Quantity = 0;
        }

        public Product(string name, double price, int quantity)
        {
            _ID = 2400 + _counter++;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        // Accessors
        public int ID
        {
            get { return _ID; } // e.g (int x = product.ID;)   returns _ID 

        }
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        public double Price
        {
            get { return _Price; }
            set
            {
                if (value > 0)
                    _Price = value;
            }
        }
        public int Quantity
        {
            get { return _Quantity; }
            set
            {
                if (value >= 0)
                    _Quantity = value;
            }
        }

        public void UpdateProduct(string name, double price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

    }
}
