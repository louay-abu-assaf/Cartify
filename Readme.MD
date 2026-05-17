# Cartify - Complete E-Commerce Management System

**Cartify** is an enterprise-grade, full-stack e-commerce management system engineered using C# and the .NET ecosystem. The project is designed with a heavy focus on clean software architecture, high-performance data access, and system scalability, featuring a completely decoupled asynchronous microservice for handling background notifications.

---

## 🏗️ System Architecture

The system is split into two main independent components running under a **Monorepo** structure, ensuring strict separation of concerns (SoC):

1. **Cartify.Frontend (WinForms Client):** A robust desktop management dashboard utilizing Role-Based Access Control (RBAC) to provide distinct interfaces for Administrators and Customers.
2. **Cartify.Backend (Web API & Services):** A layered backend built on a strict **3-Tier Architecture** pattern:
   * **Presentation Layer (API):** Exposes clean RESTful endpoints to handle client requests.
   * **Business Logic Layer (BLL):** Enforces business workflows, validations, and state evaluations.
   * **Data Access Layer (DAL):** Manages raw database interactions utilizing highly-optimized **ADO.NET** and Stored Procedures for maximum performance control.

---

## 💡 Standout Feature: Asynchronous Notification Microservice

To guarantee high availability and prevent the user interface from freezing during heavy I/O operations, Cartify implements an asynchronous messaging pattern:
* When an order status updates (e.g., *Marked as Shipped*), the API inserts a task into a database-backed execution queue (`NotificationQueue`).
* An independent **Windows Worker Service** (`Cartify.Notification`) continuously polls the queue in the background.
* The service dispatches transactional emails using secure Gmail SMTP protocols completely out-of-process, updating the queue status upon success or failure. This ensures **fault tolerance** and resilient background processing.

---

## 🚀 Key Features

### 💻 Client Application (WinForms)
* **Secure Authentication:** Built-in "Remember Me" functionality utilizing secure local Registry credential state management.
* **Role-Based Dashboards:** Dynamically routes users to either an Admin Management Suite or a Customer Shopping Hub upon login.
* **Resilient UI UX:** Fully asynchronous UI operations using `async/await` to avoid UI locking during server roundtrips.

### ⚙️ Backend API & Background Service
* **Zero ORM Overhead:** Built completely using raw **ADO.NET** to bypass high-level ORM overhead, offering custom control over database execution plans.
* **Secure Credential Injection:** Utilizes **Dependency Injection (DI)** and environment variables to inject sensitive SMTP credentials at runtime, keeping the codebase clean and safe for public repositories.
* **Automated Failure Logging:** Implements comprehensive structured logging inside the Worker Service to track delivery status (`Success`, `Pending`, `Failed`).

---

## 🛠️ Tech Stack

* **Language:** C#
* **Frameworks:** .NET Ecosystem (.NET Core / .NET Framework 4.7.2)
* **Database:** Microsoft SQL Server
* **Data Access:** ADO.NET & Stored Procedures
* **Network & Protocols:** REST API, SMTP Client (SSL/TLS)
* **Architecture Patterns:** 3-Tier Architecture, Dependency Injection (DI), Background Hosted Services (Microservices pattern)

---

## 🔧 Setup & Installation

### 1. Prerequisites
* Visual Studio 2022 (with .NET Desktop & ASP.NET Development workloads).
* Microsoft SQL Server Management Studio (SSMS).

### 2. Environment Variables Configuration
For security reasons, SMTP credentials must not be hardcoded. Add the following **System Environment Variables** to your operating system:

| Variable Name | Description | Value Example |
| :--- | :--- | :--- |
| `SMTP_EMAIL` | The sender email address | `your.developer.email@gmail.com` |
| `SMTP_PASSWORD` | 16-character Google App Password | `xxxx xxxx xxxx xxxx` |

> *Note: Restart Visual Studio after adding environment variables so the application container can read them.*

### 3. Database Setup
1. Execute your database migration scripts or Stored Procedures inside your SQL Server instance.
2. Update the connection string inside the `appsettings.json` file of the API project.

### 4. Running the Project
To experience the full end-to-end decoupled workflow, configure Visual Studio to use **Multiple Startup Projects**:
1. Right-click the Solution -> **Properties** -> **Startup Project**.
2. Select **Multiple startup projects**.
3. Set both `Online Store API` (or your API project) and `Cartify.Notification` to **Start**.