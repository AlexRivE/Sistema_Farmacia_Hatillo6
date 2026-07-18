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
    // Formulario principal encargado de listar el catálogo de generos y administrar las operaciones de búsqueda.
    public partial class    GeneroListarPL : Form
    {
        // Creación del puente a la capa de negocio de Generos
        private GenerosBLL obj_Genero_BLL = new GenerosBLL();
        private bool _permitirCerrar = false;
        public GeneroListarPL()
        {
            InitializeComponent();
        }

        // Evento que se ejecuta al abrir el formulario
        private void GeneroListarPL_Load(object sender, EventArgs e)
        {
            CargarDataGridGeneros();
        }

        // Metodo que se encarga de cargar los datos de la tabla Genero en el dgvGenero
        public void CargarDataGridGeneros()
        {
            // Creamos el puento de conexión a la capa de datos de ConexionBDDALL
            ConexionBaseDatosDal obj_BD = new ConexionBaseDatosDal();

            // Llamamos al metodo ListaGenero de la capa de negocio de GenerosBLL
            obj_Genero_BLL.ListarGeneros(obj_BD);

            // Consulta si el objeto con la variable TieneError, contiene un error
            if (!obj_BD.TieneError)
            {
                // Llena el datagridview con los datos contenidos en el DataSetResultados
                dgvGenero.DataSource = obj_BD.DataSetResultados.Tables["Generos"];

                // Cuenta la cantidad de filas que tiene la tabla generos y la pinta en el lblCantidad
                lblCantidad.Text = obj_BD.DataSetResultados.Tables["Generos"].Rows.Count.ToString();
            }

            else
            {
                MessageBox.Show($"Error al cargar los datos: { obj_BD.MensajeError}","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        //Evento para llamar el formulario AgregarModificar para agregar un nuevo registro
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            // Instanciamos el formulario secundario en modo "AGREGAR" inyectando un valor null en el objeto de datos
            GeneroAgregarModificar generoAgregarModificar = new GeneroAgregarModificar("AGREGAR", null);

            // ShowDialog detiene y congela el foco en la ventana emergente imposibilitando tocar la ventana de atrás
            generoAgregarModificar.ShowDialog();

            // Una vez que el usuario cierra el mantenimiento tras guardar, se ejecuta el refresco automático de la tabla
            CargarDataGridGeneros();

        }

        // Evento ejecutado al seleccionar un estado preexistente y dar clic en el control "Editar"
        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Valida si el usuario seleccionó una fila del gridview para editar
            if (dgvGenero.CurrentRow== null)
            {
                MessageBox.Show("Por favor, seleccione un estado de la lista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            // Mapeamos los valores específicos almacenados en las celdas de la fila seleccionada a un objeto DAL temporal
            GenerosDAL obj_GenerosDal = new GenerosDAL();
            obj_GenerosDal.IdGenero = Convert.ToByte(dgvGenero.CurrentRow.Cells["IdGenero"].Value);
            obj_GenerosDal.NombreGenero = dgvGenero.CurrentRow.Cells["NombreGenero"].Value.ToString();

            // Instanciamos el formulario secundario en modo "AGREGAR" inyectando un valor null en el objeto de datos
            GeneroAgregarModificar generoAgregarModificar = new GeneroAgregarModificar("MODIFICAR", obj_GenerosDal);

            // Sincroniza y recarga el grid principal para evidenciar instantáneamente los cambios guardados
            generoAgregarModificar.ShowDialog();
            CargarDataGridGeneros();

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDataGridGeneros();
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

                // Sincroniza y recarga el grid principal para evidenciar instantáneamente los cambios guardados
                menuMantenimiento.ShowDialog();
            }
        }

        // Evento para evitar que el usuario le de click al botón X en la esquina superior derecha
        private void GeneroListarPL_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_permitirCerrar && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // Cancela el cierre
                MessageBox.Show("No puedes cerrar la ventana desde aquí.");
            }
        }
    }
}
