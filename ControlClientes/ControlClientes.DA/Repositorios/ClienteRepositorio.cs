using ControlClientes.Abstracciones.DataAccess.Usuario;
using ControlClientes.Abstracciones.ModelosDTO;
using ControlClientes.DA.Modelos;

namespace ControlClientes.DA.Repositorios
{
    public class ClienteRepositorio : IClienteDA
    {
        #region DatosQuemados
        private  List<ClienteDA> clientes = new List<ClienteDA>() 
        {
            new ClienteDA
            {
                Cedula = "115678234",
                Nombre = "Carlos",
                PrimerApellido = "Gómez",
                SegundoApellido = "Rodríguez",
                Edad = 32,
                Telefono = "88851234",
                FechaCreacion = DateTime.Now
            },
            new ClienteDA
            {
                Cedula = "210045678901", //DIMEX
                Nombre = "María",
                PrimerApellido = "Fernández",
                SegundoApellido = "Solano",
                Edad = 45,
                Telefono = "72203456", //
                FechaCreacion = DateTime.Now
            },
            new ClienteDA
            {
                Cedula = "119002345",
                Nombre = "Andrés",
                PrimerApellido = "Vargas",
                SegundoApellido = "Jiménez",
                Edad = 27,
                Telefono = "62098765",
                FechaCreacion = DateTime.Now
            }
        };

       


        #endregion

        #region Metodos
        public async Task<List<ClienteDTO>> ObtenerClientesAsync()
        {
            List<ClienteDTO> listaDTO = new List<ClienteDTO>();

            foreach (ClienteDA c in clientes) //Convertir clientes de DA a DTO
            {
                listaDTO.Add(new ClienteDTO
                {
                    Cedula = c.Cedula,
                    Nombre = c.Nombre,
                    PrimerApellido = c.PrimerApellido,
                    SegundoApellido = c.SegundoApellido,
                    Edad = c.Edad,
                    Telefono = c.Telefono,
                    FechaCreacion = DateTime.Now
                });
            }
            return listaDTO;
        }



        public async Task<bool> AgregarClienteAsync(ClienteDTO cliente)
        {
            // Validar que el cliente no exista ya por cédula
            if (clientes.Any(c => c.Cedula == cliente.Cedula))
            {
                return true;
            }

            // Mapear ClienteDTO a ClienteDA
            ClienteDA nuevoCliente = new ClienteDA
            {
                Cedula = cliente.Cedula,
                Nombre = cliente.Nombre,
                PrimerApellido = cliente.PrimerApellido,
                SegundoApellido = cliente.SegundoApellido,
                Edad = cliente.Edad,
                Telefono = cliente.Telefono,
                FechaCreacion = DateTime.Now
            };

            clientes.Add(nuevoCliente);
            return true;
        }

        public async Task<bool> ActualizarClienteAsync(ClienteDTO cliente)
        {
            ClienteDA clienteExistente = clientes.FirstOrDefault(c => c.Cedula == cliente.Cedula);
            if (clienteExistente == null)
            {
                return false; // Cliente no encontrado
            }
            clienteExistente.Nombre = cliente.Nombre;
            clienteExistente.PrimerApellido = cliente.PrimerApellido;
            clienteExistente.SegundoApellido = cliente.SegundoApellido;
            clienteExistente.Edad = cliente.Edad;
            clienteExistente.Telefono = cliente.Telefono;
            


            return true;


        }


        public async Task<bool> EliminarClienteAsync(string cedula)
        {
            var cliente = clientes.FirstOrDefault(c => c.Cedula.Equals(cedula));
            if (cliente != null)
            {
                clientes.Remove(cliente);
                return true;
            }
            return false;

        }

        public async Task<ClienteDTO> ObtenerClientesPorIdAsync(string cedula)
        {
            var cliente = clientes.FirstOrDefault(c => c.Cedula == cedula);

            if (cliente == null)
                return null; // o lanza una excepción controlada si prefieres

            return new ClienteDTO
            {
                Cedula = cliente.Cedula,
                Nombre = cliente.Nombre,
                PrimerApellido = cliente.PrimerApellido,
                SegundoApellido = cliente.SegundoApellido,
                Edad = cliente.Edad,
                Telefono = cliente.Telefono,
                FechaCreacion = cliente.FechaCreacion
            };
        }
        #endregion
    }
}