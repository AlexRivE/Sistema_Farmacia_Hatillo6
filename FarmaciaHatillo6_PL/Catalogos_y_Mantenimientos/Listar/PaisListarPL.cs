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
    public partial class PaisListarPL : Form
    {
        // Creación del puenta hacia la capa de negocios PaisBLL
        private PaisBLL obj_PaisBLL = new PaisBLL();
        private bool _permitirCerrar = false;

        public PaisListarPL()
        {
            InitializeComponent();
        }

        private void PaisListarPL_Load(object sender, EventArgs e)
        {

        }

        // Método encargado de cargar los datos al datagrid Pais
        private void CargarDatosPais()
        {
            //Creamos el puente de conexion a la capa de Datos de ConexionBDdal
            ConexionBaseDatosDal obj_BD = new ConexionBaseDatosDal();

            //Llamamos al metodo ListarPais de la capa de negocio PaisBLL
            obj_PaisBLL.ListarPais(obj_BD);

            //Consulta si el objeto BD tiene un error
            if (!obj_BD.TieneError)
            {
                //Al no tener un error, llena el datagrid con los datos de Pais
                dgvPais.DataSource = obj_BD.DataSetResultados.Tables["Pais"];

                // Cambia el texto cantidad, por la cantidad de registros que tenga la tabla Pais
                lblCantidad.Text = obj_BD.DataSetResultados.Tables["Pais"].Rows.Count.ToString();
            }
            else
            {
                obj_BD.TieneError = true;
                // Si la conexión o el procedimiento falló, bloquea el grid por seguridad y despliega la alerta descriptiva
                MessageBox.Show($"Error al cargar datos: {obj_BD.MensajeError}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PaisAgregarModificarPL paisAgregarModificarPL = new PaisAgregarModificarPL("AGREGAR", null);
            paisAgregarModificarPL.Show();
            CargarDatosPais();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPais.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un estado de la lista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mapeamos los valores específicos almacenados en las celdas de la fila seleccionada a un objeto DAL temporal
            PaisDAL obj_PaisDAL = new PaisDAL();
            obj_PaisDAL.NombrePais = dgvPais.CurrentRow.Cells["NombrePais"].Value.ToString();
            obj_PaisDAL.CodigoIso2 = Convert.ToChar(dgvPais.CurrentRow.Cells["Codigo_iso_2"].Value.ToString());
            obj_PaisDAL.CodigoIso3 = Convert.ToChar(dgvPais.CurrentRow.Cells["Codigo_iso_3"].Value.ToString());
            obj_PaisDAL.CodigoTelefono = dgvPais.CurrentRow.Cells["CodigoTelefono"].Value.ToString();
            obj_PaisDAL.EstadoPais = Convert.ToBoolean(dgvPais.CurrentRow.Cells["EstadoPais"].Value);

            PaisAgregarModificarPL paisAgregarModificarPL = new PaisAgregarModificarPL("MODIFICAR", null);
            paisAgregarModificarPL.Show();
            CargarDatosPais();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatosPais();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea salir de la interfaz Listar País", 
                                "Validación", 
                                MessageBoxButtons.YesNo, 
                                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _permitirCerrar = true;
                this.Close();
                frmMenuMantenimiento MenuMantenimiento = new frmMenuMantenimiento();
                MenuMantenimiento.ShowDialog();
            }
        }

        private void PaisListarPL_FormClosing(object sender, FormClosingEventArgs e)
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
