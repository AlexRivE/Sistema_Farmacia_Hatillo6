using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaHatillo6_DAL
{
    // Objeto de transporte específico para el módulo de Estados. 
    // Mapea exactamente una fila de la tabla física a un objeto en memoria RAM.
    public class UsuariosDAL
    {
        // Campos privados de la tabla usuarios
        private short _IdUsuario;
        private int _IdEmpleado;
        private string _NombreUsuario;
        private string _HashContrasena;
        private byte _IdEstado;
        private DateTime _FechaCreacionUsuario;


        // Constructores de los campos privados, almacenas los datos
        public short IdUsuario 
        { get => _IdUsuario; 
          set => _IdUsuario = value; }
        
        public int IdEmpleado 
        { get => _IdEmpleado; 
          set => _IdEmpleado = value; }
        
        public string NombreUsuario 
        { get => _NombreUsuario; 
          set => _NombreUsuario = value; }
        
        public string HashContrasena
        { get => _HashContrasena; 
          set => _HashContrasena = value; }
                
        public byte IdEstado 
        { get => _IdEstado; 
          set => _IdEstado = value; }
        
        public DateTime FechaCreacionUsuario 
        { get => _FechaCreacionUsuario; 
          set => _FechaCreacionUsuario = value; }
    }
}
