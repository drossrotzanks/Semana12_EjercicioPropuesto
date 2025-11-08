using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana12
{
    public class Libreria
    {
        string[] nomLibros = new string[0];
        double[] precios = new double[0];

        public void Registrar()
        {
            string nombre;
            Console.WriteLine();
            Console.Write("\nIngrese el nombre del libro: ");
            nombre = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(nombre))
            {
                Console.Write("\nEl nombre no puede estar vacio. Ingrese el nombre del libro: ");
                nombre = Console.ReadLine();
            }
            if (nomLibros.Contains(nombre))
            {
                Console.WriteLine("\nEl libro ya existe en la libreria.");
                return;
            }
            Array.Resize(ref nomLibros, nomLibros.Length + 1);
            nomLibros[nomLibros.Length - 1] = nombre;

            while (true)
            {
                Console.Write("\nIngrese el precio del libro: ");
                string precioInput = Console.ReadLine();
                if (double.TryParse(precioInput, out double precio) && precio >= 0 && precio <= 1000)
                {
                    Array.Resize(ref precios, precios.Length + 1);
                    precios[precios.Length - 1] = precio;
                    break;
                }
                else
                {
                    Console.WriteLine("\nPor favor ingrese un precio valido.");
                }
            }
            Console.WriteLine("\nSe ha registrado el libro correctamente.");
        }

        public void Mostrar()
        {
            Console.WriteLine();
            Console.Write("\tPOS\tLIBRO\t\tPRECIO\n");
            for (int i = 0; i < nomLibros.Length; i++)
            {
                Console.WriteLine($"\t{i + 1}\t{nomLibros[i]}\t{precios[i]}");
            }
        }

        public void Modificar()
        {
            string modi;
            Console.WriteLine();
            Console.Write("\nIngrese el nombre del libro a modificar: ");
            modi = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(modi))
            {
                Console.Write("\nEl nombre no puede estar vacio. Ingrese el nombre del libro a modificar: ");
                modi = Console.ReadLine();
            }
            for (int i = 0; i < nomLibros.Length; i++)
            {
                if (modi == nomLibros[i])
                {
                    Console.Write("\nIngrese el nuevo nombre del libro: ");
                    string nuevoNombre = Console.ReadLine();
                    while (string.IsNullOrWhiteSpace(nuevoNombre))
                    {
                        Console.Write("\nEl nombre no puede estar vacio. Ingrese el nombre del libro a modificar: ");
                        nuevoNombre = Console.ReadLine();
                    }
                    nomLibros[i] = nuevoNombre;
                    while (true)
                    {
                        Console.Write("\nIngrese el nuevo precio del libro: ");
                        string precioInput = Console.ReadLine();
                        if (double.TryParse(precioInput, out double nuevoPrecio) && nuevoPrecio >= 0 && nuevoPrecio <= 1000)
                        {
                            precios[i] = nuevoPrecio;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("\nPor favor ingrese un precio valido.");
                        }
                    }
                    Console.WriteLine("\nEl libro ha sido modificado correctamente.");
                    break;
                }
                else if (modi != nomLibros[i] && i == nomLibros.Length - 1)
                {
                    Console.WriteLine("\nEl libro no existe en la libreria.");
                    break;
                }
            }
        }

        public void Eliminar()
        {
            string elim;
            Console.Write("\nIngresar el libro a eliminar: ");
            elim = Console.ReadLine();
            for (int i = 0; i < nomLibros.Length; i++)
            {
                if (elim == nomLibros[i])
                {
                    for (int j = i; j < nomLibros.Length - 1; j++)
                    {
                        nomLibros[j] = nomLibros[j + 1];
                        precios[j] = precios[j + 1];
                    }
                    Array.Resize(ref nomLibros, nomLibros.Length - 1);
                    Array.Resize(ref precios, precios.Length - 1);
                    Console.WriteLine("\nEl libro ha sido eliminado correctamente.");
                    break;
                }
                else if (elim != nomLibros[i] && i == nomLibros.Length - 1)
                {
                    Console.WriteLine("\nEl libro no existe en la libreria.");
                    break;
                }
            }
        }
    }
}
