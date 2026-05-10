# CSE325 W01 – Build .NET Applications with C#

## Projects

| Folder      | Purpose                                           |
|-------------|---------------------------------------------------|
| `FilesApp/` | Module 5 – Files & Directories + Sales Summary    |
| `PizzaApi/` | Module 6 – ASP.NET Core Web API with Pizza CRUD   |

---

## How to Run

### FilesApp (Module 5)
```bash
cd FilesApp
dotnet run
```
Creates sample sales files in a `stores/` folder, then writes `stores/summary.txt`.

### PizzaApi (Module 6)
```bash
cd PizzaApi
dotnet run
```
Open the Swagger UI at `https://localhost:{port}/swagger` to test all endpoints.

---

## Submission Checklist
- [x] Module 5 – `GenerateSalesSummary()` function added to `FilesApp/Program.cs`
- [x] Module 6 – Extra Pizza record (BBQ Chicken) added to `PizzaService.cs`
- [x] GET, POST, PUT, DELETE documented in `notes.md`
- [x] Sales summary function + output documented in `notes.md`
