Inventory Management System - C# Windows Forms
Overview

A Windows Forms desktop application for managing inventory products and suppliers. Built with C# and .NET 8.0 using object-oriented principles.
Features

    Product Management (Add, Update, Delete, View)

    Supplier Management (Add, Link Products)

    View Products by Supplier

    Real-time Data Refresh

    Input Validation

Project Structure
text

Inventory_Management_System/
??? MainForm.cs          # UI logic and event handlers
??? MainForm.Designer.cs # UI controls layout
??? Inventory.cs         # Product collection management
??? Product.cs           # Product entity class
??? Suppliers.cs         # Supplier entity class
??? Program.cs           # Application entry point
??? Inventory System.csproj

Classes
Product

    Properties: ID (auto-generated), Name, Price, Quantity

    ID Format: 2400 + counter (auto-increments)

    Validation: Price > 0, Quantity >= 0

    Methods: UpdateProduct()

Inventory

    Manages: List of Product objects

    Methods: AddProduct(), RemoveProduct(), SearchProduct(), UpdateProduct(), ViewAllProducts(), GetAllProducts()

Supplier

    Properties: supplierID, supplierName

    Contains: List of supplied Products

    Methods: Addproduct(), RemoveProduct(), SearchProduct(), viewsupplierproducts(), getsuppliedproducts()

UI Layout

    Tab 1 - Inventory: DataGridView, input fields (Name, Price, Quantity), Add/Update/Delete buttons

    Tab 2 - Suppliers: Supplier DataGridView, Supplier Products DataGridView, Add Supplier button, Link Product ComboBox

How to Run

    Open solution in Visual Studio

    Build project (requires .NET 8.0)

    Run (F5)

Sample Data

    Products: Laptop (50000, 5), Mouse (300, 20)

    Supplier: TechCorp (ID: 101) linked to Laptop

Key Features

    Automatic ID Generation (starts from 2401)

    Duplicate Prevention (no duplicate product IDs)

    Supplier-Product Linking

    Data Binding with auto-refresh

Dependencies

    .NET 8.0 Windows Forms

    System.Windows.Forms

Author

Omar Ibrahim Abdelaty (241005542)