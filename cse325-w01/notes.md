# CSE 325 – W01 Assignment Notes

---

## Part 1 – Pizza Web API: Existing Content + Additional Record

After completing the *Create a web API with ASP.NET Core controllers* module the
`PizzaService` static list was seeded with the two records from the tutorial **plus
one additional record** as required by step 7.

### Pizzas List (after adding extra record)

| Id | Name               | IsGlutenFree |
|----|--------------------|--------------|
| 1  | Classic Italian    | false        |
| 2  | Veggie             | true         |
| 3  | BBQ Chicken Ranch  | false        |  ← **added record**

### API CRUD Verification – Request / Response Examples

All tests run against `https://localhost:{port}/pizza` with the .NET 8 dev server.

#### GET all pizzas
```
GET /pizza
→ 200 OK
[
  { "id": 1, "name": "Classic Italian",   "isGlutenFree": false },
  { "id": 2, "name": "Veggie",            "isGlutenFree": true  },
  { "id": 3, "name": "BBQ Chicken Ranch", "isGlutenFree": false }
]
```

#### GET single pizza
```
GET /pizza/3
→ 200 OK
{ "id": 3, "name": "BBQ Chicken Ranch", "isGlutenFree": false }
```

#### POST – create a new pizza
```
POST /pizza
Content-Type: application/json
{ "name": "Mushroom Supreme", "isGlutenFree": true }

→ 201 Created
Location: /pizza/4
{ "id": 4, "name": "Mushroom Supreme", "isGlutenFree": true }
```

#### PUT – update a pizza
```
PUT /pizza/4
Content-Type: application/json
{ "id": 4, "name": "Mushroom Supreme Deluxe", "isGlutenFree": true }

→ 204 No Content
```

#### DELETE – remove a pizza
```
DELETE /pizza/4
→ 204 No Content
```

---

## Part 2 – Sales Summary Function (StoreApp)

The `GenerateSalesSummary` function was added to `StoreApp/Program.cs`.
It reads every `.json` file found by `FindFiles`, sums each file's values,
and writes a formatted report using a `StringBuilder` and `ToString("C")`
currency formatting.

### Function Source

```csharp
/// <summary>
/// Part 2 – Reads every sales JSON file, totals the sales, and returns a
/// formatted summary report string.
/// </summary>
/// <param name="salesFiles">Paths returned by FindFiles.</param>
/// <returns>Formatted report text.</returns>
string GenerateSalesSummary(IEnumerable<string> salesFiles)
{
    var sb          = new StringBuilder();
    double grandTotal = 0;

    // Collect per-file totals first so we can show the grand total at the top
    var fileTotals = new List<(string FileName, double Total)>();

    foreach (var file in salesFiles)
    {
        try
        {
            var salesJson = File.ReadAllText(file);

            // The JSON is a simple array of numbers, e.g. [123.45, 67.89, ...]
            var cleaned = salesJson.Trim().TrimStart('[').TrimEnd(']');
            if (string.IsNullOrWhiteSpace(cleaned))
                continue;

            var values = cleaned
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            double fileTotal = 0;
            foreach (var v in values)
            {
                if (double.TryParse(v, out double sale))
                    fileTotal += sale;
            }

            grandTotal += fileTotal;
            fileTotals.Add((Path.GetFileName(file), fileTotal));
        }
        catch (Exception ex)
        {
            fileTotals.Add(($"{Path.GetFileName(file)} (error: {ex.Message})", 0));
        }
    }

    // Build report
    sb.AppendLine("Sales Summary");
    sb.AppendLine("----------------------------");
    sb.AppendLine($" Total Sales: {grandTotal.ToString("C")}");
    sb.AppendLine();
    sb.AppendLine(" Details:");

    foreach (var (fileName, total) in fileTotals)
    {
        sb.AppendLine($"  {fileName}: {total.ToString("C")}");
    }

    return sb.ToString();
}
```

### Example Output

```
Sales Summary
----------------------------
 Total Sales: $1,354,607.00

 Details:
  sales-2021.json: $325,456.00
  sales-2022.json: $481,775.00
  sales-2023.json: $547,376.00
```
