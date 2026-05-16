using Newtonsoft.Json; 
using System.Text;

var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");

var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir);   

var salesFiles = FindFiles(storesDirectory);

var salesTotal = CalculateSalesTotal(salesFiles);

File.AppendAllText(Path.Combine(salesTotalDir, "totals.txt"), $"{salesTotal}{Environment.NewLine}");

GenerateSalesSummary(salesFiles, salesTotal, salesTotalDir);

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        var extension = Path.GetExtension(file);
        if (extension == ".json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

double CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;
    
    // Loop over each file path in salesFiles
    foreach (var file in salesFiles)
    {      
        // Read the contents of the file
        string salesJson = File.ReadAllText(file);
    
        // Parse the contents as JSON
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
    
        // Add the amount found in the Total field to the salesTotal variable
        salesTotal += data?.Total ?? 0;
    }
    
    return salesTotal;
}

void GenerateSalesSummary(IEnumerable<string> salesFiles, double salesTotal, string outputDirectory)
{
    var salesSummary = new StringBuilder();
    salesSummary.AppendLine("Sales Summary");
    salesSummary.AppendLine("----------------------------");
    salesSummary.AppendLine();
    salesSummary.AppendLine($" Total Sales: {salesTotal.ToString("C")}");
    salesSummary.AppendLine();
    salesSummary.AppendLine(" Details:");

    foreach (var file in salesFiles)
    {
        List<string> singleFile = new List<string>();
        singleFile.Add(file);

        var singleFileSalesTotal = CalculateSalesTotal(singleFile);
        
        salesSummary.AppendLine($"  {Path.GetFileName(file)}: {singleFileSalesTotal.ToString("C")}");
    }

    File.AppendAllText(Path.Combine(outputDirectory, "sales_summary.txt"), $"{salesSummary.ToString()}");
}

record SalesData (double Total);