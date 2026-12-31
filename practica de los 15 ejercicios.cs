using System;

class Program
{
    static void Main()
    {
        // 1
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
        }

        // 2
        for (int i = 10; i >= 1; i--)
        {
            Console.WriteLine(i);
        }

        // 3
        for (int i = 2; i <= 50; i = i + 2)
        {
            Console.WriteLine(i);
        }

        // 4
        Console.Write("Dame un numero: ");
        int n = int.Parse(Console.ReadLine());
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(n * i);
        }

        // 5
        int suma = 0;
        for (int i = 1; i <= 100; i++)
        {
            suma = suma + i;
        }
        Console.WriteLine(suma);

        // 6
        Console.Write("Dame N: ");
        n = int.Parse(Console.ReadLine());
        suma = 0;
        for (int i = 1; i <= n; i++)
        {
            suma = suma + i;
        }
        Console.WriteLine(suma);

        // 7
        int mayor = 0;
        for (int i = 1; i <= 5; i++)
        {
            int num = int.Parse(Console.ReadLine());
            if (num > mayor)
            {
                mayor = num;
            }
        }
        Console.WriteLine(mayor);

        // 8
        Console.Write("Dame un numero: ");
        n = int.Parse(Console.ReadLine());
        int fact = 1;
        for (int i = 1; i <= n; i++)
        {
            fact = fact * i;
        }
        Console.WriteLine(fact);

        // 9
        int contador = 0;
        for (int i = 1; i <= 100; i++)
        {
            if (i % 3 == 0)
            {
                Console.WriteLine(i);
                contador = contador + 1;
            }
        }
        Console.WriteLine(contador);

        // 10
        suma = 0;
        contador = 0;
        for (int i = 1; i <= 10; i++)
        {
            float cal = float.Parse(Console.ReadLine());
            suma = suma + (int)cal;
            if (cal >= 6)
            {
                contador = contador + 1;
            }
        }
        Console.WriteLine(suma / 10);
        Console.WriteLine(contador);
        Console.WriteLine(10 - contador);

        // 11
        Console.Write("Dame base y exponente: ");
        int baseNum = int.Parse(Console.ReadLine());
        int exp = int.Parse(Console.ReadLine());
        int res = 1;
        for (int i = 1; i <= exp; i++)
        {
            res = res * baseNum;
        }
        Console.WriteLine(res);

        // 12
        Console.Write("Dame un numero: ");
        n = int.Parse(Console.ReadLine());
        for (int i = 1; i <= n; i++)
        {
            if (n % i == 0)
            {
                Console.WriteLine(i);
            }
        }

        // 13
        Console.Write("Dame un numero: ");
        n = int.Parse(Console.ReadLine());
        contador = 0;
        for (int i = 1; i <= n; i++)
        {
            if (n % i == 0)
            {
                contador = contador + 1;
            }
        }
        if (contador == 2)
        {
            Console.WriteLine("Es primo");
        }
        else
        {
            Console.WriteLine("No es primo");
        }

        // 14
        Console.Write("Cuantos terminos? ");
        n = int.Parse(Console.ReadLine());
        int a = 0, b = 1;
        for (int i = 1; i <= n; i++)
        {
            Console.WriteLine(a);
            int c = a + b;
            a = b;
            b = c;
        }

        // 15
        Console.Write("Dame N: ");
        n = int.Parse(Console.ReadLine());
        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
