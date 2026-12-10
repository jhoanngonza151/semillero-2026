int[] numeros = { 10, 20, 25 };
double suma = 0;
double promedio = 0;
for (int i = 0; i < numeros.Length; i++)
{
    suma = suma + numeros[i];
}
promedio = suma / numeros.Length;
Console.WriteLine($"La suma es: {suma}");
Console.WriteLine($"El promedio es: {promedio:F2}");
