using System.Text;

// ── Setup: create sample sales data files ──────────────────────────────
string salesFolder = Path.Combine(Directory.GetCurrentDirectory(), "stores");

if (!Directory.Exists(salesFolder))
    Directory.CreateDirectory(salesFolder);

// Write sample store sales files
File.WriteAllText(Path.Combine(salesFolder, "store1.txt"), "12345.67");
File.WriteAllText(Path.Combine(salesFolder, "store2.txt"), "98765.43");
File.WriteAllText(Path.Combine(salesFolder, "store3.txt"), "54321.00");
File.WriteAllText(Path.Combine(salesFolder, "store4.txt"), "77890.25");

Console.WriteLine("Sales files created.");

// ── Part 2: Generate the sales summary report ──────────────────────────
GenerateSalesSummary(salesFolder);

Console.WriteLine("Sales summary report written to stores/summary.txt");

// ── Function ───────────────────────────────────────────────────────────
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
