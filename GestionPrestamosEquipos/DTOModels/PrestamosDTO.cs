using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionPrestamosEquipos.DTOModels
{
    internal class PrestamosDTO
    {
        public int idEmpleado {  get; set; }
        public string Empleado { get; set; }
        public int Documento { get; set; }
        public string Equipo { get; set; }
        public string Serial { get; set; }
        public int idPrestamo {  get; set; }
        public DateTime fechaPrestamo { get; set; }
        public DateTime FechaEstimadaDevolucion { get; set; }
        public int idEquipo { get; set; }
        public string observaciones { get; set; }
        public DateTime fechaDevolucion { get; set; }
        public string e_mail { get; set; }
    }
}
