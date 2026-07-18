using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaHatillo6_DAL
{
    public static class SesionUsuarioDal
    {
        // Propiedades publicas del usuario activo
        public static short IdUsuario { get; set; }
        public static string NombreUsuario { get; set; }
        public static string NombreEmpleado { get; set; }
        public static string Apellido1Empleado { get; set; }
        public static string Apellido2Empleado { get; set; }
        public static string NombreTipoEmpleadoPuesto { get; set; }



        // Lista que guardará los permisos autorizados (ej: "Ventas", "Inventario")
        public static List<string> PermisosActivos { get; set; } = new List<string>();

        
        /// Método rápido para verificar si el usuario logueado puede abrir una pantalla.
        public static bool TienePermiso(string nombreModulo)
        {
            return PermisosActivos.Contains(nombreModulo);
        }
        /// Limpia la sesión al cerrar sesión.
        public static void CerrarSesion()
        {
            IdUsuario = 0;
            NombreUsuario = string.Empty;
            NombreEmpleado = string.Empty;
            Apellido1Empleado = string.Empty;
            Apellido2Empleado = string.Empty;
            NombreTipoEmpleadoPuesto = string.Empty;
            PermisosActivos.Clear();
        }
    }
}