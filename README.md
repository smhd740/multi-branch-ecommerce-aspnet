# 🏢 Multi-Branch E-Commerce Management System

An enterprise-grade Web Application built with **ASP.NET (C#)** and **SQL Server** for managing multi-branch e-commerce operations, human resources, customers, inventory, and product distribution.

---

## ✨ System Modules & Features

* **🔐 Authentication & Role-Based Authorization:** Secure login with distinct operational permissions (Admin, Department Manager, Employee).
* **👥 Human Resources (HR) Module:** Complete employee CRUD, document/photo management, branch allocation, position management, and status updates.
* **🎯 Customer & Marketing Module:** Managing VIP/Regular clients, assigning marketing representatives, running promotional offers, and grid filtering.
* **🏬 Branch Management Module:** Branch profile setup, brochure downloads, branch-to-product mapping, and regional coverage.
* **📦 Warehouse & Inventory Module:** Multi-warehouse configuration, store linkage, and stock assignment.
* **🛒 Product Management:** Product cataloging, RESTful API integration, stored procedures, and warehouse-to-store distribution tracking.

---

## 🛠️ Tech Stack & Requirements

* **Backend Framework:** ASP.NET (C#)
* **Database:** SQL Server (`STORE_DB`)
* **Frontend:** HTML5, CSS3, JavaScript, jQuery, Bootstrap
* **Architecture:** RESTful APIs, Stored Procedures, Prepared Statements, Session Management

---

## 🚀 Getting Started

### Prerequisites
* Visual Studio with `.NET Development` workload installed
* Microsoft SQL Server & SQL Server Management Studio (SSMS)

### Database Setup
1. Open **SSMS** and restore or execute the database script to create `STORE_DB`.
2. Update the connection string in your configuration file to point to your local SQL Server instance.

### Running the Application
1. Open the solution file (`.sln`) in **Visual Studio**.
2. Build the solution (`Ctrl + Shift + B`).
3. Press `F5` or click **Start** to launch the application.