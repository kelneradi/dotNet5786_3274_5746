
# Cafe & Delivery Management System

A multi-layered desktop application for managing cafe orders, couriers, and real-time delivery operations, built with **C#**, **.NET 8.0**, and **WPF**.

## Overview
This end-to-end system streamlines the workflow between cafe operations and delivery logistics. It provides a structured interface for tracking orders, assigning couriers, and simulating concurrent delivery workflows, while maintaining strict separation of concerns between the user interface, business logic, and data storage.

## Key Features
* **Order & Courier Management:** Full CRUD operations for managing cafe orders, delivery personnel, and order statuses.
* **Asynchronous Multithreading:** Parallel execution engine for handling real-time background tasks and delivery simulations without blocking the UI thread.
* **Complex Data Querying:** Efficient filtering, sorting, and aggregation of orders and delivery metrics using **LINQ**.
* **Persistent Storage:** Structured local data persistence implemented with **XML DOM** for reliable reading and writing of system state.
* **Responsive UI:** Dynamic interface updates powered by WPF **Data Binding** and custom **Value Converters**.

## Architecture & Design Patterns
* **Multi-Layered Architecture:** Clean separation across the Presentation Layer (PL), Business Logic Layer (BL), and Data Access Layer (DAL).
* **MVVM (Model-View-ViewModel):** Decouples UI markup (XAML) from application logic for improved testability and maintainability.
* **Observer Pattern:** Enables reactive, event-driven synchronization between background data changes and the UI.

## Tech Stack
* **Language:** C#
* **Framework:** .NET 8.0, WPF & XAML
* **Data & Querying:** LINQ, XML DOM
* **Concurrency:** Asynchronous Programming & Multithreading
* **IDE:** Visual Studio

## Getting Started

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* Visual Studio 2022 (with the *.NET desktop development* workload)

### Installation & Running
1. Clone the repository:
   ```bash
   git clone [https://github.com/kelneradi/](https://github.com/kelneradi/)dotnet5786_3274_5746.git
