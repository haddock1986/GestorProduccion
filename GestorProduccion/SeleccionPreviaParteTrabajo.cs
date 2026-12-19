using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestorProduccion
{
    public partial class SeleccionPreviaParteTrabajo : Form
    {
        public SeleccionPreviaParteTrabajo()
        {
            InitializeComponent();
            ListaTrabajadores();
        }

        private void ListaTrabajadores()
        {
            try
            {
                VPpal.conn.Open();
                List<string> listaTrabajadores = new List<string>();
                SqlCommand cmd = new SqlCommand("SELECT * FROM trabajadores", VPpal.conn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    listaTrabajadores.Add(dr["nombre"] + "," + dr["apellido1"] + "," + dr["apellido2"]);
                }
                cbTrabajador.DataSource = listaTrabajadores;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                VPpal.conn.Close();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ModificarParteTrabajo modificarParteTrabajo = new ModificarParteTrabajo();
            modificarParteTrabajo.fecha = dtpFecha.Text;
            modificarParteTrabajo.Trabajador = cbTrabajador.Text;
            modificarParteTrabajo.Show();
        }
    }
}
