using System;

class Program
{
    static void Main()
    {
        char moneda = '$';
        Console.WriteLine("REPORTES DE LA TIENDITA");
        Console.WriteLine("1. Tabla de precios por cantidad");
        Console.WriteLine("2. Ventas de la semana");
        Console.WriteLine("3. Total de piezas en promocion");
        Console.WriteLine("4. Salir");
        Console.Write("Elige una opcion: ");
        int opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                Console.Write("Dame el precio unitario: ");
                double precio = double.Parse(Console.ReadLine());
                for (int i = 1; i <= 10; i++)
                {
                    double total = precio * i;
                    bool conDescuento = i >= 6;
                    if (conDescuento)
                    {
                        total = total * 0.9;
                    }
                    Console.Write(i + " pieza(s) = " + moneda + total);
                    if (conDescuento)
                    {
                        Console.Write(" (con descuento)");
                    }
                    Console.WriteLine();
                }
                break;

            case 2:
                double total2 = 0;
                double mayor = 0;
                int diaMayor = 0;
                int diasAltos = 0;
                for (int dia = 1; dia <= 7; dia++)
                {
                    Console.Write("Venta del dia " + dia + ": ");
                    double venta = double.Parse(Console.ReadLine());
                    total2 = total2 + venta;
                    bool esMayor = venta > mayor;
                    if (esMayor)
                    {
                        mayor = venta;
                        diaMayor = dia;
                    }
                    if (venta > 1000)
                    {
                        diasAltos = diasAltos + 1;
                    }
                }
                Console.WriteLine("Total: " + moneda + total2);
                Console.WriteLine("Promedio: " + moneda + total2 / 7);
                Console.WriteLine("Venta mas alta: " + moneda + mayor + " el dia " + diaMayor);
                Console.WriteLine("Dias con venta mayor a 1000: " + diasAltos);
                break;

            case 3:
                Console.Write("Cuantos dias dura la promocion? ");
                int n = int.Parse(Console.ReadLine());
                if (n < 1 || n > 20)
                {
                    Console.WriteLine("Cantidad invalida");
                }
                else
                {
                    int total3 = 0;
                    long producto = 1;
                    int pares = 0;
                    int impares = 0;
                    for (int dia = 1; dia <= n; dia++)
                    {
                        Console.WriteLine("Dia " + dia + ": se regalaron " + dia + " pieza(s)");
                        total3 = total3 + dia;
                        producto = producto * dia;
                        bool esPar = dia % 2 == 0;
                        char tipo = 'I';
                        if (esPar)
                        {
                            pares = pares + 1;
                            tipo = 'P';
                        }
                        else
                        {
                            impares = impares + 1;
                        }
                        Console.WriteLine("Tipo: " + tipo);
                    }
                    Console.WriteLine("Total de piezas regaladas: " + total3);
                    Console.WriteLine("Producto de los dias: " + producto);
                    Console.WriteLine("Dias pares: " + pares);
                    Console.WriteLine("Dias impares: " + impares);
                }
                break;

            case 4:
                Console.WriteLine("Gracias por usar los reportes de la tiendita");
                break;

            default:
                Console.WriteLine("Opcion no valida");
                break;
        }
    }
}
