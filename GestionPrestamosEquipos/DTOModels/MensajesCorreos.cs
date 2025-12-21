using GestionPrestamosEquipos.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionPrestamosEquipos.DTOModels
{
    internal class MensajesCorreos
    {
        public static string PrestamoRegistrado(Empleados empleado, PrestamosDTO prestamo, Equipos equipo)
        {
            return $@"
Hola {empleado.nombreEmpleado},
Te informamos que el préstamo del equipo {equipo.nombreEquipo} con serial {equipo.serial} ha sido registrado correctamente en el sistema.

📅 Fecha de préstamo: {prestamo.fechaPrestamo}
📅 Fecha estimada de devolución: {prestamo.FechaEstimadaDevolucion}

Por favor, recuerda cuidar el equipo asignado y devolverlo en la fecha establecida.

Si tienes alguna pregunta, puedes contactar al área de sistemas.

Saludos cordiales,
Sistema de Gestión de Préstamos de Equipos";

        }

        public static string EmpleadoRegistrado(EmpleadosDTO empleado)
        {
            return $@"
Estimado(a) {empleado.nombreEmpleado},

Le informamos que su registro en el Sistema de Gestión de Préstamos de Equipos ha sido completado con éxito.

🆔 Documento: {empleado.documentoEmpleado} 
📅 Fecha de registro: {DateTime.Now}

Ya puede acceder al sistema y realizar operaciones según los permisos establecidos para su cargo.

Si necesita asistencia, estamos a su disposición.

Atentamente,  
Equipo de Gestión de Préstamos de Equipos
";
        }

        public static string EmpleadoMora(Empleados empleado, PrestamosDTO prestamo, Equipos equipo)
        {
            return $@"
Hola {empleado.nombreEmpleado},
El sistema ha detectado que el equipo {equipo.nombreEquipo} con serial {equipo.serial}, 
prestado el día {prestamo.fechaPrestamo}, debía ser devuelto el {prestamo.FechaEstimadaDevolucion}.

📌 Estado actual: En mora
🚨 Total {((DateTime.Now - prestamo.FechaEstimadaDevolucion).TotalDays >= 1 ? $"días de retraso: {Math.Truncate((DateTime.Now - prestamo.FechaEstimadaDevolucion).TotalDays)}" : $"horas de retraso: {Math.Truncate((DateTime.Now - prestamo.FechaEstimadaDevolucion).TotalHours)}")} 

Te solicitamos devolver el equipo lo antes posible para evitar inconvenientes en la disponibilidad de recursos dentro de la empresa.

Si ya realizaste la devolución, por favor ignora este mensaje o comunícate con el área de sistemas.

Gracias por tu atención,
Sistema de Gestión de Préstamos de Equipos";

        }

        public static string VerificacionRegistro(EmpleadosDTO empleado, int codigo)
        {
            return $@"
Hola {empleado.nombreEmpleado},

Para continuar con el proceso de verificación de tu cuenta, por favor ingresa el siguiente código en el sistema:

🔐 Código de verificación: {codigo}

Este código es válido por 5 minutos.  
Si tú no solicitaste este código, por favor ignora este mensaje.

Saludos cordiales,
Sistema de Gestión de Préstamos de Equipos
";
        }

        public static string VerificacionRegistroPrestamo(Empleados empleado, int codigo, EquiposDTO equipo)
        {
            return $@"
Hola {empleado.nombreEmpleado},

Para completar la solicitud de préstamo del equipo '{equipo.nombreEquipo}', por favor ingresa el siguiente código en el sistema:

🔐 Código de verificación: {codigo}

Este código es válido por 5 minutos.  
Si tú no solicitaste este código, por favor ignora este mensaje.

Saludos cordiales,
Sistema de Gestión de Préstamos de Equipos
";
        }
    }
}
