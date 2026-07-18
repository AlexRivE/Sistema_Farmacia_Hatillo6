using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using FarmaciaHatillo6_BLL;
using FarmaciaHatillo6_DAL;

namespace FarmaciaHatillo6_BLL
{
    public class GenerosBLL
    {
		// Metodo para listar los Generos
        public void ListarGeneros (ConexionBaseDatosDal obj_BD)
        {
			try
			{
				// Limpia las variables y las deja vacías
				obj_BD.MensajeError = string.Empty;
				obj_BD.TieneError = false;
				obj_BD.DataSetResultados = new DataSet();
				obj_BD.NombreTabla = string.Empty;
				obj_BD.SqlComando = new SqlCommand();

				// Registra el nombre del StoredProcedure creado en el sql
				obj_BD.SqlComando.CommandText = "rrhh.sp_ListarGeneros";

                // Le hace saber al sqlcomand que tipo de comando va a procesor, en este caso un StoredProcedure
                obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;

                // Asigna el nombre lógico de identificación de la tabla dentro del DataSet
                obj_BD.NombreTabla = "Generos";

				// Creamos el puente de conexion a la clase de ConexionBaseDatosBll
				ConexionBaseDatosBll bdConexionbll = new ConexionBaseDatosBll();

                //Llama al método ExecDataAdapter pasándole el objeto obj_BD.
                bdConexionbll.ExecDataAdapter(obj_BD);

            }
            catch (Exception ex)
			{
				obj_BD.TieneError =true;
				obj_BD.MensajeError = "Error en la capa de negocio al listar estados: " + ex.Message;
                throw;
			}
        }

        // Metodo para insertar los Generos
        public bool InsertarGeneros (ConexionBaseDatosDal obj_BD, GenerosDAL obj_Genero)
		{
			try
			{
				// Limpiamos las variables
				obj_BD.TieneError =false;
				obj_BD.MensajeError = string.Empty;
				obj_BD.SqlComando= new SqlCommand();

                // Registra el nombre del StoredProcedure creado en el sql
                obj_BD.SqlComando.CommandText = "rrhh.sp_InsertarGenero";

                // Le hace saber al sqlcomand que tipo de comando va a procesor, en este caso un StoredProcedure
                obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;

                // Inserta los parametros en el sqlcomando
                obj_BD.SqlComando.Parameters.Add("@NombreGenero", SqlDbType.VarChar, 20).Value = obj_Genero.NombreGenero.Trim();

                // Creamos el puente de conexion a la clase de ConexionBaseDatosBll
				ConexionBaseDatosBll bdConexionbll = new ConexionBaseDatosBll();

                //Llama al método ExecNonQuery pasándole el objeto obj_BD.
                bdConexionbll.ExecNonQuery(obj_BD);

                return !obj_BD.TieneError;

            }
            catch (Exception ex)
			{
				obj_BD.TieneError=true;
				obj_BD.MensajeError= "Error en la capa de negocio al insertar un género: " + ex.Message;
                return false;
			}
		}

        // Metodo para modificar los Generos
        public bool ModificarGenero(ConexionBaseDatosDal obj_BD, GenerosDAL obj_Genero)
        {
			try
			{
				// Limpiamos las variables y las vaciamos.
				obj_BD.TieneError =false;
				obj_BD.MensajeError = string.Empty;
				obj_BD.SqlComando = new SqlCommand();

                // Registra el nombre del StoredProcedure creado en el sql
                obj_BD.SqlComando.CommandText = "rrhh.sp_ModificarGenero";

                // Le hace saber al sqlcomand que tipo de comando va a procesor, en este caso un StoredProcedure
                obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;


                // Inserta los parametros en el sqlcomando
                obj_BD.SqlComando.Parameters.Add("@IdGenero", SqlDbType.TinyInt).Value = obj_Genero.IdGenero;
                obj_BD.SqlComando.Parameters.Add("@NombreGenero", SqlDbType.VarChar, 20).Value = obj_Genero.NombreGenero.Trim();

                // Ejecuta la modificación no-consulta en el servidor
                ConexionBaseDatosBll bdConexionbll = new ConexionBaseDatosBll();
                bdConexionbll.ExecNonQuery(obj_BD);

                return !obj_BD.TieneError;
            }
            catch (Exception ex)
            {
                obj_BD.TieneError = true;
                obj_BD.MensajeError = "Error en la capa de negocio al modificar: " + ex.Message;
                return false;
            }
        }
    }
}
