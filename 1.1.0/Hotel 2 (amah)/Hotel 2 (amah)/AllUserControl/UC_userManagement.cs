using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Hotel_2__amah_.AllUserControl
{
    public partial class UC_userManagement : UserControl
    {
        //====================================== global method ==============================
        Function fnObj = new Function();
        
        //====================================== global method  end ==============================
        public UC_userManagement()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel11_Click(object sender, EventArgs e)
        {

        }

        private void btn_um_regFrom_Click(object sender, EventArgs e)
        {

            uC_UserMang_registation1.Visible = true;
            uC_userMang_ActiveUser1.Visible = false;
            uC_userMang_AcMang1.Visible = false;
            uC_AllUserHistory1.Visible = false;



            btn_um_regFrom.FillColor = Color.ForestGreen;
            btn_um_acMang.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_users.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_allUserHistory.FillColor = Color.FromArgb(94, 148, 255);
        }

        private void UC_userManagement_Load(object sender, EventArgs e)
        {
            ////MessageBox.Show("load mang");
            uC_UserMang_registation1.Visible = true;


            btn_um_regFrom.FillColor = Color.ForestGreen;

        }

        private void btn_um_users_Click(object sender, EventArgs e)
        {
            uC_UserMang_registation1.Visible = false;
            uC_userMang_ActiveUser1.Visible = true;
            uC_userMang_AcMang1.Visible = false;
            uC_AllUserHistory1.Visible = false;

            btn_um_regFrom.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_users.FillColor = Color.ForestGreen;
            btn_um_acMang.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_allUserHistory.FillColor = Color.FromArgb(94, 148, 255);
        }

    

        private void UC_userManagement_Leave(object sender, EventArgs e)
        {

            uC_UserMang_registation1.Visible = true;
            uC_userMang_ActiveUser1.Visible = false;
            uC_userMang_AcMang1.Visible = false;
            uC_AllUserHistory1.Visible = false;

            btn_um_regFrom.FillColor = Color.ForestGreen;
            btn_um_acMang.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_users.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_allUserHistory.FillColor = Color.FromArgb(94, 148, 255);

        }

        

        private void btn_um_acMang_Click(object sender, EventArgs e)
        {
            uC_UserMang_registation1.Visible = false;
            uC_userMang_ActiveUser1.Visible = false;
            uC_userMang_AcMang1.Visible = true;
            uC_AllUserHistory1.Visible = false;


            btn_um_regFrom.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_users.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_acMang.FillColor = Color.ForestGreen;
            btn_um_allUserHistory.FillColor = Color.FromArgb(94, 148, 255);
        }

        private void btn_um_allUserHistory_Click(object sender, EventArgs e)
        {
            uC_UserMang_registation1.Visible = false;
            uC_userMang_ActiveUser1.Visible = false;
            uC_userMang_AcMang1.Visible = false;
            uC_AllUserHistory1.Visible = true;


            btn_um_regFrom.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_users.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_acMang.FillColor = Color.FromArgb(94, 148, 255);
            btn_um_allUserHistory.FillColor = Color.ForestGreen;
        }
    }
}
