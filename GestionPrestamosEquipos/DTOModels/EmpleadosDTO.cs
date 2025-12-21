using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionPrestamosEquipos.DTOModels
{
    public class EmpleadosDTO
    {
        public int idEmpleado { get; set; }
        public string nombreEmpleado { get; set; }
        public int documentoEmpleado { get; set; }
        public int idCargo { get; set; }
        public string nombreCargo { get; set; }
        public string e_mail { get; set; }
    }
}
