#nullable enable
using System;
using Interfaces;

namespace Models;

public class Mascota : Animal, IAtendible, IRegistrable
{
    private string _raza;
    private Cliente? _dueno;

    public string Raza
    {
        get => _raza;
        set => _raza = value;
    }
    public Cliente? Dueno
    {
        get => _dueno;
        set => _dueno = value;
    }

    public Mascota(string nombre, string especie, string raza, int edad, Cliente? dueno = null)
        : base(nombre, edad, especie)
    {
        _raza = raza;
        _dueno = dueno;
    }

    public override void EmitirSonido()
    {
        switch (Especie.ToLower())
        {
            case "perro":
                Console.WriteLine($"{Nombre} ({Especie}): Guau");
                break;
            case "gato":
                Console.WriteLine($"{Nombre} ({Especie}): Miau");
                break;
            default:
                Console.WriteLine($"{Nombre} ({Especie}): Sonido desconocido");
                break;
        }
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Mascota: Nombre={Nombre}, Especie={Especie}, Raza={Raza}, Edad={Edad}");
        if (Dueno != null)
            Console.WriteLine($"Dueño: {Dueno.Nombre}");
    }

    public void Registrar()
    {
        Console.WriteLine($"Mascota registrada: Nombre={Nombre}, Especie={Especie}, Raza={Raza}, Edad={Edad}");
    }

    public void Atender()
    {
        Console.WriteLine($"Atendiendo a la mascota: {Nombre}");
    }

}