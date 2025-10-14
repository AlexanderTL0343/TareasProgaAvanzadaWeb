
using ControlClientes.Abstracciones.ModelosDTO;



namespace ControlClientes.Abstracciones.DataAccess.Usuario
{
    public interface IClienteDA
    {
        Task<List<ClienteDTO>> ObtenerClientesAsync();

        Task <bool> AgregarClienteAsync(ClienteDTO cliente);

        Task<bool> ActualizarClienteAsync(ClienteDTO cliente);

        Task<bool> EliminarClienteAsync(string cedula);

        Task<ClienteDTO> ObtenerClientesPorIdAsync(string cedula);


    }
}
