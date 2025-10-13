using System;
using System.Collections.Generic;
using Models;
using Services;

namespace DefaultNamespace
{
    public class MenuVeterinary
    {
        private readonly ServicioVeterinario servicio = new ServicioVeterinario();

        public void Mostrar()
        {
            while (true)
            {
                Console.WriteLine("\n--- Menú Veterinario ---");
                Console.WriteLine("1. Registrar veterinario");
                Console.WriteLine("2. Buscar veterinario por ID");
                Console.WriteLine("3. Eliminar veterinario por ID");
                Console.WriteLine("4. Revisar citas de un veterinario");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarVeterinario();
                        break;
                    case "2":
                        BuscarVeterinarioPorId();
                        break;
                    case "3":
                        EliminarVeterinarioPorId();
                        break;
                    case "4":
                        RevisarCitasVeterinario();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
        }

        private void RegistrarVeterinario()
        {
            Console.Write("Ingrese ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }
            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Ingrese especialidad: ");
            string especialidad = Console.ReadLine();

            var nuevoVet = new Veterinario(id, nombre, especialidad);
            if (!servicio.AgregarVeterinario(nuevoVet))
            {
                Console.WriteLine("Ya existe un veterinario con ese ID.");
                return;
            }
            nuevoVet.Registrar();
            Console.WriteLine("Veterinario registrado exitosamente.");
        }

        private void BuscarVeterinarioPorId()
        {
            Console.Write("Ingrese el ID del veterinario a buscar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }
            var vet = servicio.BuscarVeterinarioPorId(id);
            if (vet == null)
            {
                Console.WriteLine("Veterinario no encontrado.");
            }
            else
            {
                vet.MostrarInformacion();
            }
        }

        private void EliminarVeterinarioPorId()
        {
            Console.Write("Ingrese el ID del veterinario a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }
            if (!servicio.EliminarVeterinario(id))
            {
                Console.WriteLine("Veterinario no encontrado.");
            }
            else
            {
                Console.WriteLine("Veterinario eliminado exitosamente.");
            }
        }

        private void RevisarCitasVeterinario()
        {
            Console.Write("Ingrese el ID del veterinario: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }
            var citas = servicio.ListarCitasPorVeterinario(id);
            var vet = servicio.BuscarVeterinarioPorId(id);
            if (vet == null)
            {
                Console.WriteLine("Veterinario no encontrado.");
                return;
            }
            if (citas.Count == 0)
            {
                Console.WriteLine("El veterinario no tiene citas registradas.");
                return;
            }
            Console.WriteLine($"Citas del veterinario {vet.Nombre}:");
            foreach (var cita in citas)
            {
                cita.MostrarInformacion();
            }
        }
    }
}
