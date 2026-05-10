using System.Text;

// ── Paths ──────────────────────────────────────────────────────────────────
var currentDirectory  = Directory.GetCurrentDirectory();
var storesDirectory   = Path.Combine(currentDirectory, "stores");
var salesFiles        = FindFiles(storesDirectory);
var salesReportPath   = Path.Combine(currentDirectory, "sales_summary.txt");

// ── Run ────────────────────────────────────────────────────────────────────
var report = GenerateSalesSummary(salesFiles);
File.WriteAllText(salesReportPath, report);

Console.WriteLine("Sales summary written to: " + salesReportPath);
Console.WriteLine();
Console.Write(report);

// ── Helpers ────────────────────────────────────────────────────────────────

/// <summary>Recursively finds all sales.json files under <paramref name="folderName"/>.</summary>
IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*.json",
                                              SearchOption.AllDirectories);
    salesFiles.AddRange(foundFiles);

    return salesFiles;
}

/// <summary>
/// Part 2 – Reads every sales JSON file, totals the sales, and returns a
/// formatted summary report string.
/// </summary>
/// <param name="salesFiles">Paths returned by <see cref="FindFiles"/>.</param>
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
            // Strip brackets/whitespace and split on commas.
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
            // Skip unreadable files but note them
            fileTotals.Add(($"{Path.GetFileName(file)} (error: {ex.Message})", 0));
        }
    }

    // ── Build report ──────────────────────────────────────────────────────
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
