## 🛒 Mini E-Commerce API

A simple backend API for managing products and placing orders with strong data integrity guarantees.

#### 📦 Tech Stack

- **.NET 8**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **MS SQL Server**
- **C#**
- **EF Core Concurrency Control (RowVersion)**
- **DTO-based API contracts**

#### ⚙️ Setup Instructions

1. **Clone the repository**

```bash
git clone <repo-url>
cd mini-ecommerce-api
```

2. **Configure Database**

Update `appsettings.json` with your SQL Server connection string:

```json
"ConnectionStrings": {
   "Default": "Server=(localdb)\\MSSQLLocalDb;Database=Shop; MultipleActiveResultSets=true"
}
```

3. **Apply Migrations**

```powershell
Update-Database
```

or via CLI:

```bash
dotnet ef database update
```

4. **Run the application**

```bash
dotnet run
```

The API will be available at:
```bash
# json
https://localhost:7289/api
```
or

```bash
# swagger UI
https://localhost:7289/swagger/index.html
```

#### ✅ Features

- Product CRUD (Create, Read, Update, Delete)
- Order placement with multiple items
- Stock validation before order creation
- Automatic stock deduction on successful orders
- Graceful failure when stock is insufficient
- Protection against overselling during concurrent requests
- Product restock

#### 🔐 Concurrency & Data Integrity

To prevent overselling:

- **Optimistic concurrency control is implemented using:**

```c#
[Timestamp]
public byte[] RowVersion { get; set; }
```

- EF Core throws DbUpdateConcurrencyException when concurrent updates collide

- Stock updates and order creation are executed within a single transaction

- Orders fail cleanly if concurrency or stock conflicts occur

- This ensures correctness even under heavy parallel requests.

#### 📐 Architecture & Design Choices

**DTOs (Data Transfer Object)**

- DTOs are used to:
  - Prevent over-posting
  - Separate domain models from API contracts
  - Control read/write shape of data

#### Services (Business Logic)

- Services handle:
  - Validation
  - Concurrency rules
  - Transactions
  - SaveChanges exception handling

- EF Core is accessed directly (no repository abstraction) to avoid overengineering

#### Result Pattern

- All service operations return a Result\<T>:
  - Encapsulates success/failure
  - Avoids exception-driven flow in controllers
  - Enables consistent API responses

#### 🧠 Assumptions

- Authentication and authorization are out of scope
- Orders are immutable after creation
- Focus is on correctness and clarity over premature optimization

#### 📝 Notes

- Asynchronous APIs are used throughout for scalability
- Each api endpoint is documented to provide clarity
- Default primary key (`int` type) is kept for simplicity
- The project is intentionally kept simple and readable for assessment purposes

#### 🚀 Final Thoughts

- This project focuses on **correctness, clarity, and real-world backend concerns:**
  - concurrency
  - data integrity
  - transactional safety
  - clean separation of concerns
