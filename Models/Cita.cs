using System;

namespace Models;

public class Cita
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Descripcion { get; set; }
    public int VeterinarioId { get; set; }

    public Cita(int id, DateTime fecha, string descripcion, int veterinarioId)
    {
        Id = id;
        Fecha = fecha;
        Descripcion = descripcion;
        VeterinarioId = veterinarioId;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Cita: Id={Id}, Fecha={Fecha}, Descripción={Descripcion}");
    }
}
