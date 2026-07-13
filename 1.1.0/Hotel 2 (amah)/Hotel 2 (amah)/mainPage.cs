using Hotel_2__amah_.AllUserControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_2__amah_
{
    public partial class mainPage : Form
    {

        //=================================== global method ==========================================
        



        // ================================= global method end ======================================
        public mainPage()
        {
            InitializeComponent();

        }

        

        private void mainPage_Load(object sender, EventArgs e)
        {
            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;
            this.Location = new Point(0, 0);
            this.Size = new Size(w, h);
            uC_roomManagement1.Visible = true;
            btn_mp_roomMang.FillColor = Color.ForestGreen;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btn_mp_roomMang_Click(object sender, EventArgs e)
        {
            uC_roomManagement1.Visible = true;
            uC_CustomarReg1.Visible = false;
            uC_checkOut1.Visible = false;
            uC_customarDetails1.Visible = false;
            uC_userManagement1.Visible = false;
            uC_aboutSoftwer1.Visible = false;
            btn_mp_roomMang.FillColor = Color.DodgerBlue;

        }

        

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void uC_roomManagement1_Load(object sender, EventArgs e)
        {

        }

        private void btn_mp_customarReg_Click(object sender, EventArgs e)
        {
            uC_roomManagement1.Visible=false;
            uC_CustomarReg1.Visible = true;
            uC_checkOut1.Visible = false;
            uC_customarDetails1.Visible = false;
            uC_userManagement1.Visible = false;
            uC_aboutSoftwer1.Visible = false;
            btn_mp_roomMang.FillColor = Color.DodgerBlue;

        }

        private void btn_mp_checkOut_Click(object sender, EventArgs e)
        {
            uC_roomManagement1.Visible = false;
            uC_CustomarReg1.Visible = false;
            uC_checkOut1.Visible = true;
            uC_customarDetails1.Visible = false;
            uC_userManagement1.Visible = false;
            uC_aboutSoftwer1.Visible = false;
            btn_mp_roomMang.FillColor = Color.DodgerBlue;
        }

        private void btn_mp_cusDtls_Click(object sender, EventArgs e)
        {
            uC_roomManagement1.Visible = false;
            uC_CustomarReg1.Visible = false;
            uC_checkOut1.Visible = false;
            uC_customarDetails1.Visible = true;
            uC_userManagement1.Visible = false;
            uC_aboutSoftwer1.Visible = false;
            btn_mp_roomMang.FillColor = Color.DodgerBlue;
        }

        private void btn_mp_userMang_Click(object sender, EventArgs e)
        {
            uC_roomManagement1.Visible = false;
            uC_CustomarReg1.Visible = false;
            uC_checkOut1.Visible = false;
            uC_customarDetails1.Visible = false;
            uC_userManagement1.Visible = true;
            uC_aboutSoftwer1.Visible = false;
            btn_mp_roomMang.FillColor = Color.DodgerBlue;
        }

        private void uC_userManagement1_Load(object sender, EventArgs e)
        {
            
        }

        private void btn_mp_logout_Click(object sender, EventArgs e)
        {
            uC_roomManagement1.Visible = false;
            uC_CustomarReg1.Visible = false;
            uC_checkOut1.Visible = false;
            uC_customarDetails1.Visible = false;
            uC_userManagement1.Visible = false;
            uC_aboutSoftwer1.Visible = false;
            btn_mp_roomMang.FillColor = Color.DodgerBlue;

            this.Hide();
            LoginPage lp = new LoginPage();
            lp.Show();
        }

        private void btn_mp_aboutSoftwer_Click(object sender, EventArgs e)
        {
            btn_mp_roomMang.FillColor = Color.DodgerBlue;
            uC_roomManagement1.Visible = false;
            uC_CustomarReg1.Visible = false;
            uC_checkOut1.Visible = false;
            uC_customarDetails1.Visible = false;
            uC_userManagement1.Visible = false;
            uC_aboutSoftwer1.Visible = true;
        }
    }
}
