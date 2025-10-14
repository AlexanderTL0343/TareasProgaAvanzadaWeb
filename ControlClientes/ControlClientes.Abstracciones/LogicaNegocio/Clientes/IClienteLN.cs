
using ControlClientes.Abstracciones.ModelosDTO;

namespace ControlClientes.Abstracciones.LogicaNegocio.Usuario
{
    public interface IClienteLN
    {
        Task<List<ClienteDTO>> ObtenerUsuariosAsync();

        Task<CustomResponse<ClienteDTO>> AgregarClienteAsync(ClienteDTO cliente);

        Task<CustomResponse<ClienteDTO>> ActualizarClienteAsync(ClienteDTO cliente);

        Task<CustomResponse<ClienteDTO>> EliminarClienteAsync(string cedula);

        Task<CustomResponse<ClienteDTO>> ObtenerClientePorIdAsync(string cedula);

    }
}
