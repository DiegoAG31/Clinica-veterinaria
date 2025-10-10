using System;
using System.Collections.Generic;
using Interfaces;

namespace Models;

public class Cliente : IRegistrable, INotificable 
{
    private int _id;
    private string _nombre;
    private int _edad;
    private string _direccion;
    private string _telefono;

    public int Id {
        get => _id;
        set => _id = value;
    }
    public string Nombre {
        get => _nombre;
        set => _nombre = value;
    }
    public int Edad {
        get => _edad;
        set => _edad = value;
    }
    public string Direccion {
        get => _direccion;
        set => _direccion = value;
    }
    public string Telefono {
        get => _telefono;
        protected set => _telefono = value;
    }

    public List<Mascota> Mascotas { get; private set; } = new List<Mascota>();

    public Cliente(int id, string nombre, int edad, string direccion, string telefono) {
        _id = id;
        _nombre = nombre;
        _edad = edad;
        _direccion = direccion;
        _telefono = telefono;
    }

    public void MostrarInformacion() {
        Console.WriteLine($"Cliente: Id={Id}, Nombre={Nombre}, Edad={Edad}, Dirección={Direccion}, Teléfono={Telefono}");
        if (Mascotas.Count == 0) {
            Console.WriteLine("No tiene mascotas registradas.");
        } else {
            Console.WriteLine("Mascotas:");
            foreach (var mascota in Mascotas) {
                mascota.MostrarInformacion();
            }
        }
    }

    public void Registrar() {
        Console.WriteLine($"Cliente registrado: {Nombre}, Teléfono: {Telefono}");
    }

    public void Notificar()
    {
        Console.WriteLine($"Notificación para {Nombre}");
    }
}
