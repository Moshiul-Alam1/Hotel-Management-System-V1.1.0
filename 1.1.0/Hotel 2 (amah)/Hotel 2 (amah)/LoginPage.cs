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
    public partial class LoginPage : Form
    {

        //====================================== global method =========================
         Function fnObj = new Function();



        //========================================== global method end =======================
        public LoginPage()
        {
            InitializeComponent();
        }

        private void btn_logP_login_Click(object sender, EventArgs e)
        {
            string userNameFieldText = input_logP_userName.Text;
            string passFieldText = input_logP_pass.Text;

            if (string.IsNullOrEmpty(userNameFieldText)
                || string.IsNullOrEmpty(passFieldText)
                )
            {
                MessageBox.Show("input User Name and Password.");
                return;
            }
            
            string q = $"SELECT COUNT(*) as count FROM Users WHERE Username = '{userNameFieldText}' AND password = HASHBYTES('SHA2_256', '{passFieldText}')";
            DataSet ds = fnObj.getData(q);
            int count = int.Parse(ds.Tables[0].Rows[0][0].ToString());
            if (count == 1)
            {
                label_logP_error.Visible = false;
                mainPage mp = new mainPage();
                this.Hide();
                mp.Show();
            }
            else
            {
                label_logP_error.Visible = true;
                input_logP_pass.Clear();
                input_logP_userName.Clear();
            }
        }

        private void linkLabel_login_forgetPass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Forget_Password fPass = new Forget_Password();
            fPass.Show();
        }
    }
}
