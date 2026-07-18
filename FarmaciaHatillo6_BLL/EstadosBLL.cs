using FarmaciaHatillo6_DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace FarmaciaHatillo6_BLL
{
    // Capa de Reglas de Negocio encargada de parametrizar las operaciones lógicas del catálogo de Estados.
    public class EstadosBLL
    {
        // Prepara los parámetros para invocar el procedimiento que lista el catálogo de estados
        public void ListarEstados (ConexionBaseDatosDal obj_BD)
        {
            try
            {
                // Limpia las variables y las deja vacías
                obj_BD.MensajeError = string.Empty;
                obj_BD.TieneError = false;
                obj_BD.DataSetResultados = new DataSet();
                obj_BD.SqlComando = new SqlCommand();

                // Registra el nombre del StoredProcedure creado en el sql
                obj_BD.SqlComando.CommandText = "config.sp_ListarEstados";

                // Le hace saber al sqlcomand que tipo de comando va a procesor, en este caso un StoredProcedure
                obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;

                // Asigna el nombre lógico de identificación de la tabla dentro del DataSet
                obj_BD.NombreTabla = "Estados";

                // Creamos el puente de conexion a la clase de ConexionBaseDatosBll
                ConexionBaseDatosBll bdConexionbll = new ConexionBaseDatosBll();

                //Llama al método ExecDataAdapter pasándole el objeto obj_BD que acabamos de configurar.
                bdConexionbll.ExecDataAdapter(obj_BD);
            }
			catch (Exception ex)
			{
                obj_BD.TieneError = true;
                obj_BD.MensajeError = "Error en la capa de negocio al listar estados: " + ex.Message;

                //La instrucción throw relanza
                //la excepción original manteniendo intacto el
                //historial de fallos (Stack Trace).
                //Esto permite que el error siga subiendo
                //hasta el formulario para que el método del
                //MessageBox.Show de la UI pueda capturarlo y mostrarlo en la pantalla.
                throw;
			}
        }

        // Configura los parámetros fuertemente tipados necesarios para la inserción segura de un nuevo estado
        public bool InsertarEstado(ConexionBaseDatosDal obj_BD, EstadosDAL obj_Estado)
        {
            try
            {
                obj_BD.MensajeError = string.Empty;
                obj_BD.TieneError = false;
                obj_BD.SqlComando = new SqlCommand();

                // Nombre clave del procedimiento almacenado asignado para operaciones de inserción
                obj_BD.SqlComando.CommandText = "config.sp_InsertarEstado";
                obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;

                // Inserta los parametros en el sqlcomando
                obj_BD.SqlComando.Parameters.Add("@Entidad", SqlDbType.VarChar, 50).Value = obj_Estado.Entidad;
                obj_BD.SqlComando.Parameters.Add("@CodigoEstado", SqlDbType.VarChar, 10).Value = obj_Estado.CodigoEstado;
                obj_BD.SqlComando.Parameters.Add("@NombreEstado", SqlDbType.VarChar, 50).Value = obj_Estado.NombreEstado;

                // Invoca la BLL genérica para aplicar los cambios de inserción física (NonQuery)
                ConexionBaseDatosBll bdConexionbll = new ConexionBaseDatosBll();
                bdConexionbll.ExecNonQuery(obj_BD);

                // Retorna verdadero únicamente si el componente genérico de datos no registró ningún fallo
                return !obj_BD.TieneError;
            }
            catch (Exception ex)
            {
                obj_BD.TieneError = true;
                obj_BD.MensajeError = "Error en la capa de negocio al insertar un estado: " + ex.Message;
                return false;
            }
        }

        // Coordina la actualización de las variables permitidas para registros preexistentes en el catálogo
        public bool ModificarEstado(ConexionBaseDatosDal obj_BD, EstadosDAL obj_Estado)
        {
            try
            {
                obj_BD.MensajeError = string.Empty;
                obj_BD.TieneError = false;
                obj_BD.SqlComando = new SqlCommand();

                // Apunta al stored procedure encargado de la modificación física de los campos
                obj_BD.SqlComando.CommandText = "config.sp_ModificarEstado";
                obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;

                // Mapeo detallado de parámetros que alimentarán la cláusula UPDATE y el filtro WHERE de SQL
                obj_BD.SqlComando.Parameters.Add("@IdEstado", SqlDbType.TinyInt).Value = obj_Estado.IdEstado;
                obj_BD.SqlComando.Parameters.Add("@Entidad", SqlDbType.VarChar, 50).Value = obj_Estado.Entidad;
                obj_BD.SqlComando.Parameters.Add("@CodigoEstado", SqlDbType.VarChar, 10).Value = obj_Estado.CodigoEstado;
                obj_BD.SqlComando.Parameters.Add("@NombreEstado", SqlDbType.VarChar, 50).Value = obj_Estado.NombreEstado;
                obj_BD.SqlComando.Parameters.Add("@EsActivo", SqlDbType.Bit).Value = obj_Estado.EsActivo;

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

        // Gestiona las consultas de filtrado en tiempo real enviando la cadena parcial capturada en la interfaz
        public void FiltrarEstados(ConexionBaseDatosDal obj_BD, string strFiltro)
        {
            try
            {
                obj_BD.MensajeError = string.Empty;
                obj_BD.TieneError = false;
                obj_BD.DataSetResultados = new DataSet();
                obj_BD.SqlComando = new SqlCommand();

                // Vincula la ejecución al Stored Procedure de filtrado
                obj_BD.SqlComando.CommandText = "config.sp_FiltrarEstados";
                obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;

                // CORRECCIÓN: Cambiamos de "EstadosFiltrados" a "Estados" para asegurar consistencia 
                // total con los mapeos de lectura de tablas dinámicas en los formularios de la PL
                obj_BD.NombreTabla = "Estados";

                // Agrega el parámetro textual que alimentará la lógica del operador LIKE en la base de datos
                obj_BD.SqlComando.Parameters.Add("@Filtro", SqlDbType.VarChar, 50).Value = strFiltro;

                // Canaliza el llenado del dataset usando el adaptador genérico
                ConexionBaseDatosBll bdConexionbll = new ConexionBaseDatosBll();
                bdConexionbll.ExecDataAdapter(obj_BD);
            }
            catch (Exception ex)
            {
                obj_BD.TieneError = true;
                obj_BD.MensajeError = "Error en la capa lógica (BLL) al filtrar estados: " + ex.Message;
            }
        }
    }
}
