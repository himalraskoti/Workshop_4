

ParameterDemo p = new ParameterDemo();

    int n = 5;
    p.Increase(ref n);
Console.WriteLine("Increased Number: " + n);

p.GetFullName(out string fname);
Console.WriteLine("Full Name: " + fname);

Console.WriteLine("Sum: " + p.SumAll(1, 2, 3, 4, 5));

