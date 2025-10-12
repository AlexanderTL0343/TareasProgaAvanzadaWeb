
using ControlClientes.Abstracciones.DataAccess.Usuario;
using ControlClientes.Abstracciones.LogicaNegocio.Usuario;
using ControlClientes.Abstracciones.ModelosDTO;

namespace ControlClientes.LN.Usuarios
{
    public class ClienteLN : IClienteLN
    {
        private readonly IClienteDA _clienteDA;

        public ClienteLN(IClienteDA clienteDA)
        {
            _clienteDA = clienteDA;
        }

        public async Task<List<ClienteDTO>> ObtenerUsuariosAsync()
        {
            var usuarios = await _clienteDA.ObtenerClientesAsync();
            return usuarios;
        }
    }
}
