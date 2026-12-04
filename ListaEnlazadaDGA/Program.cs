using ListaEnlazadaDGA.Logica;
using System.Diagnostics;

internal class Program
{
    static MiListaEnlazada lista = new MiListaEnlazada();
    private static void Main(string[] args)
    {
        int opcion = 0;

        while(opcion != 15)
        {
            MostrarMenu();
            opcion = LeerEntero("Elige una opción: ");

            try
            {
                switch (opcion)
                {
                    case 1:
                        {
                            int numero = LeerEntero("Numero: ");
                            lista.Agregar(numero);
                            Console.WriteLine("Agregado");
                            break;
                        }
                    case 2:
                        {
                            int numero = LeerEntero("Numero: ");
                            int posicion = LeerEntero("Posicion: ");
                            lista.Insertar(numero, posicion);
                            Console.WriteLine("Insertado");
                            break;
                        }
                    case 3:
                        {
                            int tipo = LeerEntero("1. Por posicion   2. Por valor: ");
                            if (tipo == 1)
                            {
                                int posicion = LeerEntero("Posicion: ");
                                lista.EliminarPosicion(posicion);
                                Console.WriteLine("Eliminado");
                            }
                            else
                            {
                                int valor = LeerEntero("Valor: ");
                                if (lista.EliminarValor(valor))
                                {
                                    Console.WriteLine("Eliminado");
                                }
                                else
                                {
                                    Console.WriteLine("No se encontro el valor");
                                }
                            }
                            break;
                        }
                    case 4:
                        {
                            int posicion = LeerEntero("Posicion: ");
                            int nuevo = LeerEntero("Nuevo valor: ");
                            lista.Cambiar(posicion, nuevo);
                            Console.WriteLine("Cambiado");
                            break;
                        }
                    case 5:
                        {
                            Console.WriteLine(lista);
                            break;
                        }
                    case 6:
                        {
                            int cantidad = LeerEntero("Cuantos numeros: ");
                            int minimo = LeerEntero("Minimo: ");
                            int maximo = LeerEntero("Maximo: ");
                            lista.Llenar(cantidad, minimo, maximo);
                            Console.WriteLine("Lista llenada");
                            break;
                        }
                    case 7:
                        {
                            MiListaEnlazada pares = lista.ObtenerPares();
                            Console.WriteLine(pares);
                            break;
                        }
                    case 8:
                        {
                            MiListaEnlazada primos = lista.ObtenerPrimos();
                            Console.WriteLine(primos);
                            break;
                        }
                    case 9:
                        {
                            int valor = LeerEntero("Valor a buscar: ");

                            Stopwatch reloj = Stopwatch.StartNew();
                            int posicion = lista.BusquedaSecuencial(valor);
                            reloj.Stop();

                            if (posicion == -1)
                            {
                                Console.WriteLine("Valor no encontrado");

                            }
                            else
                            {
                                Console.WriteLine("Valor encontrado en la posicion: " + posicion);
                            }
                            MostrarTiempo(reloj);
                            break;
                        }
                    case 10:
                        {
                            int valor = LeerEntero("Valor a buscar: ");
                            int comparaciones;

                            Stopwatch reloj = Stopwatch.StartNew();
                            int posicion = lista.BusquedaSecuencialMejorada(valor, out comparaciones);
                            reloj.Stop();

                            if (posicion == -1)
                            {
                                Console.WriteLine("Valor no encontrado");
                            }
                            else
                            {
                                Console.WriteLine("Valor encontrado en la posicion: " + posicion);
                            }
                            MostrarTiempo(reloj);
                            break;
                        }
                    case 11:
                        {
                            int valor = LeerEntero("Valor a buscar: ");
                            int comparaciones;

                            Stopwatch reloj = Stopwatch.StartNew();
                            MiListaEnlazada posiciones = lista.BuscarTodos(valor);
                            reloj.Stop();

                            if (posiciones.EstaVacia)
                            {
                                Console.WriteLine("Valor no encontrado");
                            }
                            else
                            {
                                Console.WriteLine("Veces encontrado: " + posiciones.Cantidad);
                                Console.WriteLine("Posiciones:");
                                Console.WriteLine(posiciones);
                            }
                            MostrarTiempo(reloj);
                            break;
                        }
                    case 12:
                        {
                            Console.WriteLine("Antes: ");
                            MostrarSiEsChica();

                            Stopwatch reloj = Stopwatch.StartNew();
                            lista.OrdenamientoBurbuja();
                            reloj.Stop();

                            Console.WriteLine("Después: ");
                            MostrarSiEsChica();
                            MostrarTiempo(reloj);
                            break;
                        }
                    case 13:
                        {
                            Console.WriteLine("Antes: ");
                            MostrarSiEsChica();

                            Stopwatch reloj = Stopwatch.StartNew();
                            lista.OrdenamientoSeleccion();
                            reloj.Stop();

                            Console.WriteLine("Después: ");
                            MostrarSiEsChica();
                            MostrarTiempo(reloj);
                            break;
                        }
                    case 14:
                        {
                            Console.WriteLine("Antes: ");
                            MostrarSiEsChica();

                            Stopwatch reloj = Stopwatch.StartNew();
                            lista.OrdenamientoInsercion();
                            reloj.Stop();

                            Console.WriteLine("Después: ");
                            MostrarSiEsChica();
                            MostrarTiempo(reloj);
                            break;
                        }
                    case 15:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Lista Enlazada ===");
        Console.WriteLine("1. Agregar");
        Console.WriteLine("2. Insertar");
        Console.WriteLine("3. Eliminar");
        Console.WriteLine("4. Cambiar");
        Console.WriteLine("5. Mostrar");
        Console.WriteLine("6. LLenar aleatoriamente");
        Console.WriteLine("7. Obtener Pares");
        Console.WriteLine("8. Obtener Primos");
        Console.WriteLine("9. Busqueda Secuencial");
        Console.WriteLine("10. Busqueda Mejorada");
        Console.WriteLine("11. Buscar Todos");
        Console.WriteLine("12. Ordenamiento Burbuja");
        Console.WriteLine("13. Ordenamiento Selección");
        Console.WriteLine("14. Ordenamiento Inserción");
        Console.WriteLine("15. Salir");
    }

    static int LeerEntero(string mensaje)
    {
        int numero;
        Console.WriteLine(mensaje);
        while (!int.TryParse(Console.ReadLine(), out numero))
        {
            Console.WriteLine("Entrada inválida. Intente nuevamente.");
        }
        return numero;
    }

    static void MostrarTiempo(Stopwatch reloj)
    {
        double nanosTotales = reloj.ElapsedTicks * (1000000000.0 / Stopwatch.Frequency);

        long total = (long)nanosTotales;
        long minutos = total / 60000000000;
        long segundos = (total / 1000000000) % 60;
        long milisegundos = (total / 1000000) % 1000;
        long nanosegundos = total % 1000000;

        Console.WriteLine("Tiempo: " + minutos + " min, " + segundos + " s, " + milisegundos + " ms, " + nanosegundos + " ns");
        Console.WriteLine("Tiempo total en nanosegundos: " + total + " ns");
    }

    static void MostrarSiEsChica()
    {
        if (lista.Cantidad <= 100)
        {
            Console.WriteLine(lista);

        }
        else
        {
            Console.WriteLine("(Lista de: " + lista.Cantidad + " elementos, no se muestra)");
        }
    }
}