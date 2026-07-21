namespace Inventory_Management_System
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabInventory = new System.Windows.Forms.TabPage();
            this.tabSuppliers = new System.Windows.Forms.TabPage();

            // Inventory Tab Controls
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblProdName = new System.Windows.Forms.Label();
            this.txtProdName = new System.Windows.Forms.TextBox();
            this.lblProdPrice = new System.Windows.Forms.Label();
            this.txtProdPrice = new System.Windows.Forms.TextBox();
            this.lblProdQty = new System.Windows.Forms.Label();
            this.txtProdQty = new System.Windows.Forms.TextBox();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnUpdateProduct = new System.Windows.Forms.Button();
            this.btnDeleteProduct = new System.Windows.Forms.Button();

            // Suppliers Tab Controls
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.lblSuppID = new System.Windows.Forms.Label();
            this.txtSuppID = new System.Windows.Forms.TextBox();
            this.lblSuppName = new System.Windows.Forms.Label();
            this.txtSuppName = new System.Windows.Forms.TextBox();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            
            this.cmbProducts = new System.Windows.Forms.ComboBox();
            this.lblLinkProduct = new System.Windows.Forms.Label();
            this.btnLinkProduct = new System.Windows.Forms.Button();
            this.dgvSupplierProducts = new System.Windows.Forms.DataGridView();

            this.tabControl1.SuspendLayout();
            this.tabInventory.SuspendLayout();
            this.tabSuppliers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplierProducts)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabInventory);
            this.tabControl1.Controls.Add(this.tabSuppliers);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(760, 437);
            this.tabControl1.TabIndex = 0;

            // tabInventory
            this.tabInventory.Controls.Add(this.btnDeleteProduct);
            this.tabInventory.Controls.Add(this.btnUpdateProduct);
            this.tabInventory.Controls.Add(this.btnAddProduct);
            this.tabInventory.Controls.Add(this.txtProdQty);
            this.tabInventory.Controls.Add(this.lblProdQty);
            this.tabInventory.Controls.Add(this.txtProdPrice);
            this.tabInventory.Controls.Add(this.lblProdPrice);
            this.tabInventory.Controls.Add(this.txtProdName);
            this.tabInventory.Controls.Add(this.lblProdName);
            this.tabInventory.Controls.Add(this.dgvProducts);
            this.tabInventory.Location = new System.Drawing.Point(4, 24);
            this.tabInventory.Name = "tabInventory";
            this.tabInventory.Padding = new System.Windows.Forms.Padding(3);
            this.tabInventory.Size = new System.Drawing.Size(752, 409);
            this.tabInventory.TabIndex = 0;
            this.tabInventory.Text = "Inventory Management";
            this.tabInventory.UseVisualStyleBackColor = true;

            // dgvProducts
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(15, 17);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowTemplate.Height = 25;
            this.dgvProducts.Size = new System.Drawing.Size(500, 370);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);

            // lblProdName
            this.lblProdName.AutoSize = true;
            this.lblProdName.Location = new System.Drawing.Point(530, 20);
            this.lblProdName.Name = "lblProdName";
            this.lblProdName.Text = "Name:";

            // txtProdName
            this.txtProdName.Location = new System.Drawing.Point(533, 38);
            this.txtProdName.Name = "txtProdName";
            this.txtProdName.Size = new System.Drawing.Size(200, 23);

            // lblProdPrice
            this.lblProdPrice.AutoSize = true;
            this.lblProdPrice.Location = new System.Drawing.Point(530, 70);
            this.lblProdPrice.Name = "lblProdPrice";
            this.lblProdPrice.Text = "Price:";

            // txtProdPrice
            this.txtProdPrice.Location = new System.Drawing.Point(533, 88);
            this.txtProdPrice.Name = "txtProdPrice";
            this.txtProdPrice.Size = new System.Drawing.Size(200, 23);

            // lblProdQty
            this.lblProdQty.AutoSize = true;
            this.lblProdQty.Location = new System.Drawing.Point(530, 120);
            this.lblProdQty.Name = "lblProdQty";
            this.lblProdQty.Text = "Quantity:";

            // txtProdQty
            this.txtProdQty.Location = new System.Drawing.Point(533, 138);
            this.txtProdQty.Name = "txtProdQty";
            this.txtProdQty.Size = new System.Drawing.Size(200, 23);

            // btnAddProduct
            this.btnAddProduct.Location = new System.Drawing.Point(533, 180);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(200, 30);
            this.btnAddProduct.Text = "Add Product";
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);

            // btnUpdateProduct
            this.btnUpdateProduct.Location = new System.Drawing.Point(533, 220);
            this.btnUpdateProduct.Name = "btnUpdateProduct";
            this.btnUpdateProduct.Size = new System.Drawing.Size(200, 30);
            this.btnUpdateProduct.Text = "Update Selected Product";
            this.btnUpdateProduct.Click += new System.EventHandler(this.btnUpdateProduct_Click);

            // btnDeleteProduct
            this.btnDeleteProduct.Location = new System.Drawing.Point(533, 260);
            this.btnDeleteProduct.Name = "btnDeleteProduct";
            this.btnDeleteProduct.Size = new System.Drawing.Size(200, 30);
            this.btnDeleteProduct.Text = "Remove Selected Product";
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);

            // tabSuppliers
            this.tabSuppliers.Controls.Add(this.dgvSupplierProducts);
            this.tabSuppliers.Controls.Add(this.btnLinkProduct);
            this.tabSuppliers.Controls.Add(this.lblLinkProduct);
            this.tabSuppliers.Controls.Add(this.cmbProducts);
            this.tabSuppliers.Controls.Add(this.btnAddSupplier);
            this.tabSuppliers.Controls.Add(this.txtSuppName);
            this.tabSuppliers.Controls.Add(this.lblSuppName);
            this.tabSuppliers.Controls.Add(this.txtSuppID);
            this.tabSuppliers.Controls.Add(this.lblSuppID);
            this.tabSuppliers.Controls.Add(this.dgvSuppliers);
            this.tabSuppliers.Location = new System.Drawing.Point(4, 24);
            this.tabSuppliers.Name = "tabSuppliers";
            this.tabSuppliers.Padding = new System.Windows.Forms.Padding(3);
            this.tabSuppliers.Size = new System.Drawing.Size(752, 409);
            this.tabSuppliers.TabIndex = 1;
            this.tabSuppliers.Text = "Supplier Management";
            this.tabSuppliers.UseVisualStyleBackColor = true;

            // dgvSuppliers
            this.dgvSuppliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuppliers.Location = new System.Drawing.Point(15, 17);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.RowTemplate.Height = 25;
            this.dgvSuppliers.Size = new System.Drawing.Size(350, 150);
            this.dgvSuppliers.TabIndex = 0;
            this.dgvSuppliers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuppliers.MultiSelect = false;
            this.dgvSuppliers.ReadOnly = true;
            this.dgvSuppliers.SelectionChanged += new System.EventHandler(this.dgvSuppliers_SelectionChanged);

            // lblSuppID
            this.lblSuppID.AutoSize = true;
            this.lblSuppID.Location = new System.Drawing.Point(380, 20);
            this.lblSuppID.Name = "lblSuppID";
            this.lblSuppID.Text = "Supplier ID:";

            // txtSuppID
            this.txtSuppID.Location = new System.Drawing.Point(383, 38);
            this.txtSuppID.Name = "txtSuppID";
            this.txtSuppID.Size = new System.Drawing.Size(200, 23);

            // lblSuppName
            this.lblSuppName.AutoSize = true;
            this.lblSuppName.Location = new System.Drawing.Point(380, 70);
            this.lblSuppName.Name = "lblSuppName";
            this.lblSuppName.Text = "Supplier Name:";

            // txtSuppName
            this.txtSuppName.Location = new System.Drawing.Point(383, 88);
            this.txtSuppName.Name = "txtSuppName";
            this.txtSuppName.Size = new System.Drawing.Size(200, 23);

            // btnAddSupplier
            this.btnAddSupplier.Location = new System.Drawing.Point(383, 137);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(200, 30);
            this.btnAddSupplier.Text = "Add Supplier";
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);

            // cmbProducts
            this.cmbProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProducts.FormattingEnabled = true;
            this.cmbProducts.Location = new System.Drawing.Point(383, 230);
            this.cmbProducts.Name = "cmbProducts";
            this.cmbProducts.Size = new System.Drawing.Size(200, 23);

            // lblLinkProduct
            this.lblLinkProduct.AutoSize = true;
            this.lblLinkProduct.Location = new System.Drawing.Point(380, 212);
            this.lblLinkProduct.Name = "lblLinkProduct";
            this.lblLinkProduct.Text = "Select Product to Link:";

            // btnLinkProduct
            this.btnLinkProduct.Location = new System.Drawing.Point(383, 270);
            this.btnLinkProduct.Name = "btnLinkProduct";
            this.btnLinkProduct.Size = new System.Drawing.Size(200, 30);
            this.btnLinkProduct.Text = "Link Product to Supplier";
            this.btnLinkProduct.Click += new System.EventHandler(this.btnLinkProduct_Click);

            // dgvSupplierProducts
            this.dgvSupplierProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSupplierProducts.Location = new System.Drawing.Point(15, 180);
            this.dgvSupplierProducts.Name = "dgvSupplierProducts";
            this.dgvSupplierProducts.RowTemplate.Height = 25;
            this.dgvSupplierProducts.Size = new System.Drawing.Size(350, 207);
            this.dgvSupplierProducts.TabIndex = 9;
            this.dgvSupplierProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSupplierProducts.MultiSelect = false;
            this.dgvSupplierProducts.ReadOnly = true;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.tabControl1);
            this.Name = "MainForm";
            this.Text = "Inventory System";
            this.tabControl1.ResumeLayout(false);
            this.tabInventory.ResumeLayout(false);
            this.tabInventory.PerformLayout();
            this.tabSuppliers.ResumeLayout(false);
            this.tabSuppliers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplierProducts)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabInventory;
        private System.Windows.Forms.TabPage tabSuppliers;
        
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblProdName;
        private System.Windows.Forms.TextBox txtProdName;
        private System.Windows.Forms.Label lblProdPrice;
        private System.Windows.Forms.TextBox txtProdPrice;
        private System.Windows.Forms.Label lblProdQty;
        private System.Windows.Forms.TextBox txtProdQty;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnUpdateProduct;
        private System.Windows.Forms.Button btnDeleteProduct;

        private System.Windows.Forms.DataGridView dgvSuppliers;
        private System.Windows.Forms.Label lblSuppID;
        private System.Windows.Forms.TextBox txtSuppID;
        private System.Windows.Forms.Label lblSuppName;
        private System.Windows.Forms.TextBox txtSuppName;
        private System.Windows.Forms.Button btnAddSupplier;
        
        private System.Windows.Forms.ComboBox cmbProducts;
        private System.Windows.Forms.Label lblLinkProduct;
        private System.Windows.Forms.Button btnLinkProduct;
        private System.Windows.Forms.DataGridView dgvSupplierProducts;
    }
}
