# double percentage = marks / total * 100;  // ❌ integer division → incorrect result



Console.Write("Marks: ");
int.TryParse(Console.ReadLine(), out int marks);

Console.Write("Total: ");
int.TryParse(Console.ReadLine(), out int total);

double percentage = (double)marks / total * 100;

Console.WriteLine("Percentage: " + percentage);
