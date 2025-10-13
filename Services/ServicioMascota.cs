using System.Collections.Generic;
using Models;
using Repositories;

namespace Services;

public class ServicioMascota
{
    private readonly MascotaRepository _repo = new MascotaRepository();

    public bool RegistrarMascota(Mascota mascota)
    {
        return _repo.Agregar(mascota);
    }

    public Mascota BuscarMascota(string nombre, int idDueno)
    {
        return _repo.Buscar(nombre, idDueno);
    }

    public bool EliminarMascota(string nombre, int idDueno)
    {
        return _repo.Eliminar(nombre, idDueno);
    }

    public List<Mascota> ObtenerTodas()
    {
        return _repo.ObtenerTodas();
    }
}
