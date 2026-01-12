# Dependency Injection Basics -- ASP.NET Core

This project is a didactic and practical demonstration of Dependency
Injection (DI) in ASP.NET Core.

It was created to clearly show: - What Dependency Injection is - Why it
exists - What problems it solves - The difference between code with and
without DI

The repository intentionally contains two branches, each representing a
different design approach.

------------------------------------------------------------------------

## 🎯 Project Goal

The main goal of this project is to demonstrate decoupling through
Dependency Injection, focusing on design principles rather than
framework-specific features.

This project is useful for: - Developers learning ASP.NET Core -
Understanding DI fundamentals - Interview preparation - Clean
architecture foundations

------------------------------------------------------------------------

## 🌿 Branches Overview

### 🔹 main --- With Dependency Injection (Correct Design)

This branch contains the recommended and correct implementation using
Dependency Injection.

Key characteristics: - Controllers depend on abstractions (interfaces),
not concrete classes - Dependencies are injected via constructor - The
DI container is responsible for object creation - Easy to maintain,
test, and extend

Example:

###csharp public OrderController(IEmailService emailService) {
\_emailService = emailService; }

------------------------------------------------------------------------

### 🔹 no-di --- Without Dependency Injection (Didactic Example)

This branch intentionally shows a bad practice: creating dependencies
directly inside the controller.

Key characteristics: - Strong coupling - Harder to test - Harder to
replace implementations - Violates the Single Responsibility Principle

Example:

###csharp var emailService = new EmailService(); // ❌ tight coupling
emailService.Send("Order created");

⚠️ This branch exists only for learning purposes.

------------------------------------------------------------------------

## 🧠 What This Project Demonstrates

-   Dependency Injection vs tight coupling
-   Inversion of Control (IoC)
-   Why interfaces are important
-   How the DI container works
-   How design choices impact testability and maintenance

------------------------------------------------------------------------

## 🚀 How to Run the Project

### Prerequisites

-   .NET 7 or .NET 8 SDK
-   Visual Studio Code or Visual Studio

### Run the application

dotnet run

Open Swagger in the browser:

https://localhost:{port}/swagger

------------------------------------------------------------------------

## 🔍 Testing the Endpoint

Available endpoint:

POST /api/orders

Response:

Order created

------------------------------------------------------------------------

## 🧩 Why Two Branches?

Instead of leaving commented code or duplicated controllers, this
project uses Git branches to clearly separate:

-   The problem (no-di)
-   The solution (main)

This approach keeps the main branch clean while preserving the learning
context.

------------------------------------------------------------------------

## 📌 Key Takeaway

Dependency Injection is not about avoiding the use of `new`. It is about
reducing coupling and improving software design.

------------------------------------------------------------------------

## 📎 Notes

-   The `.gitignore` is correctly configured to exclude build artifacts
-   The repository history is intentionally clean
-   This project complements studies on service lifetimes (Singleton,
    Scoped, Transient)

------------------------------------------------------------------------

## 👤 Author

Created as a learning and reference project focused on Dependency
Injection fundamentals in ASP.NET Core.
