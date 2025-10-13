
using AutoMapper;
using ControlClientes.Abstracciones.DataAccess.Usuario;
using ControlClientes.Abstracciones.LogicaNegocio.Usuario;
using ControlClientes.Abstracciones.ModelosDTO;

namespace ControlClientes.LN.Usuarios
{
    public class ClienteLN : IClienteLN
    {
        private readonly IClienteDA _clienteDA;
        private readonly IMapper _mapper;

        public ClienteLN(IClienteDA clienteDA , IMapper mapper)
        {
            _clienteDA = clienteDA;
            _mapper = mapper;
        }

        

        public async Task<List<ClienteDTO>> ObtenerUsuariosAsync()
        {
            var usuarios = await _clienteDA.ObtenerClientesAsync();
            return usuarios;
        }


        public Task<CustomResponse<ClienteDTO>> AgregarClienteAsync(ClienteDTO cliente)
        {
            var respuesta = new CustomResponse<ClienteDTO>();

            if (cliente == null)
            {
                respuesta.EsError = false;
                respuesta.Mensaje = "El cliente no puede ser nulo.";
                return Task.FromResult(respuesta);
            }
            return Task.FromResult(respuesta);

        }


    }
}
