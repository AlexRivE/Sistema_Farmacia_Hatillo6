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

namespace FarmaciaHatillo6_PL.Generales.Login
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnInicioSesion_Click(object sender, EventArgs e)
        {
            // 1. Validaciones básicas de interfaz de usuario
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Por favor, complete el usuario y la contraseña.", "Campos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Instanciar entidades de transporte de datos y de negocio
            ConexionBaseDatosDal obj_BD = new ConexionBaseDatosDal();
            UsuariosDAL obj_Usuario_DAL = new UsuariosDAL();
            UsuariosBLL obj_Usuario_BLL = new UsuariosBLL();

            // 3. Mapear las entradas de texto a las propiedades de la DAL
            obj_Usuario_DAL.NombreUsuario = txtUsuario.Text.Trim();
            obj_Usuario_DAL.HashContrasena = txtContrasena.Text; // Nota: En producción debe procesarse con Hash

            // 4. Invocar la verificación de la capa lógica
            bool loginExitoso = obj_Usuario_BLL.Login_Usuario(obj_BD, obj_Usuario_DAL);

            if (loginExitoso)
            {
                MessageBox.Show($"¡Bienvenido(a) al sistema, {SesionUsuarioDal.NombreEmpleado}!", "Acceso Autorizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // INSTANCIA DE LA PANTALLA PRINCIPAL
                // Creamos el objeto del formulario utilizando su espacio de nombres original
                FarmaciaHatillo6_PL.Generales.Menu.PantallaPrincipalMenu frmMenu = new FarmaciaHatillo6_PL.Generales.Menu.PantallaPrincipalMenu();

                // Mostramos la pantalla principal del menú
                frmMenu.Show();

                // Ocultamos el formulario de login para que no quede detrás estorbando
                this.Hide();
            }
            else
            {
                // Validar si la falla fue por un error interno de red/SQL o credenciales erróneas
                if (obj_BD.TieneError)
                {
                    MessageBox.Show($"Ocurrió un inconveniente con el servidor de datos: {obj_BD.MensajeError}", "Error Técnico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
                else
                {
                    MessageBox.Show("El nombre de usuario o la contraseña son incorrectos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            }
        }

        private void pcbIniciarSesion_Click(object sender, EventArgs e)
        {
            // 1. Validaciones básicas de interfaz de usuario
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Por favor, complete el usuario y la contraseña.", "Campos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Instanciar entidades de transporte de datos y de negocio
            ConexionBaseDatosDal obj_BD = new ConexionBaseDatosDal();
            UsuariosDAL obj_Usuario_DAL = new UsuariosDAL();
            UsuariosBLL obj_Usuario_BLL = new UsuariosBLL();

            // 3. Mapear las entradas de texto a las propiedades de la DAL
            obj_Usuario_DAL.NombreUsuario = txtUsuario.Text.Trim();
            obj_Usuario_DAL.HashContrasena = txtContrasena.Text; // Nota: En producción debe procesarse con Hash

            // 4. Invocar la verificación de la capa lógica
            bool loginExitoso = obj_Usuario_BLL.Login_Usuario(obj_BD, obj_Usuario_DAL);

            if (loginExitoso)
            {
                MessageBox.Show($"¡Bienvenido(a) al sistema, {SesionUsuarioDal.NombreEmpleado}!", "Acceso Autorizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // INSTANCIA DE LA PANTALLA PRINCIPAL
                // Creamos el objeto del formulario utilizando su espacio de nombres original
                FarmaciaHatillo6_PL.Generales.Menu.PantallaPrincipalMenu frmMenu = new FarmaciaHatillo6_PL.Generales.Menu.PantallaPrincipalMenu();

                // Mostramos la pantalla principal del menú
                frmMenu.Show();

                // Ocultamos el formulario de login para que no quede detrás estorbando
                this.Hide();
            }
            else
            {
                // Validar si la falla fue por un error interno de red/SQL o credenciales erróneas
                if (obj_BD.TieneError)
                {
                    MessageBox.Show($"Ocurrió un inconveniente con el servidor de datos: {obj_BD.MensajeError}", "Error Técnico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
                else
                {
                    MessageBox.Show("El nombre de usuario o la contraseña son incorrectos.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Desea Salir?",
                                "Confirmación",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

    }
}
