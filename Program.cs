using System;

class Program
{
    static void Main()
    {
        bool continuar = true;

        Console.WriteLine("=== CALCULADORA FINANCIERA ===");

        while (continuar)
        {
            Console.WriteLine("\nSeleccione una opción:");
            Console.WriteLine("1 - Calcular precio de venta");
            Console.WriteLine("2 - Calcular ganancia");
            Console.WriteLine("3 - Calcular margen (%)");
            Console.WriteLine("4 - Calcular IVA");
            Console.WriteLine("5 - Calcular punto de equilibrio");
            Console.WriteLine("0 - Salir");

            Console.Write("Opción: ");
            string opcion = Console.ReadLine();

            if (opcion == "0")
            {
                Console.WriteLine("Saliendo...");
                break;
            }

            switch (opcion)
            {
                case "1":
                    CalcularPrecioVenta();
                    break;

                case "2":
                    CalcularGanancia();
                    break;

                case "3":
                    CalcularMargen();
                    break;

                case "4":
                    CalcularIVA();
                    break;

                case "5":
                    CalcularPuntoEquilibrio();
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }

    static void CalcularPrecioVenta()
    {
        Console.Write("\nIngrese costo del producto: ");
        double costo = double.Parse(Console.ReadLine());

        Console.Write("Ingrese margen deseado (%): ");
        double margen = double.Parse(Console.ReadLine());

        double precioVenta = costo + (costo * margen / 100);

        Console.WriteLine("Precio de venta recomendado: $" + precioVenta);
    }

    static void CalcularGanancia()
    {
        Console.Write("\nIngrese precio de venta: ");
        double precioVenta = double.Parse(Console.ReadLine());

        Console.Write("Ingrese costo del producto: ");
        double costo = double.Parse(Console.ReadLine());

        double ganancia = precioVenta - costo;

        Console.WriteLine("Ganancia: $" + ganancia);
    }

    static void CalcularMargen()
    {
        Console.Write("\nIngrese precio de venta: ");
        double precioVenta = double.Parse(Console.ReadLine());

        Console.Write("Ingrese costo del producto: ");
        double costo = double.Parse(Console.ReadLine());

        if (precioVenta == 0)
        {
            Console.WriteLine("Error: el precio de venta no puede ser 0.");
            return;
        }

        double margen = ((precioVenta - costo) / precioVenta) * 100;

        Console.WriteLine("Margen: " + margen.ToString("0.00") + "%");
    }

    static void CalcularIVA()
    {
        Console.Write("\nIngrese precio base: ");
        double precio = double.Parse(Console.ReadLine());

        Console.Write("Ingrese IVA (%): ");
        double iva = double.Parse(Console.ReadLine());

        double total = precio + (precio * iva / 100);

        Console.WriteLine("Precio final con IVA: $" + total);
    }

    static void CalcularPuntoEquilibrio()
    {
        Console.Write("\nIngrese costos fijos: ");
        double costosFijos = double.Parse(Console.ReadLine());

        Console.Write("Ingrese precio de venta unitario: ");
        double precioVenta = double.Parse(Console.ReadLine());

        Console.Write("Ingrese costo variable unitario: ");
        double costoVariable = double.Parse(Console.ReadLine());

        double margenContribucion = precioVenta - costoVariable;

        if (margenContribucion <= 0)
        {
            Console.WriteLine("Error: el margen de contribución debe ser positivo.");
            return;
        }

        double puntoEquilibrio = costosFijos / margenContribucion;

        Console.WriteLine("Punto de equilibrio: " + puntoEquilibrio.ToString("0.00") + " unidades");
    }
}
