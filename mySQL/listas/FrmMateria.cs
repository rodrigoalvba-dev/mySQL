using mySQL.clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace mySQL.listas
{
    public partial class FrmMateria : Form
    {
        datos dt = new datos();
        public FrmMateria()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool resultado = dt.ejecutarComando($"INSERT INTO escuela.materia (MAterias CVE) "+$"VALUES ('{textBox1.Text}','{textBox2.Text}')");

        }
    }
}
