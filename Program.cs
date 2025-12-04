// ---------------------------------------------------------------
// SISTEMA DE RESERVAS DE CAFETERÍA UPN
// Autor: Absalon Vasquez
// Fecha: 04/12/2025
// Evaluación Final - Fundamentos de Algoritmos
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;

// --- Definición de Estructuras de Datos ---

public class Combo
{
    public string Nombre { get; set; }
    public double Precio { get; set; }
}

public class Reserva
{
    public string NombreEstudiante { get; set; } = string.Empty;
    public string NombreCombo { get; set; } = string.Empty;
    public double PrecioCombo { get; set; } = 0.0;
    public bool EstaOcupado { get; set; } = false;
}

public class Program
{
    private const int MAX_TURNOS = 2;
    private const int MAX_RESERVAS_POR_TURNO = 20;

    private static Reserva[,] matrizReservas = new Reserva[MAX_TURNOS, MAX_RESERVAS_POR_TURNO];
    private static List<Combo> listaCombos = new List<Combo>();
    private static int[] cupoActualPorTurno = new int[MAX_TURNOS];

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        InicializarDatos();
        MostrarMenuPrincipal();
    }

    private static void InicializarDatos()
    {
        listaCombos.Add(new Combo { Nombre = "Combo 1: Café + Pan", Precio = 5.50 });
        listaCombos.Add(new Combo { Nombre = "Combo 2: Jugo + Sándwich", Precio = 7.00 });
        listaCombos.Add(new Combo { Nombre = "Combo 3: Capuccino + Brownie", Precio = 9.50 });

        for (int t = 0; t < MAX_TURNOS; t++)
        {
            for (int r = 0; r < MAX_RESERVAS_POR_TURNO; r++)
            {
                matrizReservas[t, r] = new Reserva();
            }
        }
        cupoActualPorTurno[0] = 0;
        cupoActualPorTurno[1] = 0;
    }

    private static void MostrarMenuPrincipal()
    {
        string opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("===============================================");
            Console.WriteLine("SISTEMA DE RESERVAS DE CAFETERÍA UPN");
            Console.WriteLine("Autor: Absalon Vasquez");
            Console.WriteLine("===============================================");
            Console.WriteLine("1. Registrar Reserva");
            Console.WriteLine("2. Cancelar Reserva");
            Console.WriteLine("3. Listar Reservas por Turno");
            Console.WriteLine("4. Reportes");
            Console.WriteLine("5. Salir");
            Console.WriteLine("-----------------------------------------------");
            Console.Write("Seleccione una opción: ");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": ProcesoRegistrarReserva(); break;
                case "2": ProcesoCancelarReserva(); break;
                case "3": ProcesoListarReservas(); break;
                case "4": ProcesoReportes(); break;
                case "5":
                    Console.WriteLine("\nSaliendo del sistema...");
                    break;
                default:
                    Console.WriteLine("\nOpción no válida. Presione Enter para continuar...");
                    Console.ReadLine();
                    break;
            }

        } while (opcion != "5");
    }

    private static int ObtenerTurno()
    {
        int turno = -1;
        do
        {
            Console.WriteLine("\nSeleccione el Turno:");
            Console.WriteLine("0. Mañana");
            Console.WriteLine("1. Tarde");
            Console.Write("Turno (0 o 1): ");
            if (int.TryParse(Console.ReadLine(), out turno) && (turno == 0 || turno == 1))
            {
                return turno;
            }
            Console.WriteLine("Turno inválido. Intente de nuevo.");
        } while (true);
    }

    private static void MostrarMenuCombos()
    {
        Console.WriteLine("\n--- Menú de Combos Disponibles ---");
        foreach (var combo in listaCombos)
        {
            Console.WriteLine($"- {combo.Nombre} (Precio: S/. {combo.Precio})");
        }
    }

    private static void ProcesoRegistrarReserva()
    {
        Console.Clear();
        Console.WriteLine("--- REGISTRAR RESERVA ---");
        int turno = ObtenerTurno();

        if (cupoActualPorTurno[turno] >= MAX_RESERVAS_POR_TURNO)
        {
            Console.WriteLine($"\nEl turno {(turno == 0 ? "Mañana" : "Tarde")} ya está lleno.");
            Console.Write("\nPresione Enter para volver al menú...");
            Console.ReadLine();
            return;
        }

        Console.Write("Ingrese nombre del estudiante: ");
        string estudiante = Console.ReadLine().Trim();

        MostrarMenuCombos();
        Console.Write("Ingrese el nombre exacto del combo a reservar: ");
        string comboNombre = Console.ReadLine().Trim();

        Combo comboSeleccionado = listaCombos.FirstOrDefault(c => c.Nombre.Equals(comboNombre, StringComparison.OrdinalIgnoreCase));

        if (comboSeleccionado == null)
        {
            Console.WriteLine("\nCombo no encontrado. Reserva cancelada.");
        }
        else
        {
            if (RegistrarReserva(turno, estudiante, comboSeleccionado))
            {
                Console.WriteLine("\nReserva registrada con éxito.");
            }
            else
            {
                Console.WriteLine("\nNo se pudo registrar la reserva.");
            }
        }
        Console.Write("\nPresione Enter para volver al menú...");
        Console.ReadLine();
    }

    private static bool RegistrarReserva(int turno, string estudiante, Combo combo)
    {
        for (int r = 0; r < MAX_RESERVAS_POR_TURNO; r++)
        {
            if (!matrizReservas[turno, r].EstaOcupado)
            {
                matrizReservas[turno, r].NombreEstudiante = estudiante;
                matrizReservas[turno, r].NombreCombo = combo.Nombre;
                matrizReservas[turno, r].PrecioCombo = combo.Precio;
                matrizReservas[turno, r].EstaOcupado = true;
                cupoActualPorTurno[turno]++;
                return true;
            }
        }
        return false;
    }

    private static void ProcesoCancelarReserva()
    {
        Console.Clear();
        Console.WriteLine("--- CANCELAR RESERVA ---");
        int turno = ObtenerTurno();
        Console.Write("Ingrese nombre del estudiante: ");
        string estudiante = Console.ReadLine().Trim();

        if (CancelarReserva(turno, estudiante))
        {
            Console.WriteLine($"\nReserva cancelada correctamente.");
        }
        else
        {
            Console.WriteLine("\nNo se encontró la reserva.");
        }
        Console.Write("\nPresione Enter para volver al menú...");
        Console.ReadLine();
    }

    private static bool CancelarReserva(int turno, string estudiante)
    {
        for (int r = 0; r < MAX_RESERVAS_POR_TURNO; r++)
        {
            Reserva reserva = matrizReservas[turno, r];
            if (reserva.EstaOcupado && reserva.NombreEstudiante.Equals(estudiante, StringComparison.OrdinalIgnoreCase))
            {
                matrizReservas[turno, r] = new Reserva();
                cupoActualPorTurno[turno]--;
                return true;
            }
        }
        return false;
    }

    private static void ProcesoListarReservas()
    {
        Console.Clear();
        Console.WriteLine("--- LISTADO DE RESERVAS ---");
        int turno = ObtenerTurno();
        ListarReservasPorTurno(turno);
        Console.Write("\nPresione Enter para volver al menú...");
        Console.ReadLine();
    }

    public static void ListarReservasPorTurno(int turno)
    {
        string nombreTurno = turno == 0 ? "Mañana" : "Tarde";
        Console.WriteLine($"\nReservas del Turno: {nombreTurno}");
        Console.WriteLine("------------------------------------------");

        bool encontrado = false;
        for (int r = 0; r < MAX_RESERVAS_POR_TURNO; r++)
        {
            Reserva reserva = matrizReservas[turno, r];
            if (reserva.EstaOcupado)
            {
                Console.WriteLine($"Reserva {r + 1}: Estudiante: {reserva.NombreEstudiante} | Combo: {reserva.NombreCombo} | Precio: S/. {reserva.PrecioCombo}");
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No hay reservas en este turno.");
        }
    }

    private static void ProcesoReportes()
    {
        string opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("--- MENÚ DE REPORTES ---");
            Console.WriteLine("1. Calcular Ingresos");
            Console.WriteLine("2. Buscar Reserva por Nombre");
            Console.WriteLine("3. Volver");
            Console.Write("Seleccione una opción: ");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    ProcesoCalcularIngresos();
                    break;
                case "2":
                    ProcesoBuscarReserva();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    break;
            }
            Console.Write("\nPresione Enter para continuar...");
            Console.ReadLine();

        } while (opcion != "3");
    }

    private static void ProcesoCalcularIngresos()
    {
        Console.WriteLine("\n--- REPORTE DE INGRESOS ---");

        double ingresosManana = CalcularIngresosPorTurno(0);
        double ingresosTarde = CalcularIngresosPorTurno(1);
        double ingresosTotales = CalcularIngresosTotales(ingresosManana, ingresosTarde);

        Console.WriteLine($"\nIngresos Turno Mañana: S/. {ingresosManana}");
        Console.WriteLine($"Ingresos Turno Tarde: S/. {ingresosTarde}");
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Ingresos Totales: S/. {ingresosTotales}");
    }

    public static double CalcularIngresosPorTurno(int turno)
    {
        double totalTurno = 0.0;
        for (int r = 0; r < MAX_RESERVAS_POR_TURNO; r++)
        {
            if (matrizReservas[turno, r].EstaOcupado)
            {
                totalTurno += matrizReservas[turno, r].PrecioCombo;
            }
        }
        return totalTurno;
    }

    public static double CalcularIngresosTotales(double manana, double tarde)
    {
        return manana + tarde;
    }

    private static void ProcesoBuscarReserva()
    {
        Console.WriteLine("\n--- BUSCAR RESERVA ---");
        Console.Write("Ingrese el nombre del estudiante: ");
        string estudiante = Console.ReadLine().Trim();

        BuscarReserva(estudiante);
    }

    public static void BuscarReserva(string nombreEstudiante)
    {
        bool encontrado = false;

        for (int t = 0; t < MAX_TURNOS; t++)
        {
            string nombreTurno = t == 0 ? "Mañana" : "Tarde";

            for (int r = 0; r < MAX_RESERVAS_POR_TURNO; r++)
            {
                Reserva reserva = matrizReservas[t, r];
                if (reserva.EstaOcupado && reserva.NombreEstudiante.Equals(nombreEstudiante, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"\nReserva encontrada:");
                    Console.WriteLine($"Turno: {nombreTurno}");
                    Console.WriteLine($"Combo: {reserva.NombreCombo}");
                    Console.WriteLine($"Precio: S/. {reserva.PrecioCombo}");
                    encontrado = true;
                }
            }
        }

        if (!encontrado)
        {
            Console.WriteLine($"\nNo se encontró ninguna reserva para el estudiante '{nombreEstudiante}'.");
        }
    }
}
