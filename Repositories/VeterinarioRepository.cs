using System.Collections.Generic;
using Models;
using Data;

namespace Repositories
{
    public class VeterinarioRepository
    {
        public List<Veterinario> ObtenerTodos() => Database.Veterinarios;
        public Veterinario BuscarPorId(int id) => Database.Veterinarios.Find(v => v.Id == id);
        public bool Agregar(Veterinario veterinario)
        {
            if (Database.Veterinarios.Exists(v => v.Id == veterinario.Id)) return false;
            Database.Veterinarios.Add(veterinario);
            return true;
        }
        public bool Eliminar(int id)
        {
            var veterinario = BuscarPorId(id);
            if (veterinario == null) return false;
            Database.Veterinarios.Remove(veterinario);
            return true;
        }
    }
}