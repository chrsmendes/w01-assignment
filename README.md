1. Evidence from the end of the module Create a web API with ASP.NET Core controllers showing the existing content, and your additional record.

```shell
christopher@mendes:~/byu/cse325/w01-assignment/ContosoPizza$ httprepl http://localhost:5066
(Disconnected)> connect http://localhost:5066
Using a base address of http://localhost:5066/
Using OpenAPI description at http://localhost:5066/swagger/v1/swagger.json
For detailed tool info, see https://aka.ms/http-repl-doc

http://localhost:5066/> s       
No matching command found
Execute 'help' to see available commands

http://localhost:5066/> ls
.                 []
Pizza             [GET|POST]
WeatherForecast   [GET]

http://localhost:5066/> cd Pizza
/Pizza    [GET|POST]

http://localhost:5066/Pizza> get
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Sat, 16 May 2026 18:50:03 GMT
Server: Kestrel
Transfer-Encoding: chunked

[
  {
    "id": 1,
    "name": "Classic Italian",
    "isGlutenFree": false
  },
  {
    "id": 2,
    "name": "Veggie",
    "isGlutenFree": true
  },
  {
    "id": 3,
    "name": "Pepperoni",
    "isGlutenFree": false
  }
]


http://localhost:5066/Pizza> post -c "{"name":"Hawaii", "isGlutenFree":false}"
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Date: Sat, 16 May 2026 18:51:00 GMT
Location: http://localhost:5066/Pizza/4
Server: Kestrel
Transfer-Encoding: chunked

{
  "id": 4,
  "name": "Hawaii",
  "isGlutenFree": false
}


http://localhost:5066/Pizza> get
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Sat, 16 May 2026 18:51:02 GMT
Server: Kestrel
Transfer-Encoding: chunked

[
  {
    "id": 1,
    "name": "Classic Italian",
    "isGlutenFree": false
  },
  {
    "id": 2,
    "name": "Veggie",
    "isGlutenFree": true
  },
  {
    "id": 3,
    "name": "Pepperoni",
    "isGlutenFree": false
  },
  {
    "id": 4,
    "name": "Hawaii",
    "isGlutenFree": false
  }
]


http://localhost:5066/Pizza> put 4 -c "{"id": 4, "name":"Hawaiian", "isGlutenFree":false}"
HTTP/1.1 204 No Content
Date: Sat, 16 May 2026 18:51:39 GMT
Server: Kestrel




http://localhost:5066/Pizza> get 4
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Sat, 16 May 2026 18:51:43 GMT
Server: Kestrel
Transfer-Encoding: chunked

{
  "id": 4,
  "name": "Hawaiian",
  "isGlutenFree": false
}


http://localhost:5066/Pizza> get
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Sat, 16 May 2026 18:51:45 GMT
Server: Kestrel
Transfer-Encoding: chunked

[
  {
    "id": 1,
    "name": "Classic Italian",
    "isGlutenFree": false
  },
  {
    "id": 2,
    "name": "Veggie",
    "isGlutenFree": true
  },
  {
    "id": 3,
    "name": "Pepperoni",
    "isGlutenFree": false
  },
  {
    "id": 4,
    "name": "Hawaiian",
    "isGlutenFree": false
  }
]


http://localhost:5066/Pizza> delete 4
HTTP/1.1 204 No Content
Date: Sat, 16 May 2026 18:51:52 GMT
Server: Kestrel




http://localhost:5066/Pizza> get
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Sat, 16 May 2026 18:51:54 GMT
Server: Kestrel
Transfer-Encoding: chunked

[
  {
    "id": 1,
    "name": "Classic Italian",
    "isGlutenFree": false
  },
  {
    "id": 2,
    "name": "Veggie",
    "isGlutenFree": true
  },
  {
    "id": 3,
    "name": "Pepperoni",
    "isGlutenFree": false
  }
]


http://localhost:5066/Pizza> 
```


2. A text copy of your working sales summary function for Part 2.

You can find this at mslearn-dotnet-files/Program.cs:

```c#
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
```