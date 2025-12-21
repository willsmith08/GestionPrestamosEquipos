using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using GestionPrestamosEquipos.DTOModels;
using System.Windows.Forms;
using GestionPrestamosEquipos.Data;

namespace GestionPrestamosEquipos.Business
{
    internal class EmailService
    {
        public static int codigo;
        public async Task EnviarCorreoPrestamoExitoso(Empleados empleado, PrestamosDTO prestamo, Equipos equipo)
        {
            await Task.Run(() =>
            {
                try
                {

                    MailMessage correo = new MailMessage(); //correo

                    correo.From = new MailAddress("willtoncel@gmail.com"); //Quien lo envia

                    correo.To.Add(empleado.e_mail); //E-mail destinatario

                    correo.Subject = "Registro exitoso de préstamo de equipo"; //Asunto del e-mail

                    correo.Body = MensajesCorreos.PrestamoRegistrado(empleado, prestamo, equipo); // Mensaje del email

                    //Configurar el servidor SMTP

                    SmtpClient smtp = new SmtpClient();

                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 587;
                    smtp.EnableSsl = true;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(
                        "willtoncel@gmail.com",
                        "panaeutabncqidqa" // tu contraseña de aplicación sin espacios ni guiones
                    );
                    smtp.Send(correo);

                }
                catch (Exception ex) 
                {
                    MessageBox.Show($"Error al enviar correo: {ex}");
                }
            });



        }

        public async Task EnviarCorreoEmpleadosMora()
        {
            await Task.Run(() =>
            {
                try
                {
                    PrestamosService ps = new PrestamosService();

                    var lista = ps.EmpleadosMoraPres();

                    if (lista!=null)
                    {
                        foreach (var pres in lista)
                        {
                            Empleados empleado;
                            Equipos equipo;

                            using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
                            {
                                empleado = db.Empleados.FirstOrDefault(e => e.idEmpleado == pres.idEmpleado);
                                equipo = db.Equipos.FirstOrDefault(e => e.idEquipo == pres.idEquipo);
                            }

                            if (empleado.e_mail != null && (DateTime.Now - pres.FechaEstimadaDevolucion).TotalHours >= 1)
                            {
                                MailMessage correo = new MailMessage(); //correo

                                correo.From = new MailAddress("willtoncel@gmail.com"); //Quien lo envia

                                correo.To.Add(empleado.e_mail); //E-mail destinatario

                                correo.Subject = "URGENTE: Devolución de equipo atrasada"; //Asunto del e-mail

                                correo.Body = MensajesCorreos.EmpleadoMora(empleado, pres, equipo); // Mensaje del email

                                //Configurar el servidor SMTP

                                SmtpClient smtp = new SmtpClient();

                                smtp.Host = "smtp.gmail.com";
                                smtp.Port = 587;
                                smtp.EnableSsl = true;
                                smtp.UseDefaultCredentials = false;
                                smtp.Credentials = new NetworkCredential(
                                    "willtoncel@gmail.com",
                                    "panaeutabncqidqa" // tu contraseña de aplicación sin espacios ni guiones
                                );
                                smtp.Send(correo);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("No hay prestamos atrasados");
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al enviar correo: {ex}");
                }
            });



        }

        public async Task EnviarCorreoEmpleadoRegistroExitoso(EmpleadosDTO empleado)
        {
            await Task.Run(() =>
            {
                try
                {

                    using (MailMessage correo = new MailMessage())
                    {

                        correo.BodyEncoding = Encoding.UTF8;

                        correo.From = new MailAddress("willtoncel@gmail.com"); //Quien lo envia

                        correo.To.Add(empleado.e_mail); //E-mail destinatario

                        correo.Subject = "Su registro ha sido procesado"; //Asunto del e-mail

                        correo.Body = MensajesCorreos.EmpleadoRegistrado(empleado); // Mensaje del email

                        //Configurar el servidor SMTP

                        using (SmtpClient smtp = new SmtpClient())
                        {
                            smtp.Host = "smtp.gmail.com";
                            smtp.Port = 587;
                            smtp.EnableSsl = true;
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = new NetworkCredential(
                                "willtoncel@gmail.com",
                                "panaeutabncqidqa" // tu contraseña de aplicación sin espacios ni guiones
                            );
                            smtp.Send(correo);
                        }

                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al enviar correo de registro {ex}");
                }
            });



        }

        public async Task EnvioCodigoValidacion(EmpleadosDTO empleado)
        {
            await Task.Run(() =>
            {
                try
                {
                    Random alea = new Random();
                    codigo = alea.Next(100, 999);

                    MailMessage correo = new MailMessage();
                    correo.From = new MailAddress("willtoncel@gmail.com");
                    correo.To.Add(empleado.e_mail);
                    correo.Subject = "Código de confirmación";
                    correo.Body = MensajesCorreos.VerificacionRegistro(empleado, codigo);

                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 587;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential("willtoncel@gmail.com", "panaeutabncqidqa");
                    smtp.EnableSsl = true;

                    smtp.Send(correo);

                }catch(Exception ex)
                {
                    MessageBox.Show($"Errror al enviar correo: {ex}");
                }


            });
        }

        public async Task EnvioCodigoValidacionPrestamo()
        {
            await Task.Run(() =>
            {
                try
                {
                    Empleados empleado;
                    using (GestionPrestamosEquiposEntities db = new GestionPrestamosEquiposEntities())
                    {
                        empleado = db.Empleados.FirstOrDefault(e => e.documentoEmpleado == EmpleadoService.EmpleadosDTOPrest.documentoEmpleado);
                    }

                    Random alea = new Random();
                    codigo = alea.Next(100, 999);

                    MailMessage correo = new MailMessage();
                    correo.From = new MailAddress("willtoncel@gmail.com");
                    correo.To.Add(empleado.e_mail);
                    correo.Subject = "Confirmación de préstamo – Código de verificación";
                    correo.Body = MensajesCorreos.VerificacionRegistroPrestamo(empleado, codigo, EquiposService.EquipoDtoPrestamo);

                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 587;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential("willtoncel@gmail.com", "panaeutabncqidqa");
                    smtp.EnableSsl = true;

                    smtp.Send(correo);

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Errror al enviar correo: {ex}");
                }


            });
        }

    }
}
