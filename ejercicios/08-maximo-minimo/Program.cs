int[] numeros = { -5, -2, -9 };

int mayor = numeros[0];
int menor = numeros[0];

for (int i = 0; i < numeros.Length; i++)
{
    if (numeros[i] > mayor)
    {
        mayor = numeros[i];
    }

    if (numeros[i] < menor)
    {
        menor = numeros[i];
    }
}

Console.WriteLine($"El mayor es {mayor}");
Console.WriteLine($"El menor es {menor}");