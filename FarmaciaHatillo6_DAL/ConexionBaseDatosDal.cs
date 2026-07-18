using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace FarmaciaHatillo6_DAL
{
    public class ConexionBaseDatosDal
    {
        // Campos privados de la tabla de estados
        private string _cadenaConexion;
        private string _sentenciaSQL;
        private string _nombreTabla;
        private string _nombreStoredProcedure;
        private string _mensajeError; 
        private bool _tieneError;


        // Constructores de los campos privados, almacenas los datos
        public string CadenaConexion
        {
            get { return _cadenaConexion; }
            set { _cadenaConexion = value; }
        }

        public string SentenciaSQL
        {
            get { return _sentenciaSQL; }
            set { _sentenciaSQL = value; }
        }

        public string NombreTabla
        {
            get { return _nombreTabla; }
            set { _nombreTabla = value; }
        }

        public string NombreStoredProcedure
        {
            get { return _nombreStoredProcedure; }
            set { _nombreStoredProcedure = value; }
        }

        public string MensajeError
        {
            get { return _mensajeError; }
            set { _mensajeError = value; }
        }

        public bool TieneError
        {
            get { return _tieneError; }
            set { _tieneError = value; }
        }


        // Guarda parámetros en formato de tabla si se requiriera un manejo dinámico masivo
        public DataTable DatatableParametros { get; set; } = new DataTable("PARAMETROS");

        // Almacena el comando SQL (procedimiento, parámetros, etc.) que se va a ejecutar
        public SqlCommand SqlComando { get; set; }

        // El adaptador encargado de actuar como puente para llenar DataSets/DataTables
        public SqlDataAdapter SqlAdaptador { get; set; }

        // Almacena físicamente el objeto de la conexión al motor de base de datos
        public SqlConnection SqlConexion { get; set; }

        // Bolsa de memoria RAM donde se depositarán las tablas con los registros consultados
        public DataSet DataSetResultados { get; set; } = new DataSet();

    }
}
