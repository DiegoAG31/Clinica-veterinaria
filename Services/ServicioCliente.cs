using System.Collections.Generic;
using Models;
using Repositories;

namespace Services;

public class ServicioCliente
{
    private readonly ClienteRepository _repo = new ClienteRepository();

    public bool AgregarCliente(Cliente cliente)
    {
        return _repo.Agregar(cliente);
    }

    public Cliente BuscarClientePorId(int id)
    {
        return _repo.BuscarPorId(id);
    }

    public bool EliminarCliente(int id)
    {
        return _repo.Eliminar(id);
    }

    public List<Cliente> ObtenerTodos()
    {
        return _repo.ObtenerTodos();
    }
}
