using System.Collections.Generic;
using Models;
using Repositories;

namespace Services;

public class ServicioVeterinario
{
    private readonly VeterinarioRepository _repo = new VeterinarioRepository();

    public bool AgregarVeterinario(Veterinario vet)
    {
        return _repo.Agregar(vet);
    }

    public Veterinario BuscarVeterinarioPorId(int id)
    {
        return _repo.BuscarPorId(id);
    }

    public bool EliminarVeterinario(int id)
    {
        return _repo.Eliminar(id);
    }

    public List<Cita> ListarCitasPorVeterinario(int id)
    {
        var vet = BuscarVeterinarioPorId(id);
        return vet?.Citas ?? new List<Cita>();
    }

    public List<Veterinario> ObtenerTodos()
    {
        return _repo.ObtenerTodos();
    }
}
