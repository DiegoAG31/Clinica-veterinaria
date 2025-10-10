using System;
using System.Collections.Generic;
using Models;
using Services;

namespace DefaultNamespace;

public class MenuClient
{
    private readonly ServicioCliente servicio = new ServicioCliente();

    public void Mostrar()
    {
        while (true)
        {
            Console.WriteLine("\n--- Menú Cliente ---");
            Console.WriteLine("1. Registrar cliente");
            Console.WriteLine("2. Buscar cliente por ID");
            Console.WriteLine("3. Eliminar cliente por ID");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarCliente();
                    break;
                case "2":
                    BuscarClientePorId();
                    break;
                case "3":
                    EliminarClientePorId();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }

    private void RegistrarCliente()
    {
        Console.Write("Ingrese ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        Console.Write("Ingrese nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese edad: ");
        if (!int.TryParse(Console.ReadLine(), out int edad))
        {
            Console.WriteLine("Edad inválida.");
            return;
        }
        Console.Write("Ingrese dirección: ");
        string direccion = Console.ReadLine();
        Console.Write("Ingrese teléfono: ");
        string telefono = Console.ReadLine();

        var nuevoCliente = new Cliente(id, nombre, edad, direccion, telefono);
        if (!servicio.AgregarCliente(nuevoCliente))
        {
            Console.WriteLine("Ya existe un cliente con ese ID.");
            return;
        }
        nuevoCliente.Registrar();
        Console.WriteLine("Cliente registrado exitosamente.");
    }

    private void BuscarClientePorId()
    {
        Console.Write("Ingrese el ID del cliente a buscar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        var cliente = servicio.BuscarClientePorId(id);
        if (cliente == null)
        {
            Console.WriteLine("Cliente no encontrado.");
        }
        else
        {
            cliente.MostrarInformacion();
        }
    }

    private void EliminarClientePorId()
    {
        Console.Write("Ingrese el ID del cliente a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        if (!servicio.EliminarCliente(id))
        {
            Console.WriteLine("Cliente no encontrado.");
        }
        else
        {
            Console.WriteLine("Cliente eliminado exitosamente.");
        }
    }
}
