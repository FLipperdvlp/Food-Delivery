# 🚴 Glovo-MVC — Food Delivery Management System

This is a **fullstack web application** built with **ASP.NET Core MVC** in C#.  
The project simulates a **food delivery system** similar to Glovo, where users can manage restaurants, dishes, and customer orders.

## 🚀 Features

- 🍔 **Restaurants Management** — add, edit, view, and delete restaurants  
- 🍲 **Dishes Management** — manage restaurant menus with prices and availability  
- 📦 **Orders System** — place, view, and track customer orders  
- 👥 **Users** — manage customer accounts and roles  
- 🔍 Filtering & searching for dishes and restaurants  
- ⚡ Automatic UI update after actions (MVC views refresh)

## 🛠 Tech Stack

### Backend
- ASP.NET Core MVC  
- C#  
- Entity Framework Core  
- LINQ  

### Frontend
- Razor Views (MVC)  
- Bootstrap / CSS  
- JavaScript  

## 📦 Installation

> 1. Download and extract the ZIP file of the project  
> 2. Open the solution file `Glovo_MVC.sln` in **Visual Studio 2022**  
> 3. Restore NuGet packages (automatic during build)  
> 4. Configure your SQL Server connection string in `appsettings.json`  
> 5. Apply migrations and create the database:  
>    ```bash
>    dotnet ef database update
>    ```  
> 6. Run the project with **F5** or the **Run** button in Visual Studio  

---

## 📂 Modules

### 🍔 Restaurants
- View all restaurants  
- Add new restaurants  
- Edit restaurant details  
- Delete restaurants  

### 🍲 Dishes
- View dishes linked to restaurants  
- Add new dishes (name, price, availability)  
- Edit and delete dishes  

### 📦 Orders
- Create new orders for users  
- Track order status  
- View order history  

### 👥 Users
- Register and manage users  
- Assign roles (admin, customer)  

---

## ✅ Requirements
- .NET 8 SDK  
- SQL Server 2022 (or LocalDB)  
- Visual Studio 2022 with ASP.NET Core development tools  

