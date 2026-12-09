int anio = 1900;
if (anio % 4 == 0 && (anio % 100 != 0 || anio % 400 == 0))
{
    Console.WriteLine($"El año {anio} es bisiesto");
}
else
{
    Console.WriteLine($"El año {anio} no es bisiesto");
}

