using System.Collections.Generic;
using Models;

namespace Services;

public class ServicioMascota
{
    private static List<Mascota> mascotas = new List<Mascota>();

    public bool RegistrarMascota(Mascota mascota)
    {
        if (mascotas.Exists(m => m.Nombre == mascota.Nombre && m.Dueno?.Id == mascota.Dueno?.Id))
            return false;
        mascotas.Add(mascota);
        mascota.Dueno?.Mascotas.Add(mascota);
        return true;
    }

    public Mascota BuscarMascota(string nombre, int idDueno)
    {
        return mascotas.Find(m => m.Nombre == nombre && m.Dueno?.Id == idDueno);
    }

    public bool EliminarMascota(string nombre, int idDueno)
    {
        var mascota = BuscarMascota(nombre, idDueno);
        if (mascota == null)
            return false;
        mascotas.Remove(mascota);
        mascota.Dueno?.Mascotas.Remove(mascota);
        return true;
    }

    public List<Mascota> ObtenerTodas()
    {
        return mascotas;
    }
}
