using System.Collections.Generic;
using Models;
using Data;

namespace Repositories
{
    public class MascotaRepository
    {
        public List<Mascota> ObtenerTodas() => Database.Mascotas;
        public Mascota Buscar(string nombre, int idDueno) => Database.Mascotas.Find(m => m.Nombre == nombre && m.Dueno != null && m.Dueno.Id == idDueno);
        public bool Agregar(Mascota mascota)
        {
            if (Database.Mascotas.Exists(m => m.Nombre == mascota.Nombre && m.Dueno != null && m.Dueno.Id == mascota.Dueno.Id)) return false;
            Database.Mascotas.Add(mascota);
            return true;
        }
        public bool Eliminar(string nombre, int idDueno)
        {
            var mascota = Buscar(nombre, idDueno);
            if (mascota == null) return false;
            Database.Mascotas.Remove(mascota);
            return true;
        }
    }
}