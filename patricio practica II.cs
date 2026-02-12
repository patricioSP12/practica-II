using System;
using System.Collections.Generic;

namespace UnidadII_Actividad1
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantidadPersonas;
            string input;

            // Lista para almacenar nombres y edades
            List<string> nombres = new List<string>();
            List<int> edades = new List<int>();

            // =========================
            // VALIDACIÓN DE CANTIDAD
            // =========================
            while (true)
            {
                Console.Write("Ingrese la cantidad de personas a registrar: ");
                input = Console.ReadLine();

                if (int.TryParse(input, out cantidadPersonas) && cantidadPersonas >= 1)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("⚠ Error: Debe ingresar un número entero mayor o igual a 1.\n");
                }
            }

            // =========================
            // REGISTRO DE PERSONAS
            // =========================
            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.WriteLine($"\nPersona #{i + 1}");

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();
                nombres.Add(nombre);

                int edad;

                while (true)
                {
                    Console.Write("Edad: ");
                    input = Console.ReadLine();

                    if (int.TryParse(input, out edad) && edad >= 0)
                    {
                        edades.Add(edad);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("⚠ Error: Ingrese una edad válida (número entero mayor o igual a 0).");
                    }
                }
            }

            Console.WriteLine("\n===================================");

            // =========================
            // CASO ESPECIAL: 1 PERSONA
            // =========================
            if (cantidadPersonas == 1)
            {
                Console.WriteLine("\nRegistro Individual:");
                Console.WriteLine($"Nombre: {nombres[0]}");
                Console.WriteLine($"Edad: {edades[0]}");

                if (edades[0] >= 18)
                {
                    Console.WriteLine("Es MAYOR de edad.");
                }
                else
                {
                    Console.WriteLine("Es MENOR de edad.");
                }
            }
            else
            {
                // =========================
                // LISTA GENERAL
                // =========================
                Console.WriteLine("\nLista General de Personas:");
                for (int i = 0; i < nombres.Count; i++)
                {
                    Console.WriteLine($"- {nombres[i]} ({edades[i]} años)");
                }

                // =========================
                // CLASIFICACIÓN
                // =========================
                List<string> mayores = new List<string>();
                List<string> menores = new List<string>();

                for (int i = 0; i < nombres.Count; i++)
                {
                    if (edades[i] >= 18)
                    {
                        mayores.Add($"{nombres[i]} ({edades[i]} años)");
                    }
                    else
                    {
                        menores.Add($"{nombres[i]} ({edades[i]} años)");
                    }
                }

                // =========================
                // MOSTRAR LISTAS (solo si tienen datos)
                // =========================
                if (mayores.Count > 0)
                {
                    Console.WriteLine("\nPersonas MAYORES de edad:");
                    foreach (var persona in mayores)
                    {
                        Console.WriteLine("- " + persona);
                    }
                }

                if (menores.Count > 0)
                {
                    Console.WriteLine("\nPersonas MENORES de edad:");
                    foreach (var persona in menores)
                    {
                        Console.WriteLine("- " + persona);
                    }
                }
            }

            Console.WriteLine("\nPrograma finalizado.");
            Console.ReadKey();
        }
    }
}

