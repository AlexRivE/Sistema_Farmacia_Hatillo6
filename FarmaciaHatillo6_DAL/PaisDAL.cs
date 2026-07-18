using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FarmaciaHatillo6_DAL
{
    public class PaisDAL
    {
        // Variables privadas de la tabla Pais
        private int _IdPais;
        private string _NombrePais;
        private char _CodigoIso2;
        private char _CodigoIso3;
        private string _CodigoTelefono;
        private bool _EstadoPais;


        // Variables construtores
        public int IdPais
        {get =>_IdPais;
         set => _IdPais = value;
        }

        public string NombrePais
        {
            get => _NombrePais;
            set => _NombrePais = value;
        }

        public char CodigoIso2
        {
            get => _CodigoIso2;
            set => _CodigoIso2 = value;
        }

        public char CodigoIso3
        {
            get => _CodigoIso3;
            set => _CodigoIso3 = value;
        }

        public string CodigoTelefono
        {
            get => _CodigoTelefono;
            set => _CodigoTelefono = value;
        }

        public bool EstadoPais
        {
            get => _EstadoPais;
            set => _EstadoPais = value;
        }

    }
}
