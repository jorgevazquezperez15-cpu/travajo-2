using System;

class Program
{
    // Método para validar si un número es primo
    static bool EsPrimo(int numero)
    {
        if (numero <= 1)
            return false;

        for (int i = 2; i <= Math.Sqrt(numero); i++)
        {
            if (numero % i == 0)
                return false;
        }
        return true;
    }

    // Método para calcular factorial
    static long Factorial(int numero)
    {
        long resultado = 1;
        for (int i = 1; i <= numero; i++)
        {
            resultado *= i;
        }
        return resultado;
    }

    static void Main(string[] args)
    {
        Console.Write("Ingresa un número: ");
        int n = int.Parse(Console.ReadLine());

        // Validar si es primo
        if (EsPrimo(n))
            Console.WriteLine(n + " es un número PRIMO.");
        else
            Console.WriteLine(n + " NO es un número primo.");

        // Calcular factorial
        Console.WriteLine("El factorial de " + n + " es: " + Factorial(n));

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
