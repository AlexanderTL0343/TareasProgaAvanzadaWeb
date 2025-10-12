
using ControlClientes.Abstracciones.ModelosDTO;

namespace ControlClientes.Abstracciones.LogicaNegocio.Usuario
{
    public interface IClienteLN
    {
        Task<List<ClienteDTO>> ObtenerUsuariosAsync();

    }
}
