using FarmaciaHatillo6_BLL;
using FarmaciaHatillo6_DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmaciaHatillo6_PL.Catalogos_y_Mantenimientos.AgregarModificar
{
    public partial class PaisAgregarModificarPL : Form
    {
        // Variables internas de control para retener la parametrización de inicialización de la pantalla
        private string _accion;
        private PaisBLL obj_PaisBLL;
        private PaisDAL obj_PaisDAL;
        private bool _permiteCerrar = false;

        public PaisAgregarModificarPL(string accion, PaisDAL estado)
        {
            InitializeComponent();
            this._accion = accion;    // Almacena el modo de apertura ("AGREGAR" o "MODIFICAR") en la variable interna
            this.obj_PaisDAL = estado;  // Almacena la referencia física del estado cargado (puede ser null al agregar)
        }

        private void PaisAgregarModificarPL_Load(object sender, EventArgs e)
        {
            if (_accion== "AGREGAR")
            {
                // Al ser un nuevo registro, las cajas de texto inician vacias
                txtPais.Text = string.Empty;
                txtCodigoIso2.Text = string.Empty;
                txtCodigoIso3.Text = string.Empty;
                txtCodigoTelefono.Text = string.Empty;
                rdbActivo.Checked = true;
                rdbInactivo.Checked = false;

                // Al ser un nuevo registro, las cajas de texto inician habilitadas y el RadioButton inhabilitado
                txtPais.Enabled = true;
                txtCodigoIso2.Enabled = true;
                txtCodigoIso3.Enabled = true;
                txtCodigoTelefono.Enabled = true;

                rdbActivo.Enabled = false;
                rdbInactivo.Enabled = false;
            }
            else if (_accion == "MODIFICAR")
            {
                // Al ser un nuevo registro, las cajas de texto inician vacias
                txtPais.Text = obj_PaisDAL.NombrePais;
                txtCodigoIso2.Text = obj_PaisDAL.CodigoIso2.ToString();
                txtCodigoIso3.Text = obj_PaisDAL.CodigoIso3.ToString();
                txtCodigoTelefono.Text = obj_PaisDAL.CodigoTelefono;

                if (obj_PaisDAL.EstadoPais == true)
                {
                    rdbActivo.Checked = true;
                }
                else
                {
                    rdbInactivo.Checked = false;
                }
                
                // Al ser un registro editable, las cajas de texto inician habilitadas
                // y el RadioButton habilitado listo para ser modificado
                txtPais.Enabled = true;
                txtCodigoIso2.Enabled = true;
                txtCodigoIso3.Enabled = true;
                txtCodigoTelefono.Enabled = true;

                rdbActivo.Enabled = true;
                rdbInactivo.Enabled = true;
            }
        }
    }
}
