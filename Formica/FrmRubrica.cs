using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Formica
{
    public partial class FrmRubrica : Form
    {
        public FrmRubrica()
        {
            InitializeComponent();
        }

        private void FrmRubrica_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = Utility.TitoloFinestra;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
