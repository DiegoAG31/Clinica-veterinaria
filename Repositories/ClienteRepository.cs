using System.Collections.Generic;
using Models;
using Data;

namespace Repositories
{
    public class ClienteRepository
    {
        public List<Cliente> ObtenerTodos() => Database.Clientes;
        public Cliente BuscarPorId(int id) => Database.Clientes.Find(c => c.Id == id);
        public bool Agregar(Cliente cliente)
        {
            if (Database.Clientes.Exists(c => c.Id == cliente.Id)) return false;
            Database.Clientes.Add(cliente);
            return true;
        }
        public bool Eliminar(int id)
        {
            var cliente = BuscarPorId(id);
            if (cliente == null) return false;
            Database.Clientes.Remove(cliente);
            return true;
        }
    }
}