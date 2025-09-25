using System;
using System.Collections.Generic;

namespace Asignacion5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SimulacionHistorial();
        }

        static void SimulacionHistorial()
        {
            Stack<string> historial = new Stack<string>(); // Páginas ya visitadas
            Queue<string> espera = new Queue<string>();    // Páginas en lista de espera

            int opcion; // variable para seleccionar en el menu

            do
            {
                Console.WriteLine("Simulacion de Historial de Navegacion\n");
                Console.WriteLine("1. Visitar nueva pagina");
                Console.WriteLine("2. Ir atras");
                Console.WriteLine("3. Agregar pagina a la lista de espera");
                Console.WriteLine("4. Visitar siguiente pagina en la lista de espera");
                Console.WriteLine("5. Ver historial");
                Console.WriteLine("6. Ver lista de espera");
                Console.WriteLine("7. Borrar historial");
                Console.WriteLine("8. Borrar lista de espera");
                Console.WriteLine("9. Salir\n");

                // Validar entrada
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.Clear();
                    Console.WriteLine("Opcion invalida, intente de nuevo.\n");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                switch (opcion)
                {
                    case 1: // Visitar nueva página
                        Console.Clear();
                        Console.WriteLine("Ingresa el URL de la pagina:");
                        string nueva = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nueva))
                        {
                            historial.Push(nueva);
                            Console.WriteLine($"\nVisitaste: {nueva}");
                        }
                        else
                        {
                            Console.WriteLine("URL no valido.");
                        }
                        break;

                    case 2: // Ir atrás
                        Console.Clear();
                        if (historial.Count > 1)
                        {
                            historial.Pop(); // quita la pagina actual
                            Console.WriteLine($"Regresaste a: {historial.Peek()}");
                        }
                        else if (historial.Count == 1)
                        {
                            Console.WriteLine($"Solo tienes la pagina {historial.Peek()} en el historial. No puedes ir más atrás.");
                        }
                        else
                        {
                            Console.WriteLine("No hay paginas en el historial.");
                        }
                        break;

                    case 3: // Agregar página a lista de espera
                        Console.Clear();
                        Console.WriteLine("Ingresa URL para agregar a la lista de espera:");
                        string paginaEspera = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(paginaEspera))
                        {
                            espera.Enqueue(paginaEspera);
                            Console.WriteLine($"{paginaEspera} fue agregada a la lista de espera.");
                        }
                        else
                        {
                            Console.WriteLine("URL no valido.");
                        }
                        break;

                    case 4: // Visitar siguiente página en lista de espera
                        Console.Clear();
                        if (espera.Count > 0)
                        {
                            string siguiente = espera.Dequeue();
                            historial.Push(siguiente);
                            Console.WriteLine($"Visitaste {siguiente} desde la fila de espera.");
                        }
                        else
                        {
                            Console.WriteLine("No hay paginas en la lista de espera.");
                        }
                        break;

                    case 5: // Ver historial
                        Console.Clear();
                        if (historial.Count > 0)
                        {
                            Console.WriteLine("Historial de paginas visitadas:");
                            foreach (var pagina in historial)
                            {
                                Console.WriteLine("- " + pagina);
                            }
                        }
                        else
                        {
                            Console.WriteLine("El historial esta vacio.");
                        }
                        break;

                    case 6: // Ver lista de espera
                        Console.Clear();
                        if (espera.Count > 0)
                        {
                            Console.WriteLine("Paginas en la lista de espera:");
                            foreach (var pagina in espera)
                            {
                                Console.WriteLine("- " + pagina);
                            }
                        }
                        else
                        {
                            Console.WriteLine("La lista de espera esta vacia.");
                        }
                        break;

                    case 7: // Borrar historial
                        Console.Clear();
                        historial.Clear();
                        Console.WriteLine("Historial borrado.");
                        break;

                    case 8: // Borrar lista de espera
                        Console.Clear();
                        espera.Clear();
                        Console.WriteLine("Lista de espera borrada.");
                        break;

                    case 9: // Salir
                        Console.Clear();
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine("Opcion invalida, intente de nuevo.");
                        break;
                }

                if (opcion != 9) // Pausa antes de mostrar el menú de nuevo
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (opcion != 9); // salir solo cuando el usuario elige 9
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
