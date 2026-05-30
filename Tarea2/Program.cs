//Tarea 2
//Anthony Vargas
//Fecha: 1/07/2026

using System;

class Program
{
    static void Main()
    {
        string continuar = "S";

        // Contadores y acumuladores por localidad
        int entradasSol = 0, entradasSombra = 0, entradasPreferencial = 0;
        double dineroSol = 0, dineroSombra = 0, dineroPreferencial = 0;

        while (continuar.ToUpper() == "S")
        {
            // Entrada de datos
            Console.Write("Número de factura: ");
            string factura = Console.ReadLine();

            Console.Write("Cédula: ");
            string cedula = Console.ReadLine();

            Console.Write("Nombre comprador: ");
            string nombre = Console.ReadLine();

            Console.Write("Localidad (1-Sol Norte/Sur, 2-Sombra Este/Oeste, 3-Preferencial): ");
            int localidad = int.Parse(Console.ReadLine());

            Console.Write("Cantidad de entradas (máximo 4): ");
            int cantidad = int.Parse(Console.ReadLine());

            if (cantidad < 1 || cantidad > 4)
            {
                Console.WriteLine("Error: solo puede comprar entre 1 y 4 entradas.");
                continue; // vuelve al inicio del ciclo
            }

            // Procesar precio y nombre de localidad
            double precioEntrada = 0;
            string nombreLocalidad = "";

            if (localidad == 1)
            {
                precioEntrada = 10500;
                nombreLocalidad = "Sol Norte/Sur";
            }
            else if (localidad == 2)
            {
                precioEntrada = 20500;
                nombreLocalidad = "Sombra Este/Oeste";
            }
            else if (localidad == 3)
            {
                precioEntrada = 25500;
                nombreLocalidad = "Preferencial";
            }
            else
            {
                Console.WriteLine("Localidad inválida.");
                continue;
            }

            // Cálculos
            double subtotal = cantidad * precioEntrada;
            double cargos = cantidad * 1000;
            double total = subtotal + cargos;

            // Actualizar estadísticas
            if (localidad == 1)
            {
                entradasSol += cantidad;
                dineroSol += subtotal;
            }
            else if (localidad == 2)
            {
                entradasSombra += cantidad;
                dineroSombra += subtotal;
            }
            else if (localidad == 3)
            {
                entradasPreferencial += cantidad;
                dineroPreferencial += subtotal;
            }

            // Mostrar resultados de la venta
            Console.WriteLine("\n--- Detalle de la Venta ---");
            Console.WriteLine("Factura: " + factura);
            Console.WriteLine("Cédula: " + cedula);
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Localidad: " + nombreLocalidad);
            Console.WriteLine("Cantidad de Entradas: " + cantidad);
            Console.WriteLine("Subtotal: " + subtotal);
            Console.WriteLine("Cargos por Servicios: " + cargos);
            Console.WriteLine("Total a Pagar: " + total);

            // Preguntar si desea continuar
            Console.Write("\n¿Desea ingresar otra venta? (S/N): ");
            continuar = Console.ReadLine();
            Console.WriteLine();
        }

        // Estadísticas finales
        Console.WriteLine("\n=== Estadísticas Finales ===");
        Console.WriteLine("Cantidad Entradas Sol Norte/Sur: " + entradasSol);
        Console.WriteLine("Acumulado Dinero Sol Norte/Sur: " + dineroSol);
        Console.WriteLine("Cantidad Entradas Sombra Este/Oeste: " + entradasSombra);
        Console.WriteLine("Acumulado Dinero Sombra Este/Oeste: " + dineroSombra);
        Console.WriteLine("Cantidad Entradas Preferencial: " + entradasPreferencial);
        Console.WriteLine("Acumulado Dinero Preferencial: " + dineroPreferencial);
    }
}
