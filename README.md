<div align="center">

# 💰 Expense Tracker

**A personal finance tracker web app for managing income, expenses, and spending habits — with an interactive analytics dashboard.**

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core%20MVC-512BD4?style=for-the-badge&logo=.net&logoColor=white)](https://learn.microsoft.com/en-us/aspnet/core/mvc/overview)
[![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=for-the-badge&logo=nuget&logoColor=white)](https://learn.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/en-us/sql-server)

[![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)](https://developer.mozilla.org/en-US/docs/Web/HTML)
[![CSS3](https://img.shields.io/badge/CSS3-1572B6?style=for-the-badge&logo=css3&logoColor=white)](https://developer.mozilla.org/en-US/docs/Web/CSS)
[![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&logo=javascript&logoColor=black)](https://developer.mozilla.org/en-US/docs/Web/JavaScript)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge&logo=chart.js&logoColor=white)](https://www.chartjs.org/)

[![License](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)
[![Status](https://img.shields.io/badge/status-active-success.svg?style=for-the-badge)](#)

</div>

---

## 📖 About

**Expense Tracker** is a full-stack web application built with **ASP.NET Core MVC** that helps users record, organize, and analyze their personal income and expenses. It follows the classic MVC + Entity Framework Core pattern with a SQL Server backend, and includes an interactive dashboard powered by **Chart.js** for at-a-glance financial insights.

This project was built as a personal/portfolio project to practice full-stack web development with the .NET ecosystem — from database design and CRUD operations to data visualization and UI/UX design.

---

## ✨ Features

- 🗂️ **Category Management** — create, edit, and delete custom income & expense categories, each with its own icon and type
- 💸 **Transaction Tracking** — full CRUD for transactions: date, category, amount, and notes
- 📊 **Interactive Dashboard**
  - Total income, total expense, and running balance (last 7 days)
  - Doughnut chart — expense breakdown by category
  - Line chart — daily income vs. expense trend
  - Recent transactions feed
- 🔍 **Search & Filter** — filter transactions by category, type (income/expense), or free-text search on notes
- 📤 **CSV Export** — export the currently filtered transaction list to a `.csv` file
- 🎨 **Custom-designed UI** — a distinct "ledger" visual theme (not a default Bootstrap template) with a warm paper palette, serif/monospace type pairing, and stamp-style income/expense badges
- ✅ **Form Validation** — client- and server-side validation via ASP.NET Core's built-in validation pipeline

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| **Language** | C# |
| **Framework** | ASP.NET Core MVC (.NET) |
| **ORM** | Entity Framework Core |
| **Database** | Microsoft SQL Server |
| **Frontend** | Razor Views (`.cshtml`), HTML5, CSS3, JavaScript |
| **UI Components** | Bootstrap, Bootstrap Icons |
| **Data Visualization** | Chart.js |
| **Fonts** | Fraunces, IBM Plex Sans, IBM Plex Mono (Google Fonts) |
| **IDE** | Visual Studio |
| **Version Control** | Git & GitHub |

---

## 🗄️ Data Model

The app is built around two core entities:

- **Category** — `CategoryId`, `Title`, `Icon`, `Type` (`Income` / `Expense`)
- **Transaction** — `TransactionId`, `CategoryId` (FK), `Amount`, `Date`, `Note`

Each `Transaction` belongs to a `Category`, and a category's `Type` determines whether its transactions count as income or expense throughout the dashboard and reports.

---

## 📁 Project Structure

```
Expense Tracker/
├── Controllers/
│   ├── HomeController.cs
│   ├── DashboardController.cs
│   ├── CategoryController.cs
│   └── TransactionController.cs
├── Models/
│   ├── Category.cs
│   ├── Transaction.cs
│   └── ApplicationDbContext.cs
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── Dashboard/
│   │   └── Index.cshtml
│   ├── Category/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   └── Transaction/
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       ├── Details.cshtml
│       └── Delete.cshtml
└── wwwroot/
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (8.0 or later)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express edition works fine) or LocalDB
- [Visual Studio 2022+](https://visualstudio.microsoft.com/) (recommended) or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/muktiprab/Expense-Tracker.git
   cd Expense-Tracker
   ```

2. **Configure the database connection**

   Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=ExpenseTrackerDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

3. **Apply Entity Framework migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. Open your browser at `https://localhost:{port}` to start using the app.

---

## 🗺️ Roadmap

- [ ] Budget limits per category with progress tracking
- [ ] Monthly / custom date-range reports
- [ ] Multi-user authentication & authorization
- [ ] Recurring transactions
- [ ] Dark mode toggle

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).

---

## 👤 Author

**Mukti Prabowo**

[![GitHub](https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/muktiprab)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://linkedin.com/in/muktiprabowo)
