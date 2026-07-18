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
using FarmaciaHatillo6_PL.Catalogos_y_Mantenimientos.Listar;

namespace FarmaciaHatillo6_PL.Catalogos_y_Mantenimientos.AgregarModificar
{
    // Formulario secundario operativo de mantenimiento. Ejecuta altas e incorporaciones o modificaciones del catálogo.
    public partial class EstadoAgregarModificar : Form
    {
        // Variables internas de control para retener la parametrización de inicialización de la pantalla
        private string _accion;
        private EstadosDAL _estadoDAL;
        private EstadosBLL obj_Estados_BLL = new EstadosBLL();
        private bool _permitirCerrar = false;

        // Constructor especializado: obliga a la pantalla origen a especificar la operación a realizar y el objeto de datos
        public EstadoAgregarModificar(string accion, EstadosDAL estado)
        {
            InitializeComponent();
            this._accion = accion;    // Almacena el modo de apertura ("AGREGAR" o "MODIFICAR") en la variable interna
            this._estadoDAL = estado;  // Almacena la referencia física del estado cargado (puede ser null al agregar)
        }

        // Método de carga gráfica encargado de moldear el comportamiento de los controles de UI según las reglas del negocio
        private void EstadoAgregarModificar_Load(object sender, EventArgs e)
        {
            if (_accion == "AGREGAR")
            {
                // Configura los label para que haga referencia al catalogo de género
                this.Text = "Agregar Nuevo Estado";
                lblSubtitulo.Text = "Agregar Estado";
                lblSubtitulo2.Text = "Complete la información para registrar un nuevo estado";

                // Habilita las cajas de texto
                txtEntidad.Enabled = true;
                txtCodigoEstado.Enabled = true;
                txtNombreEstado.Enabled = true;

                // Vacía las cajas de texto
                txtEntidad.Text = string.Empty;
                txtCodigoEstado.Text = string.Empty;
                txtNombreEstado.Text = string.Empty;

                // El CheckBox inicializa activado por y bloqueado para evitar algún cambio
                chkEstaActivo.Checked = true;
                chkEstaActivo.Enabled = false;
            }
            else if (_accion == "MODIFICAR" && _estadoDAL != null)
            {
                // Configuración para la actualización o edición de un registro preexistente
                this.Text = "Editar Estado";

                lblSubtitulo.Text = "Editar Estado";
                lblSubtitulo2.Text = "Edite la información del estado seleccionado";
                // Vuelca los atributos de la fila seleccionada sobre las cajas de texto correspondientes de la pantalla
                txtEntidad.Text = _estadoDAL.Entidad;
                txtCodigoEstado.Text = _estadoDAL.CodigoEstado;
                txtNombreEstado.Text = _estadoDAL.NombreEstado;
                chkEstaActivo.Checked = _estadoDAL.EsActivo;

                // CORRECCIÓN CRÍTICA REQUERIMIENTO: Habilitamos los 3 cuadros de texto y el Check para edición plena
                txtEntidad.Enabled = true;
                txtCodigoEstado.Enabled = true;
                txtNombreEstado.Enabled = true;
                chkEstaActivo.Enabled = true; // El check queda disponible para conmutar borrados lógicos del estado
            }
        }

        // Evento que procesa la validación final del formulario y gatilla la persistencia de datos en SQL Server
        private void btnGuardaryActualizar_Click(object sender, EventArgs e)
        {
            ConexionBaseDatosDal obj_BD = new ConexionBaseDatosDal();
            bool resultado = false;

            if (_accion == "AGREGAR")
            {
                // Validaciones básicas obligatorias del formulario para evitar excepciones por nulos desde SQL Server
                if (string.IsNullOrWhiteSpace(txtEntidad.Text) ||
                    string.IsNullOrWhiteSpace(txtCodigoEstado.Text) ||
                    string.IsNullOrWhiteSpace(txtNombreEstado.Text))
                {
                    MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Campos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    // Empaqueta los textos ingresados por el usuario eliminando espacios a los extremos (.Trim())
                    EstadosDAL nuevoEstado = new EstadosDAL();
                    nuevoEstado.Entidad = txtEntidad.Text.Trim();
                    nuevoEstado.CodigoEstado = txtCodigoEstado.Text.Trim();
                    nuevoEstado.NombreEstado = txtNombreEstado.Text.Trim();

                    // Llama al hilo lógico de inserción de la BLL pasándole la configuración construida
                    resultado = obj_Estados_BLL.InsertarEstado(obj_BD, nuevoEstado);
                }
            }
            else if (_accion == "MODIFICAR")
            {
                // Validaciones obligatorias de datos en edición
                if (string.IsNullOrWhiteSpace(txtEntidad.Text) ||
                    string.IsNullOrWhiteSpace(txtCodigoEstado.Text) ||
                    string.IsNullOrWhiteSpace(txtNombreEstado.Text))
                {
                    MessageBox.Show("Los campos modificados no pueden quedar vacíos.", "Campos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                EstadosDAL estadoModificado = new EstadosDAL();

                // Sin esta línea, el stored procedure no sabría cuál fila actualizar y la operación fallaría silenciosamente.
                estadoModificado.IdEstado = _estadoDAL.IdEstado;

                // Recolecta los nuevos valores ingresados por el usuario en la interfaz gráfica
                estadoModificado.Entidad = txtEntidad.Text.Trim();
                estadoModificado.Entidad = txtEntidad.Text.Trim();
                estadoModificado.CodigoEstado = txtCodigoEstado.Text.Trim();
                estadoModificado.NombreEstado = txtNombreEstado.Text.Trim();
                estadoModificado.EsActivo = chkEstaActivo.Checked;

                resultado = obj_Estados_BLL.ModificarEstado(obj_BD, estadoModificado);
            }

            // Evalúa el éxito de la transacción basándose en la respuesta booleana devuelta por la arquitectura
            if (resultado)
            {
                MessageBox.Show("Transacción ejecutada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Cierra de forma inmediata el formulario liberando recursos de la memoria RAM
            }
            else
            {
                // Si la bandera retorna false, expone el motivo técnico capturado en el objeto DAL genérico
                MessageBox.Show($"Ocurrió un error en la base de datos: {obj_BD.MensajeError}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea Cerrar la pantalla?",
                                 "Confirmación",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _permitirCerrar = true;
                this.Close();
                EstadoListarPL estadoListarPL = new EstadoListarPL();
                estadoListarPL.ShowDialog();

            }
        }
    }
}
