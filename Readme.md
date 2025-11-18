# Inventory Management System

A full-stack web application for managing products and categories with real-time inventory tracking.

## Project Overview

The Inventory Management System is a web application designed to help businesses manage their product inventory and categories efficiently. The system provides a clean interface for CRUD operations, real-time stock monitoring, and dashboard analytics. The application uses JSON file storage instead of a traditional database.

## Technologies Used

Backend:
- ASP.NET Core 7.0+
- C# 11
- JSON file storage

Frontend:
- React 18.2.0
- Vite 5.0.8
- React Router DOM 6.20.0
- Axios 1.6.2
- Tailwind CSS 3.4.1
- React Hot Toast 2.4.1
- Lucide React 0.294.0

## Prerequisites

Required Software:

1. .NET SDK 7.0 or later
   Download from: https://dotnet.microsoft.com/download
   Verify: dotnet --version

2. Node.js 18+ and npm
   Download from: https://nodejs.org/
   Verify: node --version and npm --version

3. Visual Studio Code
   Download from: https://code.visualstudio.com/

Required VS Code Extensions:

- C# Dev Kit (ms-dotnettools.csdevkit)
- C# (ms-dotnettools.csharp)
- ES7+ React/Redux/React-Native snippets (dsznajder.es7-react-js-snippets)
- Tailwind CSS IntelliSense (bradlc.vscode-tailwindcss)
- Prettier - Code formatter (esbenp.prettier-vscode)

## Setup Instructions

IMPORTANT: Do not use special characters (#, %, &, @, etc.) in your project folder path. Vite will not work with these characters.

Backend Setup:

1. Navigate to backend directory:
   cd D:\Mathu\backend\InventoryAPI

2. Restore packages:
   dotnet restore

3. Build project:
   dotnet build

4. Run application:
   dotnet run

5. Verify backend is running at: http://localhost:5000/api/categories

Frontend Setup:

1. Open new terminal (keep backend running)

2. Navigate to frontend directory:
   cd D:\Mathu\frontend

3. Install dependencies:
   npm install

4. Check Tailwind CSS version (must be 3.x):
   npm list tailwindcss

5. If version is 4.x, downgrade to 3.x:
   npm uninstall tailwindcss
   npm install -D tailwindcss@3.4.1 postcss@8.4.35 autoprefixer@10.4.17

6. Start development server:
   npm run dev

7. Open application at: http://localhost:3000

## How to Run the Application

You need TWO terminals running simultaneously.

Terminal 1 - Backend:
cd D:\Mathu\backend\InventoryAPI
dotnet run

Terminal 2 - Frontend:
cd D:\Mathu\frontend
npm run dev

Access Points:
- Main Application: http://localhost:3000
- Backend API: http://localhost:5000/api
- Products API: http://localhost:5000/api/products
- Categories API: http://localhost:5000/api/categories
- Dashboard API: http://localhost:5000/api/dashboard/summary

To stop: Press Ctrl+C in both terminals

## Features

Dashboard:
- Total products count
- Total categories count
- Low stock products alert (less than 5 units)
- Active products count
- Total inventory value

Product Management:
- View all products in sortable table
- Add new products with validation
- Edit existing products
- Delete products with confirmation
- Search by product name or code
- Filter by category
- Sort by name, price, or stock quantity
- Pagination (10 items per page)
- Status management (Active/Inactive)

Category Management:
- View all categories
- Add new categories
- Edit category details
- Delete categories (with protection if in use)

## API Endpoints

Base URL: http://localhost:5000/api

Products:
- GET /products - Get all products
- GET /products?search={term} - Search products
- GET /products?category={id} - Filter by category
- GET /products/{id} - Get product by ID
- POST /products - Create product
- PUT /products/{id} - Update product
- DELETE /products/{id} - Delete product

Categories:
- GET /categories - Get all categories
- GET /categories/{id} - Get category by ID
- POST /categories - Create category
- PUT /categories/{id} - Update category
- DELETE /categories/{id} - Delete category

Dashboard:
- GET /dashboard/summary - Get statistics

## Data Storage

Database Location: D:\Mathu\backend\InventoryAPI\data.json

The JSON file is automatically created when you first run the backend. It contains all products and categories. All changes are immediately saved to this file.

## Package Dependencies

Backend:
- Uses only built-in .NET libraries
- No additional NuGet packages required
- Requires .NET SDK 7.0 or later

Frontend (package.json):

Dependencies:
- react: ^18.2.0
- react-dom: ^18.2.0
- react-router-dom: ^6.20.0
- axios: ^1.6.2
- react-hot-toast: ^2.4.1
- lucide-react: ^0.294.0

Dev Dependencies:
- @vitejs/plugin-react: ^4.2.1
- autoprefixer: ^10.4.17
- postcss: ^8.4.35
- tailwindcss: ^3.4.1
- vite: ^5.0.8

IMPORTANT: Tailwind CSS must be version 3.x. Version 4.x will not work.

## Known Limitations

1. Path Name Restrictions
   Special characters in folder paths will cause Vite to fail. Use only alphanumeric characters, underscores, and hyphens.

2. Tailwind CSS Version
   Must use version 3.4.1. Version 4.x has breaking changes.

3. JSON File Storage Limitations
   Not suitable for high-concurrency scenarios or production use with large datasets.

5. Basic Validation
    Limited business rule validation.

## Troubleshooting

Backend Won't Start:
cd D:\Mathu\backend\InventoryAPI
dotnet clean
Remove-Item -Recurse -Force bin
Remove-Item -Recurse -Force obj
dotnet restore
dotnet build
dotnet run

Frontend Module Errors:
cd D:\Mathu\frontend
Remove-Item -Recurse -Force node_modules
Remove-Item -Force package-lock.json
npm install
npm run dev

Tailwind CSS Not Working:
npm uninstall tailwindcss
npm install -D tailwindcss@3.4.1 postcss@8.4.35 autoprefixer@10.4.17
npm run dev

Port Already in Use (Windows):
netstat -ano | findstr :5000
taskkill /PID {process_id} /F
netstat -ano | findstr :3000
taskkill /PID {process_id} /F

Port Already in Use (Mac/Linux):
lsof -ti:5000 | xargs kill -9
lsof -ti:3000 | xargs kill -9