using GestionPrestamosEquipos.Data;
using GestionPrestamosEquipos.DTOModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionPrestamosEquipos.Business
{
    internal class DevolucionesService
    {
        EquiposService es = new EquiposService();
        PrestamosService ps = new PrestamosService();
        public void DevolverPrestamos(List<PrestamosDTO> listaPrestamos)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                foreach (PrestamosDTO prestamo in listaPrestamos)
                {
                    es.EditarEquipo(prestamo);
                    ps.editarPrestamo(prestamo);
                }
                MessageBox.Show("Equipos devueltos satisfactoriamente", "EXITOSO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
