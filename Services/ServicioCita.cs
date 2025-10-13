using System.Collections.Generic;
using Models;
using Repositories;
using System;
using System.Linq;

namespace Services;

public class ServicioCita
{
    private readonly CitaRepository _repo = new CitaRepository();
    private readonly MascotaRepository _mascotaRepo = new MascotaRepository();
    private readonly ClienteRepository _clienteRepo = new ClienteRepository();
    private readonly VeterinarioRepository _veterinarioRepo = new VeterinarioRepository();

    public bool AgregarCita(Cita cita, string nombreMascota = null, int? idDueno = null)
    {
        // 1. No permitir citas en el pasado
        if (cita.Fecha < DateTime.Now)
            return false;

        // 2. Validar que el veterinario exista
        var veterinario = _veterinarioRepo.BuscarPorId(cita.VeterinarioId);
        if (veterinario == null)
            return false;

        // 3. Validar que la mascota y el cliente existan (si se proveen)
        Mascota mascota = null;
        if (!string.IsNullOrEmpty(nombreMascota) && idDueno.HasValue)
        {
            mascota = _mascotaRepo.Buscar(nombreMascota, idDueno.Value);
            if (mascota == null)
                return false;
            var cliente = _clienteRepo.BuscarPorId(idDueno.Value);
            if (cliente == null)
                return false;
        }

        // 4. No permitir que una mascota tenga dos citas al mismo tiempo
        if (mascota != null)
        {
            var citasMascota = _repo.ObtenerTodas().Where(c => c.Fecha.Date == cita.Fecha.Date);
            foreach (var c in citasMascota)
            {
                if (Math.Abs((c.Fecha - cita.Fecha).TotalMinutes) < 15)
                    return false;
            }
        }

        // 5. Evitar solapamiento de citas de 15 minutos para el veterinario
        var existeConflicto = _repo.ObtenerTodas().Any(c =>
            c.VeterinarioId == cita.VeterinarioId &&
            Math.Abs((c.Fecha - cita.Fecha).TotalMinutes) < 15
        );
        if (existeConflicto)
            return false;

        // 6. Validar datos básicos
        if (string.IsNullOrWhiteSpace(cita.Descripcion))
            return false;

        return _repo.Agregar(cita);
    }

    public Cita BuscarCitaPorId(int id)
    {
        return _repo.BuscarPorId(id);
    }

    public bool EliminarCita(int id)
    {
        return _repo.Eliminar(id);
    }

    public List<Cita> ObtenerTodas()
    {
        return _repo.ObtenerTodas();
    }
}
