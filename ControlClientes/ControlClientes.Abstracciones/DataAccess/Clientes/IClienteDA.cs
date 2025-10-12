
using ControlClientes.Abstracciones.ModelosDTO;

namespace ControlClientes.Abstracciones.DataAccess.Usuario
{
    public interface IClienteDA
    {
        Task<List<ClienteDTO>> ObtenerClientesAsync(); 
        
    }
}
