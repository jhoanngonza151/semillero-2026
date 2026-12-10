int numero = -4;
int factorial = numero;
if (numero == 0)
{
    Console.WriteLine($"El factorial de {numero} es 1");
    return;
}
if (numero < 0)
{
    Console.WriteLine($"El factorial de {numero} no existe");
    return;
}
for (int i = numero - 1; i >= 1; i--)
{
    factorial = factorial * i;
}
Console.WriteLine($"El factorial de {numero} es {factorial}");