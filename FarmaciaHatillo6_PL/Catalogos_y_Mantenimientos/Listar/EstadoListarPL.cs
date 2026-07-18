using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FarmaciaHatillo6_BLL;
using FarmaciaHatillo6_DAL;
using FarmaciaHatillo6_PL.Catalogos_y_Mantenimientos.AgregarModificar;

namespace FarmaciaHatillo6_PL.Catalogos_y_Mantenimientos.Listar
{
    // Formulario principal encargado de listar el catálogo de estados y administrar las operaciones de búsqueda.
    public partial class EstadoListarPL : Form
    {
        // Creación del puente a la capa de negocio de Generos
        private EstadosBLL obj_Estados_BLL = new EstadosBLL();
        private bool _permitirCerrar = false;
        public EstadoListarPL()
        {
            InitializeComponent();
        }


        // Evento que se ejecuta al abrir el formulario
        private void EstadoListarPL_Load(object sender, EventArgs e)
        {
            // Asigna el texto informativo que verá el usuario por defecto
            txtBuscar.Text = "Ingrese código o nombre...";

            // Cambia el color de la fuente a gris para denotar que es un texto sugerido y no un filtro real
            txtBuscar.ForeColor = Color.Gray;

            // Invoca de forma directa la carga inicial de registros en el DataGridView
            CargarDataGridEstados();
        }

