using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Grupal_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int producto, tamano, metodoPago;
            string nombreProducto;
            double precio, descuento, incremento, total;

            // Inicialización de variables
            producto = 0;
            tamano = 0;
            metodoPago = 0;
            precio = 0;
            descuento = 0;
            incremento = 0;
            total = 0;
            nombreProducto = "";

            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("----   SISTEMA DE COBRO - TIENDA DE JUGOS   ----");
            Console.WriteLine("----------------------------------------------\n");

            Console.WriteLine("Productos disponibles:");
            Console.WriteLine("[1] Jugo de Naranja");
            Console.WriteLine("[2] Jugo de Fresas");
            Console.WriteLine("[3] Jugo de Lúcuma");
            Console.WriteLine("[4] Jugo de Papaya");
            Console.WriteLine("[5] Jugo Surtido");
            Console.WriteLine("[6] Jugo de Piña");

            Console.Write("\nIngrese el número del producto (1-6): ");
            producto = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el tamaño: [1] Large  [2] Medium  [3] Small : ");
            tamano = int.Parse(Console.ReadLine());

            switch (producto)
            {
                case 1:
                    nombreProducto = "Jugo de Naranja";
                    switch (tamano)
                    {
                        case 1: precio = 15.50; break;
                        case 2: precio = 12.00; break;
                        case 3: precio = 10.50; break;
                        default: Console.WriteLine("---- Tamaño no válido ----"); break;
                    }
                    break;

                case 2:
                    nombreProducto = "Jugo de Fresas";
                    switch (tamano)
                    {
                        case 1: precio = 17.00; break;
                        case 2: precio = 13.70; break;
                        case 3: precio = 11.50; break;
                        default: Console.WriteLine("---- Tamaño no válido ----"); break;
                    }
                    break;

                case 3:
                    nombreProducto = "Jugo de Lúcuma";
                    switch (tamano)
                    {
                        case 1: precio = 14.20; break;
                        case 2: precio = 11.50; break;
                        case 3: precio = 9.70; break;
                        default: Console.WriteLine("---- Tamaño no válido ----"); break;
                    }
                    break;

                case 4:
                    nombreProducto = "Jugo de Papaya";
                    switch (tamano)
                    {
                        case 1: precio = 10.70; break;
                        case 2: precio = 8.50; break;
                        case 3: precio = 6.50; break;
                        default: Console.WriteLine("---- Tamaño no válido ----"); break;
                    }
                    break;

                case 5:
                    nombreProducto = "Jugo Surtido";
                    switch (tamano)
                    {
                        case 1: precio = 20.00; break;
                        case 2: precio = 17.00; break;
                        case 3: precio = 15.00; break;
                        default: Console.WriteLine("---- Tamaño no válido ----"); break;
                    }
                    break;

                case 6:
                    nombreProducto = "Jugo de Piña";
                    switch (tamano)
                    {
                        case 1: precio = 11.50; break;
                        case 2: precio = 9.40; break;
                        case 3: precio = 7.20; break;
                        default: Console.WriteLine("---- Tamaño no válido ----"); break;
                    }
                    break;

                default:
                    Console.WriteLine("---- Producto no válido ----");
                    break;
            }

            // Preguntar por el método de pago
            Console.WriteLine("\nMétodo de pago:");
            Console.WriteLine("[1] Efectivo (10% de descuento)");
            Console.WriteLine("[2] Electrónico (5% de recargo)");
            Console.Write("Ingrese el método de pago: ");
            metodoPago = int.Parse(Console.ReadLine());

            if (metodoPago == 1)
            {
                descuento = precio * 0.10;
                total = precio - descuento;
            }
            else if (metodoPago == 2)
            {
                incremento = precio * 0.05;
                total = precio + incremento;
            }
            else
            {
                Console.WriteLine("---- Método de pago no válido ----");
            }

            // Mostrar resultados
            Console.WriteLine("\n-------------- BOLETA --------------");
            Console.WriteLine("Producto: " + nombreProducto);
            Console.WriteLine("Precio base: S/ " + precio);
            Console.WriteLine("Descuento aplicado: S/ " + descuento);
            Console.WriteLine("Incremento aplicado: S/ " + incremento);
            Console.WriteLine("TOTAL A PAGAR: S/ " + total);
            Console.WriteLine("------------------------------------");
            Console.WriteLine("Gracias por su compra en la Tienda de Jugos!");
        }
    }
}