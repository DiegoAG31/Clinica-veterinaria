using System.Collections.Generic;
using Models;

namespace Services;

public class ServicioVeterinario
{
    private static List<Veterinario> veterinarios = new List<Veterinario>();

    public bool AgregarVeterinario(Veterinario vet)
    {
        if (veterinarios.Exists(v => v.Id == vet.Id))
            return false;
        veterinarios.Add(vet);
        return true;
    }

    public Veterinario BuscarVeterinarioPorId(int id)
    {
        return veterinarios.Find(v => v.Id == id);
    }

    public bool EliminarVeterinario(int id)
    {
        var vet = BuscarVeterinarioPorId(id);
        if (vet == null)
            return false;
        veterinarios.Remove(vet);
        return true;
    }

    public List<Cita> ListarCitasPorVeterinario(int id)
    {
        var vet = BuscarVeterinarioPorId(id);
        return vet?.Citas ?? new List<Cita>();
    }

    public List<Veterinario> ObtenerTodos()
    {
        return veterinarios;
    }
}
