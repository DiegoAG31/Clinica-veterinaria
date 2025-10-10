using System;
using System.Collections.Generic;
using Interfaces;

namespace Models;

public class Veterinario : IRegistrable
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Especialidad { get; set; }
    public List<Cita> Citas { get; set; } = new List<Cita>();

    public Veterinario(int id, string nombre, string especialidad)
    {
        Id = id;
        Nombre = nombre;
        Especialidad = especialidad;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Veterinario: Id={Id}, Nombre={Nombre}, Especialidad={Especialidad}");
    }

    public void Registrar()
    {
        Console.WriteLine($"Veterinario registrado: Id={Id}, Nombre={Nombre}, Especialidad={Especialidad}");
    }
}
