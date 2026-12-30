using System;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btningresar_Click(object sender, EventArgs e)
        {
            Hide();

            try
            {
                using (var demo = new menuusarioo())
                {
                    demo.ShowDialog();
                }
            }
            finally
            {
                Show();
                btningresar.Focus();
            }
        }
    }
}
