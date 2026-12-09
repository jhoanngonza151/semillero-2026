int a = 2;
int b = 7;
int c = 40;

if (a >= b && a >= c)
{
    Console.WriteLine($"El mayor es {a}");
}
else if (b >= a && b >= c)
{
    Console.WriteLine($"El mayor es {b}");
}
else
{
    Console.WriteLine($"El mayor es {c}");
}

