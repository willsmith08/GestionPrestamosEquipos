using GestionPrestamosEquipos.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionPrestamosEquipos.Business
{
    internal class CargosService
    {
        public List<CargosEmpleados> ListarCargos()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                return db.CargosEmpleados.ToList();
            }
        }

        public List<CargosEmpleados> ListarCargosControl()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var listaCargos = db.CargosEmpleados.ToList();
                listaCargos.Insert(0, new CargosEmpleados { idCargo = 0, nombreCargo = "Seleccionar" });
                return listaCargos;
            }
        }
    }
}
