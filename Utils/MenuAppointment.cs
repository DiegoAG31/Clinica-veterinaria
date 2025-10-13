using System;
using System.Collections.Generic;
using Models;
using Services;

namespace DefaultNamespace;

public class MenuAppointment
{
    private readonly ServicioMascota servicioMascota = new ServicioMascota();
    private readonly ServicioVeterinario servicioVeterinario = new ServicioVeterinario();
    private readonly ServicioCita servicioCita = new ServicioCita();

    public void Mostrar()
    {
        while (true)
        {
            Console.WriteLine("\n--- Menú de Citas ---");
            Console.WriteLine("1. Agendar cita para mascota con veterinario");
            Console.WriteLine("0. Volver al menú principal");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgendarCita();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }

    private void AgendarCita()
    {
        var mascotas = servicioMascota.ObtenerTodas();
        var veterinarios = servicioVeterinario.ObtenerTodos();
        if (mascotas == null || veterinarios == null)
        {
            Console.WriteLine("Error accediendo a los datos de mascotas o veterinarios.");
            return;
        }

        Console.Write("Ingrese el nombre de la mascota: ");
        string nombreMascota = Console.ReadLine();
        Console.Write("Ingrese el ID del dueño de la mascota: ");
        if (!int.TryParse(Console.ReadLine(), out int idDueno))
        {
            Console.WriteLine("ID de dueño inválido.");
            return;
        }
        var mascota = mascotas.Find(m => m.Nombre == nombreMascota && m.Dueno?.Id == idDueno);
        if (mascota == null)
        {
            Console.WriteLine("Mascota no encontrada.");
            return;
        }

        Console.Write("Ingrese el ID del veterinario: ");
        if (!int.TryParse(Console.ReadLine(), out int idVet))
        {
            Console.WriteLine("ID de veterinario inválido.");
            return;
        }
        var vet = veterinarios.Find(v => v.Id == idVet);
        if (vet == null)
        {
            Console.WriteLine("Veterinario no encontrado.");
            return;
        }

        Console.Write("Ingrese la fecha de la cita (yyyy-MM-dd HH:mm): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime fecha))
        {
            Console.WriteLine("Fecha inválida.");
            return;
        }
        Console.Write("Ingrese descripción de la cita: ");
        string descripcion = Console.ReadLine();

        // Generar ID de cita único
        int idCita = servicioCita.ObtenerTodas().Count > 0 ? servicioCita.ObtenerTodas()[^1].Id + 1 : 1;
        var cita = new Cita(idCita, fecha, descripcion, vet.Id);
        servicioCita.AgregarCita(cita);
        vet.Citas.Add(cita);
        Console.WriteLine($"Cita agendada exitosamente para la mascota {mascota.Nombre} con el veterinario {vet.Nombre}.");
    }
}
