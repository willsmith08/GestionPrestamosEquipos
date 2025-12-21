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
    internal class PrestamosService
    {
        EmpleadoService EmpleadoServic = new EmpleadoService();
        public List<PrestamosDTO> ListarPrestamos()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                return db.Database.SqlQuery<PrestamosDTO>(@"
                    select p.idPrestamo, 
                    emp.documentoEmpleado as 'Documento', upper(emp.nombreEmpleado) as 'Empleado',
                    upper(e.nombreEquipo) as 'Equipo', e.idEquipo, p.fechaPrestamo, p.FechaEstimadaDevolucion
                    from Prestamos p
                    join Equipos e on e.idEquipo = p.idEquipo
                    join Empleados emp on emp.idEmpleado = p.idEmpleado
                ").ToList();
            }
        }

        public void RegistrarPrestamos(PrestamosDTO prestamos)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var empleado = db.Empleados.FirstOrDefault(x => x.documentoEmpleado == prestamos.Documento);

                Prestamos prestamo = new Prestamos
                {
                    idEmpleado = empleado.idEmpleado,
                    idEquipo = prestamos.idEquipo,
                    FechaEstimadaDevolucion = prestamos.FechaEstimadaDevolucion,
                    fechaDevolucion = null,
                    fechaPrestamo = prestamos.fechaPrestamo,
                    observaciones = prestamos.observaciones
                };

                db.Prestamos.Add(prestamo);

                var equipo = db.Equipos.FirstOrDefault(x => x.idEquipo == prestamos.idEquipo);

                equipo.idEstado = 2; 


                db.SaveChanges();

                MessageBox.Show("Prestamo registrado exitosamente");

                EmailService es = new EmailService();
                es.EnviarCorreoPrestamoExitoso( empleado,prestamos, equipo);
            }
        }

        public List<PrestamosDTO> ListarPrestamosPorEmpleado(EmpleadosDTO empleado)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var emp = db.Empleados.FirstOrDefault(e => e.documentoEmpleado == empleado.documentoEmpleado);
                if (emp == null)
                {
                    return null;
                }
                return db.Database.SqlQuery<PrestamosDTO>
                ($@"
                    select p.idPrestamo,
                    upper(e.nombreEquipo) as 'Equipo', e.serial, e.idEquipo, emp.e_mail
                    from Prestamos p
                    join Equipos e on e.idEquipo = p.idEquipo
                    join Empleados emp on emp.idEmpleado = p.idEmpleado 
                    where emp.documentoEmpleado = {emp.documentoEmpleado}
                    and e.idEstado = 2 and p.fechaDevolucion is null"
                ).ToList();
            }
        }

        public void editarPrestamo(PrestamosDTO p)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var emp = db.Prestamos.FirstOrDefault(pr => pr.idPrestamo == p.idPrestamo);
                emp.fechaDevolucion = DateTime.Now;

                db.SaveChanges();
            }
        }

        public List<PrestamosDTO> ListarPrestamosEmpleadosMora()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                return db.Database.SqlQuery<PrestamosDTO>(@"
                    select e.nombreEquipo as Equipo, em.nombreEmpleado as Empleado, em.e_mail, p.fechaPrestamo, p.FechaEstimadaDevolucion  from Prestamos p
                    join Equipos e on e.idEquipo = p.idEquipo
                    join Empleados em on em.idEmpleado = p.idEmpleado
                    where FechaEstimadaDevolucion < GETDATE() and fechaDevolucion is null;
                ").ToList();
            }
        }

        public List<PrestamosDTO> EmpleadosMoraPres()
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                return db.Database.SqlQuery<PrestamosDTO>(@"
                    select em.idEmpleado, p.idPrestamo, e.idEquipo, p.fechaPrestamo, p.FechaEstimadaDevolucion from Prestamos p
                    join Equipos e on e.idEquipo = p.idEquipo
                    join Empleados em on em.idEmpleado = p.idEmpleado
                    where FechaEstimadaDevolucion < GETDATE() and fechaDevolucion is null;
                ").ToList();

            }
        }
    }
}
