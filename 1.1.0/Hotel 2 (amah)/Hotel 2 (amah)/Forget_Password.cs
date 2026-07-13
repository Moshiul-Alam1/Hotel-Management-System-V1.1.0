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
    public partial class Forget_Password : Form
    {
        //========================================== global ======================
        Function fnObj = new Function();
        
        private void clearAllFiel_frogerPass()
        {
            input_forgerPass_userName.Text = string.Empty;
            input_forgerPass_phnNum.Text = string.Empty;

            input_forgerPass_newPass.Text = string.Empty;
            input_forgerPass_confirmPass.Text = string.Empty;

            label_frogetPass_varifiaction_success.Visible = false;
            input_forgerPass_phnNum.Enabled = true;
            input_forgerPass_userName.Enabled = true;
            btn_forgetPass_varify.Enabled = true;
            checkBox_forgertPass_show.Checked = false;

        }
        //========================================= End =============================
        public Forget_Password()
        {
            InitializeComponent();
            
        }

        private void Forget_Password_Load(object sender, EventArgs e)
        {

        }
        private void btn_forgetPass_varify_Click(object sender, EventArgs e)
        {
            
            string userName = input_forgerPass_userName.Text;
            string phoneNum = input_forgerPass_phnNum.Text;
            if(string.IsNullOrEmpty(userName)
                || string.IsNullOrEmpty(phoneNum)
                )
            {
                MessageBox.Show("input user Name and Phone Number.");

            }
            else
            {
                DataSet ds = fnObj.getData($"select userID, phoneNumber, userName from Users where userName = '{userName}'");
                if (ds.Tables[0].Rows.Count == 1)
                {
                    string phn = ds.Tables[0].Rows[0]["phoneNumber"].ToString();
                    if(phn == phoneNum)
                    {
                        label_frogetPass_varifiaction_success.Visible = true;
                        input_forgerPass_userName.Enabled = false;
                        input_forgerPass_phnNum.Enabled = false;
                        btn_forgetPass_varify.Enabled = false;
                        panel_forgetPass_newPassPanel.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Phone Number doesn't match");
                    }
                }
                else
                {
                    MessageBox.Show("user Name is wrong.");
                }
            }

        }

        private void btn_frogetPass_change_Click(object sender, EventArgs e)
        {
            string userName = input_forgerPass_userName.Text;
            string phoneNum = input_forgerPass_phnNum.Text;

            string newPass = input_forgerPass_newPass.Text;
            string comfirmPass = input_forgerPass_confirmPass.Text;
            if (string.IsNullOrEmpty(newPass)
                || string.IsNullOrEmpty(comfirmPass)
                )
            {
                MessageBox.Show("input user Name and Phone Number.");

            }
            else
            {
                if(newPass == comfirmPass) 
                {
                    string q = $"update Users set password = HASHBYTES('SHA2_256','{newPass}'), ChangeUserNameAndPassAt = GETDATE() where userName = '{userName}' and phoneNumber = '{phoneNum}'";
                    fnObj.setData(q, "Password Successfully changed");
                    clearAllFiel_frogerPass();
                    this.Hide();
                    LoginPage lp = new LoginPage();
                    lp.Show();
                }
                else
                {
                    MessageBox.Show("new Password and Confirm password is not same.");
                }
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            clearAllFiel_frogerPass();
            this.Hide();
            LoginPage lp = new LoginPage();
            lp.Show();
        }

        private void checkBox_forgertPass_show_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_forgertPass_show.Checked)
            {
                input_forgerPass_newPass.PasswordChar = '\0';
                input_forgerPass_confirmPass.PasswordChar = '\0';
            }else 
            {
                input_forgerPass_newPass.PasswordChar = '*';
                input_forgerPass_confirmPass.PasswordChar = '*';
            }
           
        }
    }
}
