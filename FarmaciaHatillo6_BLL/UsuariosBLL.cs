using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using FarmaciaHatillo6_DAL;
using FarmaciaHatillo6_BLL;

namespace FarmaciaHatillo6_BLL
{
    public class UsuariosBLL
    {
        public bool Login_Usuario(ConexionBaseDatosDal obj_BD, UsuariosDAL obj_Usuario)
        {
            try
            {
                // 1. Inicialización y limpieza del contenedor DAL
                obj_BD.MensajeError = string.Empty;
                obj_BD.TieneError = false;
                obj_BD.DataSetResultados = new DataSet();
                obj_BD.SqlComando = new SqlCommand();

                // 2. Configurar la llamada al Stored Procedure
                obj_BD.SqlComando.CommandText = "seguridad.usp_LoginUsuario";
                obj_BD.SqlComando.CommandType = CommandType.StoredProcedure;
                obj_BD.NombreTabla = "ResultadoLogin";

                // 3. Añadir los parámetros requeridos por la base de datos
                obj_BD.SqlComando.Parameters.Add("@NombreUsuario", SqlDbType.VarChar, 16).Value = obj_Usuario.NombreUsuario;
                obj_BD.SqlComando.Parameters.Add("@HashContrasena", SqlDbType.VarChar, 255).Value = obj_Usuario.HashContrasena;

                // 4. Instanciar la BLL genérica de conexión para ejecutar el comando
                ConexionBaseDatosBll bdConexionbll = new ConexionBaseDatosBll();
                bdConexionbll.ExecDataAdapter(obj_BD);

                // 5. Evaluar si la ejecución de la consulta falló en la capa de datos
                if (obj_BD.TieneError)
                {
                    return false;
                }

                // 6. Validar si el Stored Procedure retornó registros
                DataTable dtResultado = obj_BD.DataSetResultados.Tables["ResultadoLogin"];
                if (dtResultado != null && dtResultado.Rows.Count > 0)
                {
                    // Limpiamos accesos de logins antiguos usando el nombre de clase correcto (SesionUsuarioDal)
                    SesionUsuarioDal.PermisosActivos.Clear();

                    // Tomamos los datos de cabecera del usuario desde la primera fila
                    DataRow primeraFila = dtResultado.Rows[0];
                    SesionUsuarioDal.IdUsuario = Convert.ToInt16(primeraFila["IdUsuario"]);
                    SesionUsuarioDal.NombreUsuario = primeraFila["NombreUsuario"].ToString();
                    SesionUsuarioDal.NombreEmpleado = primeraFila["NombreEmpleado"].ToString();
                    SesionUsuarioDal.Apellido1Empleado = primeraFila["Apellido1Empleado"].ToString();
                    SesionUsuarioDal.Apellido2Empleado = primeraFila["Apellido2Empleado"].ToString();
                    SesionUsuarioDal.NombreTipoEmpleadoPuesto = primeraFila["NombreTipoEmpleadoPuesto"].ToString();

                    // Recorremos todas las filas devueltas para recolectar cada permiso
                    foreach (DataRow fila in dtResultado.Rows)
                    {
                        if (fila["NombreModulo"] != DBNull.Value)
                        {
                            SesionUsuarioDal.PermisosActivos.Add(fila["NombreModulo"].ToString());
                        }
                    }

                    return true; // Autenticación exitosa y sesión cargada
                }

                // Si no devolvió filas significa que el usuario o contraseña no existen
                return false;
            }
            catch (Exception ex)
            {
                obj_BD.TieneError = true;
                obj_BD.MensajeError = "Error en la capa lógica: " + ex.Message;
                return false;
            }
        }
    }
}
