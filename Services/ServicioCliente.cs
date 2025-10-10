using System.Collections.Generic;
using Models;

namespace Services;

public class ServicioCliente
{
    private static List<Cliente> clientes = new List<Cliente>();

    public bool AgregarCliente(Cliente cliente)
    {
        if (clientes.Exists(c => c.Id == cliente.Id))
            return false;
        clientes.Add(cliente);
        return true;
    }

    public Cliente BuscarClientePorId(int id)
    {
        return clientes.Find(c => c.Id == id);
    }

    public bool EliminarCliente(int id)
    {
        var cliente = BuscarClientePorId(id);
        if (cliente == null)
            return false;
        clientes.Remove(cliente);
        return true;
    }

    public List<Cliente> ObtenerTodos()
    {
        return clientes;
    }
}
