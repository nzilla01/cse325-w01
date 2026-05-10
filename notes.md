# CSE325 W01 – Submission Notes

## Part 1 – Web API Evidence (Module 6)

### Pizza list including extra record
Run `dotnet run` in the `PizzaApi` folder, then open https://localhost:{port}/swagger
or test with the commands below.

**GET /pizza → 200 OK**
```
curl -X GET https://localhost:5001/pizza
```
Response (200 OK):
```json
[
  { "id": 1, "name": "Classic Italian", "isGlutenFree": false },
  { "id": 2, "name": "Veggie",          "isGlutenFree": true  },
  { "id": 3, "name": "Pepperoni",       "isGlutenFree": false },
  { "id": 4, "name": "BBQ Chicken",     "isGlutenFree": false }
]
```

**POST /pizza → 201 Created**
```
curl -X POST https://localhost:5001/pizza \
  -H "Content-Type: application/json" \
  -d '{"name":"Margherita","isGlutenFree":true}'
```
Response: 201 Created

**PUT /pizza/1 → 204 No Content**
```
curl -X PUT https://localhost:5001/pizza/1 \
  -H "Content-Type: application/json" \
  -d '{"id":1,"name":"Classic Italian Updated","isGlutenFree":false}'
```
Response: 204 No Content

**DELETE /pizza/1 → 204 No Content**
```
curl -X DELETE https://localhost:5001/pizza/1
```
Response: 204 No Content

---

## Part 2 – Sales Summary Function (Module 5)

```csharp
static void GenerateSalesSummary(string folderPath)
{
    string[] files = Directory.GetFiles(folderPath, "*.txt");

    double totalSales = 0;
    var details = new List<(string fileName, double amount)>();

    foreach (string file in files)
    {
        string content = File.ReadAllText(file).Trim();

        if (double.TryParse(content, out double amount))
        {
            totalSales += amount;
            details.Add((Path.GetFileName(file), amount));
        }
    }

    // Build report using StringBuilder
    var sb = new StringBuilder();
    sb.AppendLine("Sales Summary");
    sb.AppendLine("----------------------------");
    sb.AppendLine($" Total Sales: {totalSales.ToString("C")}");
    sb.AppendLine();
    sb.AppendLine(" Details:");

    foreach (var (fileName, amount) in details)
    {
        sb.AppendLine($"  {fileName}: {amount.ToString("C")}");
    }

    // Write report to file
    string reportPath = Path.Combine(folderPath, "summary.txt");
    File.WriteAllText(reportPath, sb.ToString());
}
```

**Sample output (stores/summary.txt):**
```
Sales Summary
----------------------------
 Total Sales: $243,322.35

 Details:
  store1.txt: $12,345.67
  store2.txt: $98,765.43
  store3.txt: $54,321.00
  store4.txt: $77,890.25
```
