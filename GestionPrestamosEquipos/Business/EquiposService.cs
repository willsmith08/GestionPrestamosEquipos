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
    internal class EquiposService
    {
        public static EquiposDTO EquipoDtoPrestamo = new EquiposDTO();
        public List<EquiposDTO> ListarEquiposDisponibles(EquiposDTO ed)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {

                var listaEquipos = db.Database.SqlQuery<EquiposDTO>($@"
                    select e.idEquipo, e.nombreEquipo from Equipos e
                    inner join TipoEquipos te on te.idTipo = e.idTipo 
                    inner join EstadoEquipo ee on ee.idEstado = e.idEstado 
                    where e.idTipo = {ed.idTipo} and ee.idEstado = 1;
                ").ToList();

                listaEquipos.Insert(0, new EquiposDTO { idEquipo = 0, nombreEquipo = "Seleccionar" });

                return listaEquipos;
            }
        }

        public List<EquiposDTO> ListarEquipos()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {

                return db.Database.SqlQuery<EquiposDTO>($@"
                    select e.idEquipo, e.nombreEquipo, e.serial, 
                    e.descripcion, e.idEstado, e.idTipo, ee.nombreEstado, te.nombreTipo
                    from Equipos e
                    inner join TipoEquipos te on te.idTipo = e.idTipo 
                    inner join EstadoEquipo ee on ee.idEstado = e.idEstado;
                ").ToList();

            }
        }

        public List<EquiposDTO> ListarEquiposControl(string busqueda)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var listaEquipos = db.Database.SqlQuery<EquiposDTO>($@"
                    select e.idEquipo, e.nombreEquipo, e.serial, 
                    e.descripcion, e.idEstado, e.idTipo, ee.nombreEstado, te.nombreTipo
                    from Equipos e
                    inner join TipoEquipos te on te.idTipo = e.idTipo 
                    inner join EstadoEquipo ee on ee.idEstado = e.idEstado;
                ").ToList();

                var listaEquiposBuscados = listaEquipos.Where(eq => 
                eq.serial.ToUpper().Contains(busqueda.ToUpper().Trim()) || 
                eq.nombreEquipo.ToUpper().Contains(busqueda.ToUpper().Trim())
                ).ToList();

                if (busqueda == "Buscar" || listaEquiposBuscados == null || string.IsNullOrEmpty(busqueda))
                {
                    return listaEquipos;
                }

                return listaEquiposBuscados;

            }
        }

        public bool existeEquipoSerial(EquiposDTO ed)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var equipo = db.Equipos.FirstOrDefault(eq => eq.serial == ed.serial);
                if (equipo != null)
                {
                    return true;
                }
                return false;
            }

        }

        public void AgregarEquipo(EquiposDTO ed)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                Equipos eq = new Equipos 
                { 
                    nombreEquipo = ed.nombreEquipo,
                    serial = ed.serial,
                    descripcion = ed.descripcion,
                    idEstado = ed.idEstado,
                    idTipo = ed.idTipo,
                    
                };

                db.Equipos.Add(eq);
                db.SaveChanges();

                MessageBox.Show("Equipo Registrado exitosamente", "Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void EditarEquipo(PrestamosDTO p)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var equipo = db.Equipos.FirstOrDefault(eq => eq.idEquipo == p.idEquipo);
                equipo.idEstado = 1;

                db.SaveChanges();
            }
        }

        public void EliminarEquipoControl(EquiposDTO equipo) 
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var equipoElim = db.Equipos.FirstOrDefault(eq => eq.idEquipo == equipo.idEquipo);

                db.Equipos.Remove(equipoElim);
                db.SaveChanges();
                MessageBox.Show("Eliminacion exitosa", "EXITOSO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        //Verificar que el equipo no este prestado para asi poder eliminarlo
        public bool VerifacarPrestamoControl(EquiposDTO equipo)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var equipoElim = db.Equipos.FirstOrDefault(eq => eq.idEquipo == equipo.idEquipo && eq.idEstado != 2);
                if (equipoElim == null)
                {
                    MessageBox.Show("No se pueden eliminar equipos que esten prestados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                    return false;
                }

                return true;
            }
        }

    }
}