        // Metodo que se encarga de cargar los datos de la tabla estados en el dgvEstado
        private void CargarDataGridEstados()
        {
            // Creamos el puento de conexión a la capa de datos de ConexionBDDAL
            ConexionBaseDatosDal obj_BD = new ConexionBaseDatosDal();

            // Llamamos al metodo ListarEstados de la capa de negocio de EstadosBLL
            obj_Estados_BLL.ListarEstados(obj_BD);

            // Consulta si el objeto con la variable TieneError, contiene un error
            if (!obj_BD.TieneError)
            {
                // Llena el datagridview con los datos contenidos en el DataSetResultados
                dgvEstados.DataSource = obj_BD.DataSetResultados.Tables["Estados"];

                // Cuenta la cantidad de filas que tiene la tabla estados y la pinta en el lblCantidad
                lblCantidad.Text = obj_BD.DataSetResultados.Tables["Estados"].Rows.Count.ToString();
            }
            else
            {
                // Si la conexión o el procedimiento falló, bloquea el grid por seguridad y despliega la alerta descriptiva
                MessageBox.Show($"Error al cargar datos: {obj_BD.MensajeError}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportarEstadosAExcel()
        {
            try
            {
                // 1. Validación preventiva: Validamos si el DataGridView posee registros para exportar
                if (dgvEstados.Rows.Count == 0)
                {
                    MessageBox.Show("No existen registros en la pantalla actual para poder exportar.", "Exportar Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Instanciamos el asistente nativo de Windows para seleccionar la ruta de guardado del archivo
                using (SaveFileDialog asistenteGuardado = new SaveFileDialog())
                {
                    // Definimos las propiedades del asistente (Nombre por defecto y extensiones permitidas)
                    asistenteGuardado.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
                    asistenteGuardado.Title = "Exportar Catálogo de Estados - Farmacia Hatillo 6";
                    asistenteGuardado.FileName = "Reporte_Estados_" + DateTime.Now.ToString("yyyyMMdd");

                    // Si el usuario presiona el botón "Guardar" en la ventana emergente de Windows:
                    if (asistenteGuardado.ShowDialog() == DialogResult.OK)
                    {
                        // 3. StringBuilder funciona como una super-cadena de texto en memoria RAM optimizada para concatenar miles de líneas
                        System.Text.StringBuilder constructorTexto = new System.Text.StringBuilder();

                        // 4. GENERAR ENCABEZADOS: Recorremos las columnas del DataGridView para escribir la primera línea del archivo
                        List<string> listaColumnas = new List<string>();
                        foreach (DataGridViewColumn columna in dgvEstados.Columns)
                        {
                            // Almacenamos el nombre técnico o visible de la columna
                            listaColumnas.Add(columna.HeaderText);
                        }
                        // Unimos los encabezados usando un punto y coma ';' (estándar latino para Excel) y lo agregamos como línea
                        constructorTexto.AppendLine(string.Join(";", listaColumnas));

                        // 5. GENERAR FILAS: Recorremos cada fila de datos del DataGridView
                        foreach (DataGridViewRow fila in dgvEstados.Rows)
                        {
                            // Omitimos la fila en blanco automática de inserción que Windows Forms genera al final si existe
                            if (fila.IsNewRow) continue;

                            List<string> celdasFila = new List<string>();
                            foreach (DataGridViewCell celda in fila.Cells)
                            {
                                // Extraemos el valor de la celda de forma segura, convirtiéndolo a texto y limpiando nulos
                                string valorCelda = celda.Value != null ? celda.Value.ToString() : string.Empty;

                                // Reemplazamos posibles puntos y comas internos del texto para no romper la estructura de las columnas del CSV
                                valorCelda = valorCelda.Replace(";", " ");
                                // Reemplazamos saltos de línea internos si los hubiera por espacios comunes
                                valorCelda = valorCelda.Replace(Environment.NewLine, " ");

                                celdasFila.Add(valorCelda);
                            }
                            // Unimos las celdas de esta fila con punto y coma y la inyectamos al constructor de texto
                            constructorTexto.AppendLine(string.Join(";", celdasFila));
                        }

                        // 6. ESCRITURA FÍSICA: Guardamos todo el texto acumulado en el archivo físico seleccionado por el usuario
                        // System.Text.Encoding.UTF8 asegura que las tildes, la 'ñ' y caracteres especiales de Costa Rica se lean perfecto en Excel
                        System.IO.File.WriteAllText(asistenteGuardado.FileName, constructorTexto.ToString(), System.Text.Encoding.UTF8);

                        // 7. Notificación de éxito al operador de la farmacia
                        MessageBox.Show("¡El archivo ha sido exportado y guardado correctamente de forma exitosa!", "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                // Si ocurre un bloqueo de permisos de Windows o el archivo está abierto, intercepta la excepción
                MessageBox.Show("Ocurrió un inconveniente técnico al intentar exportar el reporte: " + ex.Message, "Error de Exportación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Evento gatillado al pulsar el botón "Nuevo" para ingresar registros



        #region Funciones Botones

        //Evento para llamar el formulario AgregarModificar para agregar un nuevo registro
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            // Instanciamos el formulario secundario en modo "AGREGAR" inyectando un valor null en el objeto de datos
            EstadoAgregarModificar frm = new EstadoAgregarModificar("AGREGAR", null);

            // ShowDialog detiene y congela el foco en la ventana emergente imposibilitando tocar la ventana de atrás
            frm.ShowDialog();

            // Una vez que el usuario cierra el mantenimiento tras guardar, se ejecuta el refresco automático de la tabla
            CargarDataGridEstados();
        }

        // Forzar recarga manual de la cuadrícula al presionar el botón actualizar de la interfaz
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDataGridEstados();
        }

        // Evento ejecutado al seleccionar un estado preexistente y dar clic en el control "Editar"
        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Validación preventiva de seguridad: comprueba si el usuario realmente dio clic sobre alguna fila del grid
            if (dgvEstados.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un estado de la lista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mapeamos los valores específicos almacenados en las celdas de la fila seleccionada a un objeto DAL temporal
            EstadosDAL obj_EstadoDal = new EstadosDAL();
            obj_EstadoDal.IdEstado = Convert.ToByte(dgvEstados.CurrentRow.Cells["IdEstado"].Value);
            obj_EstadoDal.Entidad = dgvEstados.CurrentRow.Cells["Entidad"].Value.ToString();
            obj_EstadoDal.CodigoEstado = dgvEstados.CurrentRow.Cells["CodigoEstado"].Value.ToString();
            obj_EstadoDal.NombreEstado = dgvEstados.CurrentRow.Cells["NombreEstado"].Value.ToString();
            obj_EstadoDal.EsActivo = Convert.ToBoolean(dgvEstados.CurrentRow.Cells["EsActivo"].Value);

            // Instanciamos el formulario secundario en modo "AGREGAR" inyectando un valor null en el objeto de datos
            EstadoAgregarModificar estadoAgregarModificarPL = new EstadoAgregarModificar("MODIFICAR", obj_EstadoDal);
            estadoAgregarModificarPL.ShowDialog();

            // Sincroniza y recarga el grid principal para evidenciar instantáneamente los cambios guardados
            CargarDataGridEstados();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            ExportarEstadosAExcel();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea Salir?",
                                 "Confirmación",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _permitirCerrar = true;
                this.Close();

                frmMenuMantenimiento menuMantenimiento = new frmMenuMantenimiento();
                menuMantenimiento.ShowDialog();
                
            }
        }

        #endregion

        #region Funciones Textbox
        // Evento interactivo de filtrado reactivo: responde instantáneamente a cada cambio de texto en la barra
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // ¡LÍNEA CRÍTICA!: Si el texto actual es el placeholder gris, salimos inmediatamente del método.
            // Esto evita que el sistema intente buscar la frase "Ingrese código o nombre..." en SQL Server.
            if (txtBuscar.Text == "Ingrese código o nombre...") return;

            ConexionBaseDatosDal obj_BD = new ConexionBaseDatosDal();

            // Evaluamos si el cuadro de texto se encuentra limpio o vacío
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                // Si borró los filtros, reestablece la cuadrícula cargando todos los estados del servidor
                obj_Estados_BLL.ListarEstados(obj_BD);
            }
            else
            {
                // Si contiene caracteres válidos, invoca la lógica de filtrado pasándole la cadena limpia (.Trim())
                obj_Estados_BLL.FiltrarEstados(obj_BD, txtBuscar.Text.Trim());
            }

            if (!obj_BD.TieneError)
            {
                // Desvincula orígenes previos para limpiar la memoria gráfica del control
                dgvEstados.DataSource = null;
                // Inyecta la tabla resultante ("Estados") de forma segura al origen de datos
                dgvEstados.DataSource = obj_BD.DataSetResultados.Tables[obj_BD.NombreTabla];

                // CORRECCIÓN REQUERIMIENTO: Mantiene el conteo dinámico actualizado en tiempo real según el filtro activo
                lblCantidad.Text = obj_BD.DataSetResultados.Tables["Estados"].Rows.Count.ToString();
            }
            else
            {
                dgvEstados.DataSource = null;
                MessageBox.Show($"Ocurrió un inconveniente al realizar la búsqueda: {obj_BD.MensajeError}",
                                "Error de Búsqueda",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
        
        private void txtBuscar_Leave(object sender, EventArgs e)
        {
            // Validamos si el usuario no escribió absolutamente nada, o si solo dejó espacios en blanco
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                // Al estar vacía, volvemos a colocar el texto informativo de ayuda
                txtBuscar.Text = "Ingrese código o nombre...";

                // Restauramos el color gris para indicar visualmente que vuelve a ser un placeholder
                txtBuscar.ForeColor = Color.Gray;
            }
        }

        private void txtBuscar_Enter(object sender, EventArgs e)
        {
            // Validamos si el texto que está adentro es exactamente el mensaje sugerido por defecto
            if (txtBuscar.Text == "Ingrese código o nombre...")
            {
                // Limpiamos por completo la caja de texto para que el usuario pueda escribir libremente
                txtBuscar.Text = string.Empty;

                // Cambiamos el color de la letra a negro (o el color por defecto) para que su escritura sea legible
                txtBuscar.ForeColor = Color.Black;
            }
        }

        #endregion

        // Evento para evitar que el usuario le de click al botón X en la esquina superior derecha
        private void EstadoListarPL_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_permitirCerrar && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // Cancela el cierre
                MessageBox.Show("No puede cerrar la ventana desde este boton",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }

        }
    }
}
