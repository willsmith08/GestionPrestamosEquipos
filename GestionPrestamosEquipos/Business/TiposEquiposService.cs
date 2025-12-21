using GestionPrestamosEquipos.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionPrestamosEquipos.Business
{
    internal class TiposEquiposService
    {
        public List<TipoEquipos> ListarTipoEquipos()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var listaTipos = db.TipoEquipos.ToList();
                listaTipos.Insert(0, new TipoEquipos { idTipo = 0, nombreTipo = "Seleccionar" });
                return listaTipos;
            }
        }
    }
}
