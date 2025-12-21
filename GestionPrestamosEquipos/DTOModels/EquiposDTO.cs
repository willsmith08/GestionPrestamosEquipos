using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionPrestamosEquipos.DTOModels
{
    internal class EquiposDTO
    {
        public int idEquipo {  get; set; }
        public string nombreTipo { get; set; }
        public string nombreEquipo { get; set; }
        public string serial {  get; set; }
        public string nombreEstado { get; set; }
        public int idEstado { get; set; }
        public int idTipo { get; set; }
        public string descripcion { get; set; }
    }
}
