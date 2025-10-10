using System;
using System.Collections.Generic;
using Models;
using Services;

namespace DefaultNamespace;

public class MenuPet
{
    // Repositorio en memoria para mascotas
    private static List<Mascota> mascotas = new List<Mascota>();
    private readonly ServicioMascota servicio = new ServicioMascota();
    private readonly ServicioCliente servicioCliente = new ServicioCliente();

    public void Mostrar()
    {
        while (true)
        {
            Console.WriteLine("\n--- Menú Mascota ---");
            Console.WriteLine("1. Registrar mascota");
            Console.WriteLine("2. Buscar mascota por ID");
            Console.WriteLine("3. Eliminar mascota por ID");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarMascota();
                    break;
                case "2":
                    BuscarMascotaPorId();
                    break;
                case "3":
                    EliminarMascotaPorId();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }

    private void RegistrarMascota()
    {
        Console.Write("Ingrese ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        Console.Write("Ingrese nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese especie: ");
        string especie = Console.ReadLine();
        Console.Write("Ingrese raza: ");
        string raza = Console.ReadLine();
        Console.Write("Ingrese edad: ");
        if (!int.TryParse(Console.ReadLine(), out int edad))
        {
            Console.WriteLine("Edad inválida.");
            return;
        }
        Console.Write("Ingrese ID del dueño (cliente): ");
        if (!int.TryParse(Console.ReadLine(), out int idDueno))
        {
            Console.WriteLine("ID de dueño inválido.");
            return;
        }
        // Buscar dueño usando ServicioCliente
        var dueno = servicioCliente.BuscarClientePorId(idDueno);
        if (dueno == null)
        {
            Console.WriteLine("No existe un cliente con ese ID. Registre el cliente primero.");
            return;
        }
        var nuevaMascota = new Mascota(nombre, especie, raza, edad, dueno);
        if (!servicio.RegistrarMascota(nuevaMascota))
        {
            Console.WriteLine("Ya existe una mascota con ese nombre para este dueño.");
            return;
        }
        nuevaMascota.Registrar();
        Console.WriteLine("Mascota registrada exitosamente.");
    }

    private void BuscarMascotaPorId()
    {
        Console.Write("Ingrese el nombre de la mascota a buscar: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese el ID del dueño: ");
        if (!int.TryParse(Console.ReadLine(), out int idDueno))
        {
            Console.WriteLine("ID de dueño inválido.");
            return;
        }
        var mascota = servicio.BuscarMascota(nombre, idDueno);
        if (mascota == null)
        {
            Console.WriteLine("Mascota no encontrada.");
        }
        else
        {
            mascota.MostrarInformacion();
        }
    }

    private void EliminarMascotaPorId()
    {
        Console.Write("Ingrese el nombre de la mascota a eliminar: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese el ID del dueño: ");
        if (!int.TryParse(Console.ReadLine(), out int idDueno))
        {
            Console.WriteLine("ID de dueño inválido.");
            return;
        }
        if (!servicio.EliminarMascota(nombre, idDueno))
        {
            Console.WriteLine("Mascota no encontrada.");
        }
        else
        {
            Console.WriteLine("Mascota eliminada exitosamente.");
        }
    }
}
