# Assignment 3 – DCIT 318 Programming II

This repository contains solutions to **Assignment 3** for DCIT 318 – Programming II.  
Each question is implemented as a separate **C# console application project** inside a single solution for modularity and ease of execution.

---

## 📂 Project Structure

```

Assignment3/
│  Assignment3.sln
│  README.md
│
├─ Question1/
│    Program.cs
│    Question1.csproj
│
├─ Question2/
│    Program.cs
│    Question2.csproj
│
├─ Question3/
│    Program.cs
│    Question3.csproj
│
├─ Question4/
│    Program.cs
│    Question4.csproj
│
└─ Question5/
Program.cs
Question5.csproj

````

---

## 📝 Questions Overview

### **Question 1 – Finance Management System**
Implements:
- Immutable transaction records
- Interface-based transaction processing
- Base and sealed account classes
- Transaction logging and application

### **Question 2 – Healthcare System**
Implements:
- Generic repository for patients and prescriptions
- Dictionary-based grouping by patient
- Retrieval and printing of prescriptions per patient

### **Question 3 – Warehouse Inventory Management**
Implements:
- Marker interface for inventory items
- Generics-based repository
- Custom exceptions for error handling
- Management of electronic and grocery items

### **Question 4 – School Grading System**
Implements:
- File input/output operations
- Custom exceptions for invalid data
- Grade assignment logic based on score ranges
- Report generation

### **Question 5 – Inventory Logging System**
Implements:
- Immutable records for inventory items
- Generic logging and persistence class
- File storage using JSON serialization
- Data retrieval and display

---

## ⚙️ Setup & Running

### **Prerequisites**
- [.NET 6 SDK or later](https://dotnet.microsoft.com/en-us/download/dotnet)

### **Cloning the Repository**
```bash
git clone https://github.com/KelvinLinnaeus/dcit318-assignment3-11028723
cd Assignment3
````

### **Running a Specific Question**

Each question is a standalone console project.
From the root folder:

```bash
dotnet run --project Question1
dotnet run --project Question2
dotnet run --project Question3
dotnet run --project Question4
dotnet run --project Question5
```

