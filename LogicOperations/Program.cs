Console.WriteLine("Enter the first number:");
if (!int.TryParse(Console.ReadLine(), out int a))
{
    Console.WriteLine("Error!");
    return;
}

Console.WriteLine("Enter the second number:");
if (!int.TryParse(Console.ReadLine(), out int b))
{
    Console.WriteLine("Error!");
    return;
}

Console.WriteLine("Enter operator (&, |, ^):");
string? input = Console.ReadLine();

switch (input)
{
    case "&":
        {
            int result = a & b;
            Console.WriteLine($"Decimal: {result}");
            Console.WriteLine($"Binary: {Convert.ToString(result, 2)}");
            Console.WriteLine($"Hex: {result:X}");
            break;
        }
    case "|":
        {
            int result = a | b;
            Console.WriteLine($"Decimal: {result}");
            Console.WriteLine($"Binary: {Convert.ToString(result, 2)}");
            Console.WriteLine($"Hex: {result:X}");
            break;
        }
    case "^":
        {
            int result = a ^ b;
            Console.WriteLine($"Decimal: {result}");
            Console.WriteLine($"Binary: {Convert.ToString(result, 2)}");
            Console.WriteLine($"Hex: {result:X}");
            break;
        }
    default:
        Console.WriteLine("Error! Invalid operator.");
        return;
}