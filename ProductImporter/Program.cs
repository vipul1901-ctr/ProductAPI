using System.Net;
using System.Net.Http.Json;

var handler = new HttpClientHandler { ServerCertificateCustomValidationCallback = (m, c, ch, e) => true };
var client = new HttpClient(handler);
await Task.Delay(2000);

var rows = File.ReadAllLines("products.csv").Skip(1).ToList();
int ok = 0, fail = 0;
var errs = new List<string>();

for (int i = 0; i < rows.Count; i++)
{
    int r = i + 1;
    var p = rows[i].Split(',');

    if (!decimal.TryParse(p[2], out decimal price))
    { fail++; errs.Add($"  Row {r} - Invalid price"); continue; }

    if (!int.TryParse(p[3], out int stock))
    { fail++; errs.Add($"  Row {r} - Invalid stock value"); continue; }

    
    
    
    var res = await client.PostAsJsonAsync("https://localhost:7176/api/products",
        new { Name = p[0], Category = p[1], Price = price, Stock = stock });

    if (res.StatusCode == HttpStatusCode.Created) ok++;
    else if (res.StatusCode == HttpStatusCode.Conflict)
    { fail++; errs.Add($"  Row {r} - Duplicate name: {p[0]}"); }
    else
    { fail++; errs.Add($"  Row {r} - Price must be greater than 0"); }
}

Console.WriteLine($"Total rows : {rows.Count}");
Console.WriteLine($"Inserted   : {ok}");
Console.WriteLine($"Failed     : {fail}");
errs.ForEach(Console.WriteLine);
Console.ReadLine();