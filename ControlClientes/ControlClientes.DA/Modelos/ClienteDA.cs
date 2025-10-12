
namespace ControlClientes.DA.Modelos
{
    public class ClienteDA
    {
        public string Cedula { get; set; }

        public string Nombre { get; set; }

        public string PrimerApellido { get; set; }

        public string SegundoApellido { get; set; }

        public int Edad { get; set; }

        public string Telefono { get; set; }

        public DateTime? FechaCreacion { get; set; }
    }
}
