# Dynamic Portfolio Management System

A database-driven personal portfolio and blog platform where users can manage and showcase their professional profile — no technical knowledge required.

---

## Features

- Dynamic content management (about, biography, works, contact)
- Visual portfolio gallery with project cards
- Visitor contact form with message storage
- Admin panel to manage all content
- Clean n-tier architecture for maintainability and scalability
- Modular database design, open to future extensions

---

## Tech Stack

| Technology | Role |
|------------|------|
| **ASP.NET Web Forms** | Presentation layer |
| **C#** | Application language |
| **Entity Framework** | ORM / data access |
| **LINQ to SQL** | Data querying |
| **Microsoft SQL Server** | Database |
| **.NET Framework** | Core platform |

---

## Architecture

Built with an **N-Tier architecture**, separating concerns across four projects:

```
Solution
├── BlogSite          → Presentation (Web Forms, Admin Panel, Master Pages)
├── Entity.DTO        → Data Transfer Objects
├── Provider.Business → Business Logic (Abstract + Concrete Managers)
└── Provider.Data     → Data Access (Abstract + Concrete Repositories, EF Model)
```

---

## Database

The `blog` SQL Server database contains the following tables:

| Table | Description |
|-------|-------------|
| `GenelBilgi` | General info (name, title, contact) |
| `Hakkimda` | About me content |
| `BiEgitim` | Education history |
| `BilsDeneyim` | Work experience |
| `BiYetenek` | Skills and proficiency levels |
| `Calisma` | Portfolio works with images |
| `YapilanIs` | List of completed works |
| `GelenMesajlar` | Incoming visitor messages |

---

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/your-repo.git
   ```

2. Create a database named `blog` on your SQL Server instance.

3. Use `Provider.Data/Model/blog.dbml` to generate the tables.

4. Update the connection string in `Web.config` and `app.config` to match your SQL Server setup.

5. Open the solution in Visual Studio and run.

---

## Project Structure

```
BlogSite/
├── Admin/
│   ├── CalismaYonetimi.aspx
│   ├── DeneyimYonetimi.aspx
│   ├── EgitimYonetimi.aspx
│   ├── GelenMesajYonetimi.aspx
│   ├── YapilanIsYonetimi.aspx
│   └── YetenekYonetimi.aspx
├── css/
├── images/
├── js/
├── index.aspx
├── masteranasayfa.Master
└── Web.config
```

---

## Developer

**Sevgi Ünal**  
📧 sevi35unal03@gmail.com
