using GestionPrestamosEquipos.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionPrestamosEquipos.Business
{
    internal class EstadoService
    {

        public List<EstadoEquipo> ListarEstados()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                return db.EstadoEquipo.ToList();
            }
        }

        public List<EstadoEquipo> ListarEstadosControl()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var listaEstados = db.EstadoEquipo.ToList();
                listaEstados.Insert(0, new EstadoEquipo { idEstado = 0, nombreEstado = "Seleccionar" });
                listaEstados.RemoveAt(2);


                return listaEstados;
            }
        }
    }
}
