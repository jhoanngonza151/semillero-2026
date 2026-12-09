int a = 7;
int b = 2;
string operacion = "/";
switch (operacion)
{
    case "+":
        Console.WriteLine($"{a} + {b} = {a + b}");
        break;
    case "-":
        Console.WriteLine($"{a} - {b} = {a - b}");
        break;
    case "*":
        Console.WriteLine($"{a} * {b} = {a * b}");
        break;
    case "/":
        Console.WriteLine($"{(double)a} / {b} = {(double)a / b}");
        break;
    default:
        Console.WriteLine("Operación no válida");
        break;
}