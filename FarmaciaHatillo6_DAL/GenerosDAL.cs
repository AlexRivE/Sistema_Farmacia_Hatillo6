using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaHatillo6_DAL
{
    // Objeto de transporte específico para el módulo de Estados. 
    // Mapea exactamente una fila de la tabla física a un objeto en memoria RAM.
    public class GenerosDAL
    {

        // Campos privados de la tabla Generos
        private byte _IdGenero;
        private string _NombreGenero;

        // Constructores de los campos privados, almacena de los datos
        public byte IdGenero
        {
            get => _IdGenero;
            set => _IdGenero = value;
        }

        public string NombreGenero
        {
            get => _NombreGenero;
            set => _NombreGenero = value;
        }
    }
}
