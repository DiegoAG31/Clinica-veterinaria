using System.Collections.Generic;
using Models;
using Data;

namespace Repositories
{
    public class CitaRepository
    {
        public List<Cita> ObtenerTodas() => Database.Citas;
        public Cita BuscarPorId(int id) => Database.Citas.Find(c => c.Id == id);
        public bool Agregar(Cita cita)
        {
            if (Database.Citas.Exists(c => c.Id == cita.Id)) return false;
            Database.Citas.Add(cita);
            return true;
        }
        public bool Eliminar(int id)
        {
            var cita = BuscarPorId(id);
            if (cita == null) return false;
            Database.Citas.Remove(cita);
            return true;
        }
    }
}