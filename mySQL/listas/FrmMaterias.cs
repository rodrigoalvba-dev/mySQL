using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using mySQL.clases;
namespace mySQL.listas
{
    public partial class FrmMaterias : Form
    {
        datos datos = new datos(); 
        DataSet ds = new DataSet();
        public FrmMaterias()
        {
            InitializeComponent();
        }

        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmMaterias_Load(object sender, EventArgs e)
        {
            try { 
            ds=datos.ejecutar("SELECT * FROM escuela.materia");

            }catch
            (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
             dataGridView1.DataSource = ds.Tables[0];
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
