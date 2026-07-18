using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration; // Requerido para leer el archivo App.config del proyecto
using System.Data;
using System.Data.SqlClient;
using FarmaciaHatillo6_DAL;


namespace FarmaciaHatillo6_BLL
{
    // Clase encargada de la ejecución real de operaciones sobre SQL Server 
    // procesando las configuraciones enviadas en el objeto DAL genérico.
    public class ConexionBaseDatosBll
    {
        // Método privado utilitario encargado de fabricar y configurar el objeto de conexión
        private SqlConnection ObtenerConexion(ConexionBaseDatosDal obj_BD)
        {
            try
            {
                // Si el objeto no define una cadena personalizada, lee el nombre clave por defecto del archivo config
                string nombreConexion = string.IsNullOrEmpty(obj_BD.CadenaConexion) ? "CadenaConexion" : obj_BD.CadenaConexion;
                
                string cadena = ConfigurationManager.ConnectionStrings[nombreConexion]?.ConnectionString;

                // Si no se encuentra registrada la llave de conexión en el App.config, levanta una alerta descriptiva
                if (string.IsNullOrEmpty(cadena))
                {
                    throw new InvalidOperationException($"La cadena de conexión '{nombreConexion}' no se encuentra en el App.config del proyecto de presentación.");
                }
                // Retorna una nueva instancia física de conexión a SQL configurada con esos parámetros
                return new SqlConnection(cadena);
            }
            catch (Exception ex)
            {
                // Intercepta fallos de lectura y los expone hacia arriba para diagnóstico técnico rápido
                throw new Exception("Fallo crítico al leer las credenciales del servidor: " + ex.Message);
            }
        }

        // Ejecuta consultas SELECT que devuelven conjuntos de datos y los inyecta en el DataSet
        public void ExecDataAdapter(ConexionBaseDatosDal obj_BD)
        {
            // Limpia todas las variable y las deja vacias.
            obj_BD.MensajeError = string.Empty;
            obj_BD.TieneError = false;
            obj_BD.DataSetResultados = new DataSet(); 
            
           try
            {
                // El bloque 'using' asegura el cierre automático de la conexión al terminar, incluso ante fallos catastróficos
                using (SqlConnection cnx = ObtenerConexion(obj_BD))
                {
                    // Si la lógica superior no inyectó un comando personalizado, construye uno genérico usando texto plano
                    if (obj_BD.SqlComando == null)
                    {
                        obj_BD.SqlComando = new SqlCommand(obj_BD.SentenciaSQL);
                    }

                    // Vincula la conexión actual de trabajo al comando que se va a procesar
                    obj_BD.SqlComando.Connection = cnx;

                    // Instancia el objeto adaptador para extraer y canalizar la información de la base de datos
                    using (SqlDataAdapter da = new SqlDataAdapter(obj_BD.SqlComando))
                    {
                        // Valida si se asignó un nombre lógico a la tabla interna; de lo contrario usa uno por defecto
                        string tabla = string.IsNullOrEmpty(obj_BD.NombreTabla) ? "TablaDatos" : obj_BD.NombreTabla;
                        
                        // Abre la conexión en segundo plano, descarga los datos en la RAM y cierra la conexión automáticamente
                        da.Fill(obj_BD.DataSetResultados, tabla);
                    }
                }
            }
            catch (SqlException ex)
            {
                // Si ocurre un error en el motor SQL (sintaxis, permisos, etc.), activa la bandera y captura el texto
                obj_BD.MensajeError = ex.Message;
                obj_BD.TieneError = true;
            }
        }

        // Ejecuta comandos específicos que devuelven un único dato directo (como un número entero o ID)
        public string ExecScalar(ConexionBaseDatosDal obj_BD)
        {
            obj_BD.MensajeError = string.Empty;
            obj_BD.TieneError = false;

            // Valida preventivamente que se haya configurado el comando a ejecutar antes de abrir canales
            if (obj_BD.SqlComando == null)
            {
                obj_BD.MensajeError = "El objeto SqlComando no ha sido inicializado en el objeto DAL.";
                obj_BD.TieneError = true;
                return string.Empty;
            }

            try
            {
                using (SqlConnection cnx = ObtenerConexion(obj_BD))
                {
                    obj_BD.SqlComando.Connection = cnx;
                    cnx.Open(); // Se requiere abrir el flujo manualmente al operar con métodos directos del comando

                    // Executar el comando recuperando el primer valor de la primera columna devuelta
                    object resultado = obj_BD.SqlComando.ExecuteScalar();
                    return resultado != null ? resultado.ToString() : string.Empty;
                }
            }
            catch (SqlException ex)
            {
                obj_BD.MensajeError = ex.Message;
                obj_BD.TieneError = true;
                return string.Empty;
            }
        }

        // Procesa instrucciones INSERT, UPDATE y DELETE (no devuelven tablas, solo alteran filas)
        public void ExecNonQuery(ConexionBaseDatosDal obj_BD)
        {
            obj_BD.MensajeError = string.Empty;
            obj_BD.TieneError = false;

            if (obj_BD.SqlComando == null)
            {
                obj_BD.MensajeError = "El objeto SqlComando no ha sido inicializado en el objeto DAL.";
                obj_BD.TieneError = true;
                return;
            }

            try
            {
                using (SqlConnection cnx = ObtenerConexion(obj_BD))
                {
                    obj_BD.SqlComando.Connection = cnx;
                    cnx.Open(); // Abre el canal de comunicación con la base de datos
                    
                    // Ejecuta la alteración física del registro directamente en el servidor
                    obj_BD.SqlComando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                // Si la instrucción viola alguna restricción o falla en red, intercepta el detalle
                obj_BD.MensajeError = ex.Message;
                obj_BD.TieneError = true;
            }
        }
    }
}

