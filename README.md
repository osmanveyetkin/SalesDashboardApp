# Apple Sales Analytics Dashboard

A modern Windows Forms application for analyzing Apple product sales. This dashboard presents sales data by categories, quarters, and products, helping businesses make informed decisions.

![Dashboard Design](Design.png)

---

## Features

### Summary Cards
- **Total Sales**: Total revenue based on filters
- **Total Profit**: Net profit amount
- **Total Orders**: Number of sales transactions
- **Total Products Sold**: Quantity of products sold

### Charts
- **Quarterly Sales/Profit Chart**: Sales and profit comparison by year and quarter (Column chart)
- **Category Distribution**: Sales distribution by Apple product categories (Doughnut chart)

### Top Performance
- **Top 5 Products List**: Best-selling 5 products with detailed table
- **Best Quarter Indicator**: Automatically detects the most profitable quarter

### Dynamic Filtering
- **Year Filter**: 2024, 2025, or all years
- **Quarter Filter**: Q1, Q2, Q3, Q4, or all
- **Category Filter**: iPhone, MacBook, iPad, iMac, Apple Watch, AirPods, Accessories

---

## Technologies

| Technology | Description |
|------------|-------------|
| C# .NET Framework 4.8.1 | Main development platform |
| Windows Forms | Desktop UI framework |
| Microsoft SQL Server | Database (SQL Express) |
| System.Windows.Forms.DataVisualization | Charting library |

---

## Installation

### Prerequisites

- Visual Studio 2019 or later
- .NET Framework 4.8.1
- Microsoft SQL Server (Express or higher)
- SQL Server Management Studio (SSMS) - recommended

### Step 1: Database Setup

**Quick Setup**: Create the database in one step with the `AppleSalesDB_Setup.sql` file.

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance (default: `.\SQLEXPRESS`)
3. Open a new query window
4. Copy and paste the contents of `AppleSalesDB_Setup.sql`
5. Press **Execute (F5)**

The script automatically:
- Creates AppleSalesDB database
- Creates Kategoriler, Urunler, Satislar tables
- Adds 7 Apple categories
- Adds 46 different Apple products
- Generates 1000 random sales records (2024-2025)
- Runs verification queries to check setup

> **Note**: The sales data used in this project is entirely randomly generated demo data and does not reflect actual Apple sales figures. This application is for educational and demonstration purposes only.

### Step 2: Connection Configuration

Edit the connection string in `App.config` according to your environment:

```xml
<connectionStrings>
    <add name="AppleSalesDB" 
         connectionString="Server=.\SQLEXPRESS;Database=AppleSalesDB;Integrated Security=True;" 
         providerName="System.Data.SqlClient"/>
</connectionStrings>
```

Update the `Server=` part if you're using a different SQL Server instance.

### Step 3: Run the Project

1. Open `SalesDashboard.sln` with Visual Studio
2. Build > Build Solution (Ctrl+Shift+B)
3. Debug > Start Debugging (F5)

---

## Project Structure

```
SalesDashboard/
├── AppleSalesDB_Setup.sql    # Database setup script
├── Design.png                 # Dashboard design image
├── SalesDashboard.sln        # Solution file
└── SalesDashboard/
    ├── Form1.cs              # Main form logic
    ├── Form1.Designer.cs     # Form design code
    ├── Program.cs            # Application entry point
    ├── App.config            # Configuration file
    └── Properties/           # Assembly information
```

---

## Database Schema

### Tables

| Table | Description |
|-------|-------------|
| Kategoriler | Product categories (iPhone, MacBook, iPad, etc.) |
| Urunler | Products with cost and price information |
| Satislar | Sales records with quantity, price, and date |

### Categories

| ID | Category | Product Count |
|----|----------|---------------|
| 1 | iPhone | 11 |
| 2 | MacBook | 6 |
| 3 | iPad | 6 |
| 4 | iMac | 7 |
| 5 | Apple Watch | 6 |
| 6 | AirPods | 4 |
| 7 | Accessories | 6 |

---

## Design

The dashboard uses a dark theme inspired by Apple's modern design language:

- **Background**: Dark gray tones (#282828)
- **Accent Colors**: Apple blue (#007AFF), Green (#34C759)
- **Chart Colors**: Apple's characteristic color palette

---

## License

This project is licensed under the MIT License.

---

## Developer

**Osman Yetkin**
