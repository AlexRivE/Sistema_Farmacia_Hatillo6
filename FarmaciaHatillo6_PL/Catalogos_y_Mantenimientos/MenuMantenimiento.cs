using FarmaciaHatillo6_PL.Catalogos_y_Mantenimientos.Listar;
using FarmaciaHatillo6_PL.Generales.Menu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmaciaHatillo6_PL.Catalogos_y_Mantenimientos
{
    public partial class frmMenuMantenimiento : Form
    {

        private bool _permitirCerrar = false;
        public frmMenuMantenimiento()
        {
            InitializeComponent();
        }
        
        #region Generales
        private void btnGenerales_Click(object sender, EventArgs e)
        {
            tbcModulos.SelectedTab = tbpGenerales;
            lblTitulopg.Text = "Generales";
        }

        private void btnEstado_Click(object sender, EventArgs e)
        {
            Catalogos_y_Mantenimientos.Listar.EstadoListarPL EstadoListarPL = new Catalogos_y_Mantenimientos.Listar.EstadoListarPL();
            this.Hide();
            EstadoListarPL.ShowDialog();
        }
                   
        private void btnGenero_Click(object sender, EventArgs e)
        {
            Catalogos_y_Mantenimientos.Listar.GeneroListarPL GeneroListarPL = new Catalogos_y_Mantenimientos.Listar.GeneroListarPL();
            this.Hide();
            GeneroListarPL.ShowDialog();
        }

        #endregion


        private void frmMenuMantenimiento_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_permitirCerrar && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // Cancela el cierre
                MessageBox.Show("No puedes cerrar la ventana desde aquí.");
            }
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea Salir?",
                                 "Confirmación",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _permitirCerrar = true;
                this.Close();
                PantallaPrincipalMenu pantallaPrincipalMenu = new PantallaPrincipalMenu();
                pantallaPrincipalMenu.ShowDialog();
            }
        }

        private void btnPais_Click(object sender, EventArgs e)
        {
            PaisListarPL paisListarPL = new PaisListarPL();
            this.Hide();
            paisListarPL.ShowDialog();
        }

        private void btnProvincia_Click(object sender, EventArgs e)
        {
            ProvinciaListarPL provinciaListarPL = new ProvinciaListarPL();
            this.Hide();
            provinciaListarPL.ShowDialog();
        }

        private void btnCanton_Click(object sender, EventArgs e)
        {
            CantonListarPL cantonListarPL = new CantonListarPL();
            this.Hide();
            cantonListarPL.ShowDialog();
        }

        private void btnDistrito_Click(object sender, EventArgs e)
        {
            DistritoListarPL distritoListarPL = new DistritoListarPL();
            this.Hide();
            distritoListarPL.ShowDialog();
        }
    }
}
