using System.Collections.Generic;
using Models;
using System;

namespace Data
{
    public static class Database
    {
        public static List<Cliente> Clientes { get; set; }
        public static List<Mascota> Mascotas { get; set; }
        public static List<Veterinario> Veterinarios { get; set; }
        public static List<Cita> Citas { get; set; }

        static Database()
        {
            // Clientes
            var cliente1 = new Cliente(1, "Juan Perez", 30, "Calle 123", "555-1234");
            var cliente2 = new Cliente(2, "Ana Gomez", 25, "Avenida 456", "555-5678");
            Clientes = new List<Cliente> { cliente1, cliente2 };

            // Mascotas
            var mascota1 = new Mascota("Firulais", "Perro", "Labrador", 5, cliente1);
            var mascota2 = new Mascota("Misu", "Gato", "Siames", 3, cliente2);
            Mascotas = new List<Mascota> { mascota1, mascota2 };
            cliente1.Mascotas.Add(mascota1);
            cliente2.Mascotas.Add(mascota2);

            // Veterinarios
            var vet1 = new Veterinario(1, "Dr. Lopez", "Caninos");
            var vet2 = new Veterinario(2, "Dra. Ruiz", "Felinos");
            Veterinarios = new List<Veterinario> { vet1, vet2 };

            // Citas
            var cita1 = new Cita(1, DateTime.Now.AddDays(1), "Vacunación", vet1.Id);
            var cita2 = new Cita(2, DateTime.Now.AddDays(2), "Revisión anual", vet2.Id);
            Citas = new List<Cita> { cita1, cita2 };
            vet1.Citas.Add(cita1);
            vet2.Citas.Add(cita2);
        }
    }
}