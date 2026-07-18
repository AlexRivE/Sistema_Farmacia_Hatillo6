using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaHatillo6_DAL
{
    // Objeto de transporte específico para el módulo de Estados. 
    // Mapea exactamente una fila de la tabla física a un objeto en memoria RAM.
    public class EstadosDAL
    {
        // Campos privados de la tabla de estados
        private byte _IdEstado;
        private string _Entidad;
        private string _CodigoEstado;
        private string _NombreEstado;
        private bool _EsActivo;
        private DateTime _FechaCreacionEstado;

        
        // Constructores de los campos privados, almacenas los datos
        public byte IdEstado
        {
            get => _IdEstado;
            set => _IdEstado = value;
        }

        public string Entidad
        {
            get => _Entidad;
            set => _Entidad = value;
        }

        public string CodigoEstado
        {
            get => _CodigoEstado;
            set => _CodigoEstado = value;
        }

        public string NombreEstado
        {
            get => _NombreEstado;
            set => _NombreEstado = value;
        }

        public bool EsActivo
        {
            get => _EsActivo;
            set => _EsActivo = value;
        }

        public DateTime FechaCreacionEstado
        {
            get => _FechaCreacionEstado;
            set => _FechaCreacionEstado = value;
        }
    }
}
