using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Semana12;

namespace Semana12_EjercicioPropuesto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libreria L = new Libreria();

            string[] opciones = {
            "REGISTRAR LIBRO",
            "MOSTRAR LIBROS",
            "MODIFICAR LIBRO",
            "ELIMINAR LIBRO",
            "SALIR"
        };
            string conti;
            int index = 0;
            ConsoleKey tecla;
            do
            {
                do
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("===== MENÚ PRINCIPAL =====\n");
                    Console.ResetColor();

                    for (int i = 0; i < opciones.Length; i++)
                    {
                        if (index == i)
                        {
                            Console.BackgroundColor = ConsoleColor.DarkCyan;
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.WriteLine($"> {opciones[i]}");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine($"  {opciones[i]}");
                        }
                    }

                    ConsoleKeyInfo info = Console.ReadKey();
                    tecla = info.Key;

                    if (tecla == ConsoleKey.UpArrow)
                    {
                        index--;
                        if (index < 0)
                        {
                            index = opciones.Length - 1;
                        }
                    }
                    else if (tecla == ConsoleKey.DownArrow)
                    {
                        index++;
                        if (index > opciones.Length - 1)
                        {
                            index = 0;
                        }
                    }
                } while (tecla != ConsoleKey.Enter);
                if (tecla == ConsoleKey.Enter)
                {
                    switch (index)
                    {
                        case 0:
                            L.Registrar();
                            break;
                        case 1:
                            L.Mostrar();
                            break;
                        case 2:
                            L.Mostrar();
                            L.Modificar();
                            break;
                        case 3:
                            L.Mostrar();
                            L.Eliminar();
                            break;
                        case 4:
                            Environment.Exit(0);
                            break;
                    }
                }
                while (true)
                {
                    Console.Write("\n¿Desea continuar en el menú? (s/n): ");
                    conti = Console.ReadLine().ToLower();
                    if (conti == "s" || conti == "n")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Entrada inválida. Por favor ingrese 's' para sí o 'n' para no.");
                    }
                }
            } while (conti == "s");
        }
    }
}
