using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using FarmaciaHatillo6_DAL;


namespace FarmaciaHatillo6_BLL
{
    public class PaisBLL
    {
        public void ListarPais (ConexionBaseDatosDal obj_BD)
        {
            // Limpiamos las variables de conexión
            obj_BD.TieneError = false;
            obj_BD.MensajeError = string.Empty;
            obj_BD.DataSetResultados = new DataSet();
            obj_BD.NombreTabla = string.Empty;
            obj_BD.SqlComando = new SqlCommand();

            // Se le asigna al sqlcomand el nombre del stored procedure ListarPais
            obj_BD.SqlComando.CommandText = "ubicacion.sp_ListaPais";

            // Se le asigna al sqlcomand el tipo de comand stored procedure
            obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;

            // Se le asigna el nombre a la tabla
            obj_BD.NombreTabla = "Pais";

            // Creamos el puente a la capa de negocio Conexion BLL
            ConexionBaseDatosBll bdConexionbll = new ConexionBaseDatosBll();
            bdConexionbll.ExecDataAdapter (obj_BD);

        }

    }
}
