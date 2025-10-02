using Microsoft.EntityFrameworkCore;
using Phones;
using Phones.Models;

var connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=PhonesDb;Trusted_Connection=True;MultipleActiveResultSets=true"; //vs piedāvāja nerakstīt sertifikātu, un iedeva šādu variantu, citādi rakstīja Migration failed :(
var options = new DbContextOptionsBuilder<Context>()
    .UseSqlServer(connectionString)
    .Options;

using (var ctx = new Context(options))
{
    ctx.Database.Migrate();
}
while (true)
{
    Console.WriteLine("\n....MENU....");
    Console.WriteLine("1: Show allphones");
    Console.WriteLine("2: Add brand");
    Console.WriteLine("3: Add phone");
    Console.WriteLine("4: Show brands");
    Console.WriteLine("5: Add review");
    Console.WriteLine("0: Exit");
    Console.Write("Select 0-5: ");

    var key = Console.ReadLine();
    using var db = new Context(options);

    if (key == "1")
    {
        var phones = db.Phones.Include(p => p.Brand).Include(p => p.Reviews).ToList();
        foreach (var p in phones)
            Console.WriteLine($"Id={p.Id} Model={p.Model} Price={p.Price} Brand={p.Brand?.Name} Reviews={p.Reviews.Count}");
    }
    else if (key == "2")
    {
        Console.Write("Brand's name: ");
        var name = Console.ReadLine() ?? "";
        db.Brands.Add(new Brand { Name = name });
        db.SaveChanges();
        Console.WriteLine("Brand added!");
    }
    else if (key == "3")
    {
        var brands = db.Brands.ToList();
        if (!brands.Any())
        {
            Console.WriteLine("!please add a brand at first!");
            continue;
        }
        Console.Write("Phone's model: ");
        var model = Console.ReadLine() ?? "";
        Console.Write("Price: ");
        decimal.TryParse(Console.ReadLine(), out var price);

        Console.WriteLine("Brands:");
        foreach (var b in brands) Console.WriteLine($"{b.Id}: {b.Name}");
        Console.Write("Select BrandId: ");
        int.TryParse(Console.ReadLine(), out var bid);

        db.Phones.Add(new Phone { Model = model, Price = price, BrandId = bid });
        db.SaveChanges();
        Console.WriteLine("Phone added!");
    }
    else if (key == "4")
    {
        var brands = db.Brands.Include(b => b.Phones).ToList();
        foreach (var b in brands)
            Console.WriteLine($"Id={b.Id} {b.Name} (PHones count: {b.Phones.Count})");
    }
    else if (key == "5")
    {
        Console.Write("Write PhoneId: ");
        int.TryParse(Console.ReadLine(), out var pid);
        var phone = db.Phones.Find(pid);
        if (phone == null) { Console.WriteLine("phone is not found."); continue; }
        Console.Write("Your name: ");
        var author = Console.ReadLine() ?? "";
        Console.Write("Write revieww: ");
        var text = Console.ReadLine() ?? "";
        db.Reviews.Add(new Review { PhoneId = pid, Author = author, Text = text });
        db.SaveChanges();
        Console.WriteLine("Review added!");
    }
    else if (key == "0") break;
}