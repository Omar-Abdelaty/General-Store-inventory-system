using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class MainForm : Form
    {
        private Inventory _inventory;
        private List<Supplier> _suppliers;

        public MainForm()
        {
            InitializeComponent();
            _inventory = new Inventory();
            _suppliers = new List<Supplier>();
            
            // Add some initial data for demonstration
            _inventory.AddProduct(new Product("Laptop", 50000, 5));
            _inventory.AddProduct(new Product("Mouse", 300, 20));
            
            Supplier s1 = new Supplier(101, "TechCorp");
            var products = _inventory.GetAllProducts();
            if (products.Count > 0)
            {
                s1.Addproduct(products[0]); 
            }
            _suppliers.Add(s1);

            RefreshProductList();
            RefreshSupplierList();
            RefreshDropdowns();
        }

        private void RefreshProductList()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = _inventory.GetAllProducts();
        }

        private void RefreshSupplierList()
        {
            dgvSuppliers.DataSource = null;
            dgvSuppliers.DataSource = _suppliers.ToList();
            RefreshSupplierProducts();
        }

        private void RefreshSupplierProducts()
        {
            if (dgvSuppliers.SelectedRows.Count > 0)
            {
                var selectedSupplier = (Supplier)dgvSuppliers.SelectedRows[0].DataBoundItem;
                dgvSupplierProducts.DataSource = null;
                dgvSupplierProducts.DataSource = selectedSupplier.getsuppliedproducts();
            }
            else
            {
                dgvSupplierProducts.DataSource = null;
            }
        }

        private void RefreshDropdowns()
        {
            cmbProducts.DataSource = null;
            cmbProducts.DataSource = _inventory.GetAllProducts();
            cmbProducts.DisplayMember = "Name";
            cmbProducts.ValueMember = "ID";
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtProdName.Text;
                double price = double.Parse(txtProdPrice.Text);
                int qty = int.Parse(txtProdQty.Text);

                _inventory.AddProduct(new Product(name, price, qty));
                RefreshProductList();
                RefreshDropdowns();
                ClearProductInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product. Check input values. " + ex.Message);
            }
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                try
                {
                    Product p = (Product)dgvProducts.SelectedRows[0].DataBoundItem;
                    string name = txtProdName.Text;
                    double price = double.Parse(txtProdPrice.Text);
                    int qty = int.Parse(txtProdQty.Text);

                    _inventory.UpdateProduct(p.ID, name, price, qty);
                    RefreshProductList();
                    RefreshDropdowns();
                    RefreshSupplierProducts(); // In case product name changed
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating product. " + ex.Message);
                }
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                Product p = (Product)dgvProducts.SelectedRows[0].DataBoundItem;
                _inventory.RemoveProduct(p.ID);
                RefreshProductList();
                RefreshDropdowns();
                ClearProductInputs();
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                Product p = (Product)dgvProducts.SelectedRows[0].DataBoundItem;
                txtProdName.Text = p.Name;
                txtProdPrice.Text = p.Price.ToString();
                txtProdQty.Text = p.Quantity.ToString();
            }
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtSuppID.Text);
                string name = txtSuppName.Text;

                _suppliers.Add(new Supplier(id, name));
                RefreshSupplierList();
                txtSuppID.Clear();
                txtSuppName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding supplier. " + ex.Message);
            }
        }

        private void dgvSuppliers_SelectionChanged(object sender, EventArgs e)
        {
            RefreshSupplierProducts();
        }

        private void btnLinkProduct_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count > 0 && cmbProducts.SelectedItem != null)
            {
                Supplier selectedSupplier = (Supplier)dgvSuppliers.SelectedRows[0].DataBoundItem;
                Product selectedProduct = (Product)cmbProducts.SelectedItem;

                selectedSupplier.Addproduct(selectedProduct);
                RefreshSupplierProducts();
            }
            else
            {
                MessageBox.Show("Please select a supplier and a product to link.");
            }
        }

        private void ClearProductInputs()
        {
            txtProdName.Clear();
            txtProdPrice.Clear();
            txtProdQty.Clear();
        }
    }
}
