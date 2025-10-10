using System;

namespace Models;

public abstract class Animal
{
    private string _nombre;
    private int _edad;
    private string _especie;

    public string Nombre { get => _nombre; set => _nombre = value; }
    public int Edad { get => _edad; set => _edad = value; }
    public string Especie { get => _especie; set => _especie = value; }

    public Animal(string nombre, int edad, string especie)
    {
        _nombre = nombre;
        _edad = edad;
        _especie = especie;
    }

    public virtual void EmitirSonido()
    {
        Console.WriteLine("Sonido genérico de animal.");
    }
}