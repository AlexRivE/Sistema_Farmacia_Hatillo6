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

namespace FarmaciaHatillo6_PL.Generales.Menu
{
    public partial class    PantallaPrincipalMenu : Form
    {
        private bool _permitirCerrar = false;

        public PantallaPrincipalMenu()
        {
            InitializeComponent();
            // Asociamos el evento Load del formulario a nuestro método de control
            this.Load += new System.EventHandler(this.PantallaPrincipalMenu_Load);
        }

        private void PantallaPrincipalMenu_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = SesionUsuarioDal.NombreEmpleado.ToString() + " " + SesionUsuarioDal.Apellido1Empleado.ToString() + " " + SesionUsuarioDal.Apellido2Empleado.ToString();
            lblPuesto.Text = SesionUsuarioDal.NombreTipoEmpleadoPuesto.ToString();


            //Aplicar restricciones basándonos en las reglas del negocio y base de datos


            //1.Botón Ventas: Visible si tiene el módulo 'Ventas'
            //btnVentasFacturacion.Visible = SesionUsuarioDal.TienePermiso("Ventas");

            //2.Botón Inventario: Visible si tiene el módulo 'Inventario'
            //btnInventario.Visible = SesionUsuarioDal.TienePermiso("Inventario");

            //3.Botón Compras: Visible si tiene el módulo 'Compras'
            //btnCompras.Visible = SesionUsuarioDal.TienePermiso("Compras");

            //4.Botón Cierre de Caja: Visible si tiene el módulo 'Cierre de cajas'
            //btnCierreCaja.Visible = SesionUsuarioDal.TienePermiso("Cierre de cajas");

            //5.Botón Reportes: Visible si tiene el módulo 'Reportes'
            //btnReportes.Visible = SesionUsuarioDal.TienePermiso("Reportes");

            //6.Botón Mantenimiento: Es un botón compuesto en tu lógica.
            // Se mostrará si el usuario posee CUALQUIERA de los permisos de catálogos básicos.
            //btnMantenimiento.Visible = SesionUsuarioDal.TienePermiso("Mantenimiento Clientes") ||
            //                           SesionUsuarioDal.TienePermiso("Mantenimiento Tipo de Pagos") ||
            //                           SesionUsuarioDal.TienePermiso("Mantenimiento Ventas");

            //7.Botón Configuración del Sistema: Visible si posee 'Mantenimiento Permisos' o 'Mantenimiento Usuarios'
            //btnConfiguracionSistema.Visible = SesionUsuarioDal.TienePermiso("Mantenimiento Permisos") ||
            //                                  SesionUsuarioDal.TienePermiso("Mantenimiento Usuarios");
        }

        private void btnMantenimiento_Click(object sender, EventArgs e)
        {
            Catalogos_y_Mantenimientos.frmMenuMantenimiento menuMantenimiento = new Catalogos_y_Mantenimientos.frmMenuMantenimiento();

            this.Hide();
            menuMantenimiento.ShowDialog();
        }

        private void btnCambiarUsuario_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea cambiar de usuario?",
                                 "Confirmación",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SesionUsuarioDal.CerrarSesion();
                _permitirCerrar = true;
                this.Close();
                Generales.Login.FrmLogin FrmLogin = new Generales.Login.FrmLogin();
                FrmLogin.ShowDialog();

            }
        }

        private void PantallaPrincipalMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_permitirCerrar && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // Cancela el cierre
                MessageBox.Show("No puedes cerrar la ventana desde aquí.");
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea cambiar de usuario?",
                                 "Confirmación",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SesionUsuarioDal.CerrarSesion();
                _permitirCerrar = true;
                this.Close();
                Generales.Login.FrmLogin FrmLogin = new Generales.Login.FrmLogin();
                FrmLogin.ShowDialog();
            }
        }
    }
}
