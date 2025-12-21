using GestionPrestamosEquipos.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionPrestamosEquipos.DTOModels;
using System.Windows.Forms;

namespace GestionPrestamosEquipos.Business
{
    internal class EmpleadoService
    {
        EmailService emailService = new EmailService();

        public static EmpleadosDTO EmpleadosDTOReg = new EmpleadosDTO();

        public static EmpleadosDTO EmpleadosDTOPrest = new EmpleadosDTO();

        public List<EmpleadosDTO> ListarEmpleados()
        {
            using (GestionPrestamosEquiposEntities gpe = new GestionPrestamosEquiposEntities())
            {
                return gpe.Database.SqlQuery<EmpleadosDTO>(
                    @"select e.idEmpleado, e.nombreEmpleado, e.documentoEmpleado, ce.nombreCargo, e.e_mail 
                        from Empleados e
                        join CargosEmpleados ce on e.idCargo = ce.idCargo"
                ).ToList();
            }
        }

        public List<EmpleadosDTO> ListarBuscados(string busqueda)
        {
            using (GestionPrestamosEquiposEntities gpe = new GestionPrestamosEquiposEntities())
            {
                var listaEmpleados = ListarEmpleados();

                return listaEmpleados.Where(
                    e => e.documentoEmpleado.ToString().Contains(busqueda) || e.nombreEmpleado.ToUpper().Contains(busqueda)
                ).ToList();
            }
        }

        public List<EmpleadosDTO> ListarEmpleadosControl(string busqueda)
        {
            using (GestionPrestamosEquiposEntities gpe = new GestionPrestamosEquiposEntities())
            {
                var listaEmpleados = ListarEmpleados();


                var listaEmpleadosBuscados = listaEmpleados.Where(
                    e => e.documentoEmpleado.ToString().Contains(busqueda) || 
                    e.nombreEmpleado.ToUpper().Contains(busqueda.ToUpper()) ||
                    e.nombreCargo.ToUpper().Contains(busqueda.ToUpper())
                ).ToList();

                if (string.IsNullOrWhiteSpace(busqueda) || busqueda == "Buscar")
                {
                    return listaEmpleados;
                }
                return listaEmpleadosBuscados;
            }
        }

        public void ActualizarEmpleado(EmpleadosDTO empleado)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var empleadAct = db.Empleados.FirstOrDefault(e => e.idEmpleado == empleado.idEmpleado);

                if (empleadAct!=null)
                {
                    empleadAct.documentoEmpleado = empleado.documentoEmpleado;
                    empleadAct.nombreEmpleado = empleado.nombreEmpleado;
                    empleadAct.e_mail = empleado.e_mail;
                    db.SaveChanges();
                    MessageBox.Show("Empleado actualizado exitosamente","Exitoso",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
        }

        public void ActualizarEmpleadoControl(EmpleadosDTO empleado)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var empleadAct = db.Empleados.FirstOrDefault(e => e.idEmpleado == empleado.idEmpleado);

                if (empleadAct != null)
                {
                    if (empleado.documentoEmpleado != 0)
                    {
                        empleadAct.documentoEmpleado = empleado.documentoEmpleado;
                    }
                    if (!string.IsNullOrWhiteSpace(empleado.nombreEmpleado))
                    {
                        empleadAct.nombreEmpleado = empleado.nombreEmpleado;
                    }
                    if (!string.IsNullOrWhiteSpace(empleado.e_mail))
                    {
                        empleadAct.e_mail = empleado.e_mail == null ? empleadAct.e_mail : empleado.e_mail;
                    }
                    if (empleado.idCargo != 0)
                    {
                        empleadAct.idCargo = empleado.idCargo;
                    }

                    db.SaveChanges();
                    MessageBox.Show("Empleado actualizado exitosamente");
                }
            }
        }

        public void RegistrarEmpleado(EmpleadosDTO empleado, CargosEmpleados c)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                Empleados e = new Empleados();
                e.idCargo = c.idCargo;
                e.nombreEmpleado = empleado.nombreEmpleado;
                e.documentoEmpleado = empleado.documentoEmpleado;
                e.activo = true;
                e.e_mail = empleado.e_mail;
                db.Empleados.Add(e);
                db.SaveChanges();

                MessageBox.Show("Usuario registrado exitosamente");
            }
        }

        public async void RegistrarEmpleadoControl(EmpleadosDTO empleado)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                Empleados e = new Empleados
                {
                    idCargo = empleado.idCargo,
                    nombreEmpleado = empleado.nombreEmpleado,
                    documentoEmpleado = empleado.documentoEmpleado,
                    activo = true,
                    e_mail = empleado.e_mail,
                };

                db.Empleados.Add(e);
                db.SaveChanges();

                await emailService.EnviarCorreoEmpleadoRegistroExitoso(empleado);
                MessageBox.Show("Usuario registrado exitosamente", "Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public bool ExisteEmpleado(EmpleadosDTO empleado) 
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var e = db.Empleados.FirstOrDefault(em => em.documentoEmpleado == empleado.documentoEmpleado);
                if (e != null)
                {
                    return true;
                }
                return false;
            }
        }

        public EmpleadosDTO BusquedaEmpleadoEspecifico(EmpleadosDTO empleado)
        {
            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
            {
                var e = db.Empleados.FirstOrDefault(em => em.documentoEmpleado == empleado.documentoEmpleado);

                EmpleadosDTO ed = new EmpleadosDTO
                {
                    documentoEmpleado = e.documentoEmpleado,
                    e_mail = e.e_mail,
                    idEmpleado = e.idEmpleado,
                    nombreEmpleado = e.nombreEmpleado,
                };

                return ed;
            }
        }
    }
}
