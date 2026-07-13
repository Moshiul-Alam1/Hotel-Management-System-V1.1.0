using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_2__amah_.AllUserControl
{
    public partial class UC_aboutSoftwer : UserControl
    {
        public UC_aboutSoftwer()
        {
            InitializeComponent();
        }

        private void UC_aboutSoftwer_Load(object sender, EventArgs e)
        {
            btn_aboutSof_instruction.FillColor = Color.ForestGreen;
            uC_aboutSoft_instruction1.Visible = true;
        }

        private void btn_aboutSof_instruction_Click(object sender, EventArgs e)
        {
            if (!uC_aboutSoft_instruction1.Visible)
            {
                btn_aboutSof_instruction.FillColor = Color.ForestGreen;
                btn_aboutSof_about.FillColor = Color.DodgerBlue;
                uC_aboutSoft_instruction1.Visible = true;
                uC_aboutSoft_about1.Visible = false;
                string basePath = Application.StartupPath;
                //MessageBox.Show(basePath+ "\\Docs\\user");
            }
            
        }

        private void btn_aboutSof_about_Click(object sender, EventArgs e)
        {
            btn_aboutSof_instruction.FillColor = Color.DodgerBlue;
            btn_aboutSof_about.FillColor = Color.ForestGreen;
            uC_aboutSoft_instruction1.Visible = false;
            uC_aboutSoft_about1.Visible = true;

        }

        private void UC_aboutSoftwer_Leave(object sender, EventArgs e)
        {
            btn_aboutSof_instruction.FillColor = Color.DodgerBlue;
            btn_aboutSof_about.FillColor = Color.DodgerBlue;
            uC_aboutSoft_instruction1.Visible = false;
            uC_aboutSoft_about1.Visible = false;
        }
    }
}
