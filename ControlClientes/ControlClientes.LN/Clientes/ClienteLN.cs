
using AutoMapper;
using ControlClientes.Abstracciones.DataAccess.Usuario;
using ControlClientes.Abstracciones.LogicaNegocio.Usuario;
using ControlClientes.Abstracciones.ModelosDTO;
using ControlClientes.DA.Modelos;

namespace ControlClientes.LN.Usuarios
{
    public class ClienteLN : IClienteLN
    {
        private readonly IClienteDA _clienteDA;
        private readonly IMapper _mapper;

        public ClienteLN(IClienteDA clienteDA, IMapper mapper)
        {
            _clienteDA = clienteDA;
            _mapper = mapper;
        }



        public async Task<List<ClienteDTO>> ObtenerUsuariosAsync()
        {
            var usuarios = await _clienteDA.ObtenerClientesAsync();
            return usuarios;
        }


        public async Task<CustomResponse<ClienteDTO>> AgregarClienteAsync(ClienteDTO cliente)
        {
            var respuesta = new CustomResponse<ClienteDTO>();

            if (cliente == null)
            {
                respuesta.EsError = false;
                respuesta.Mensaje = "El cliente no puede ser nulo.";
                return respuesta;
            }
            if (!await _clienteDA.AgregarClienteAsync(cliente))
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo agregar el cliente.";
                return respuesta;
            }
            return respuesta;

        }

        public async Task<CustomResponse<ClienteDTO>> ActualizarClienteAsync(ClienteDTO clientedto)
        {
            var respuesta = new CustomResponse<ClienteDTO>();
            
            if (!await _clienteDA.ActualizarClienteAsync(clientedto))
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo actualizar el cliente.";
                return respuesta;
            }
            return respuesta;


        }
        public async Task<CustomResponse<ClienteDTO>> EliminarClienteAsync(string cedula)
        {
            var respuesta = new CustomResponse<ClienteDTO>();
            if (!await _clienteDA.EliminarClienteAsync(cedula))
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "No se pudo eliminar el cliente.";
                return respuesta;
            }
            return respuesta;
        }


        public async Task<CustomResponse<ClienteDTO>> ObtenerClientePorIdAsync(string cedula)
        {
            var respuesta = new CustomResponse<ClienteDTO>();
            ClienteDTO cliente = await _clienteDA.ObtenerClientesPorIdAsync(cedula);
            var validaciones = validar(cliente);
            if (validaciones.EsError)
            {
                return validaciones;
            }
            respuesta.Data = _mapper.Map<ClienteDTO>(cliente);
            return respuesta;
        }

        private  CustomResponse<ClienteDTO> validar(ClienteDTO clienteDA)
        {
            var respuesta = new CustomResponse<ClienteDTO>();
            if (clienteDA == null)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "El cliente no puede ser nulo.";
                return respuesta;
            }
            if (string.IsNullOrEmpty(clienteDA.Cedula))
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "La cédula es obligatoria.";
                return respuesta;
            }
            if (string.IsNullOrEmpty(clienteDA.Nombre))
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "El nombre es obligatorio.";
                return respuesta;
            }
            if (string.IsNullOrEmpty(clienteDA.PrimerApellido))
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "El primer apellido es obligatorio.";
                return respuesta;
            }
            if (clienteDA.Edad <= 0)
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "La edad debe ser mayor a cero.";
                return respuesta;
            }
            if (string.IsNullOrEmpty(clienteDA.Telefono))
            {
                respuesta.EsError = true;
                respuesta.Mensaje = "El teléfono es obligatorio.";
                return respuesta;
            }
            return respuesta;
        }
        
}
}


  

