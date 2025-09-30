using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaControlador_Menu;

namespace CapaVista_Menu
{
    public partial class mantenimiento : Form
    {
        mantenimiento controlador = new mantenimiento();
        int bodegaactual = -1;
        public mantenimiento()
        {
            InitializeComponent();
        }

        private void mantenimiento_Load(object sender, EventArgs e)
        {

        }
    }
}
