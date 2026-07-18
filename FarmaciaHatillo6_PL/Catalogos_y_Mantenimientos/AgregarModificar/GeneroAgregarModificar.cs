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
    public partial class GeneroAgregarModificar : Form
    {
        // Variables internas de control para retener la parametrización de inicialización de la pantalla
        private string _accion;
        private GenerosDAL _generosDAL;
        private GenerosBLL obj_Generos_BLL = new GenerosBLL();
        private bool _permitirCerrar = false;
        // Obliga a la pantalla origen a especificar la operación a realizar y el objeto de datos
        public GeneroAgregarModificar(string accion, GenerosDAL estado)
        {
            InitializeComponent();
            this._accion = accion;  // Almacena el modo de apertura ("AGREGAR" o "MODIFICAR") en la variable interna
            this._generosDAL = estado;  // Almacena la referencia física del estado cargado (puede ser null al agregar)
        }

        // Método que se encarga de vaciar o llenar de datos los txt, si el usuario le doy click Agregar o Editar
        private void GeneroAgregarModificar_Load(object sender, EventArgs e)
        {
            //Condicional para verificar si el usuario le dio click a Agregar o Editar
            if (_accion=="AGREGAR")
            {
                // Configura los label para que haga referencia al catalogo de género
                this.Text = "Agregar nuevo género";
                lblSubtitulo.Text = "Agregar Género";
                lblSubtitulo2.Text = "Complete la información para registrar un nuevo género";

                // Vacía las cajas de texto
                txtGenero.Text = string.Empty;

            }
            else if (_accion== "MODIFICAR" && _generosDAL != null)
            {
                // Configura los label para que haga referencia al catalogo de género
                this.Text = "Editar género";
                lblSubtitulo.Text = "Editar Género";
                lblSubtitulo2.Text = "Edite la información del estado seleccionado";

                // Llena las cajas de texto con la información seleccionada
                txtGenero.Text =_generosDAL.NombreGenero;

                // Habilita las cajas de texto para poder modificar
                txtGenero.Enabled = true;
            }
        }

        // Evento para guardar y modificar datos Generos
        private void btnGuardaryActualizar_Click(object sender, EventArgs e)
        {
            ConexionBaseDatosDal obj_BD = new ConexionBaseDatosDal();
            bool resultado = false;

            if (_accion == "AGREGAR")
            {
                // Verifica si la caja de texto está vacía o no
                if (string.IsNullOrEmpty(txtGenero.Text))
                {

                    MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Campos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Creación del puente a la capa de datos de Genero
                GenerosDAL generosDAL = new GenerosDAL();

                // Inyectamos la nueva información contenida en la caja de texto
                generosDAL.NombreGenero=txtGenero.Text.Trim();


                resultado = obj_Generos_BLL.InsertarGeneros(obj_BD, generosDAL);
            }
            else if (_accion == "MODIFICAR")
            {

                // Verifica si la caja de texto está vacía o no
                if (string.IsNullOrEmpty(txtGenero.Text))
                {

                    MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Campos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Creación del puente a la capa de datos de Genero
                GenerosDAL generosDAL = new GenerosDAL();

                // Sin esta línea, el stored procedure no sabría cuál fila actualizar y la operación fallaría silenciosamente.
                generosDAL.IdGenero = _generosDAL.IdGenero;

                // Inyectamos la nueva información contenida en la caja de texto
                generosDAL.NombreGenero = txtGenero.Text.Trim();


                resultado = obj_Generos_BLL.ModificarGenero(obj_BD, generosDAL);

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
                GeneroListarPL generoListarPL = new GeneroListarPL();
                generoListarPL.ShowDialog();

            }
        }
    }
}
