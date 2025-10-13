using AutoMapper;
using ControlClientes.Abstracciones.ModelosDTO;
using ControlClientes.DA.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlClientes.LN.Mapeos
{
    public class MapeoClases : Profile
    {


        public MapeoClases()
        {
            CreateMap<ClienteDA, ClienteDTO>();
            CreateMap<ClienteDTO, ClienteDA>();
        }

    }

}
