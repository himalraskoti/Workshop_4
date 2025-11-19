Console.Write("Enter day: ");
string input = Console.ReadLine().ToLower();

if (input == "friday" || input == "saturday")
    Console.WriteLine("It is: Weekend");
else
    Console.WriteLine("It is: Weekday");

// Record
Book b1 = new Book("C# Guide", "John Doe", 999);
Book b2 = b1 with { title = "Advanced C#", price = 1299 };

Console.WriteLine(b1);

var (title, author, price) = b2;
Console.WriteLine($"Title: {title}, Author: {author}, Price: {price}");
