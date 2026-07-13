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
    public partial class UC_UserMang_registation : UserControl
    {


        //================================== 
        Function fnObj = new Function();

        private void clearAllField_userReg()
        {
            input_um_rf_name.Text = string.Empty;
            input_um_rf_natinalId.Text = string.Empty;
            input_um_rf_pssport.Text = string.Empty;
            input_um_rf_phnNum.Text = string.Empty;
            comboBox_um_rf_gender.SelectedIndex = -1;
            input_um_gmail.Text = string.Empty;
            input_um_rf_nationality.Text = string.Empty;
            input_um_rf_address.Text = string.Empty;

            input_um_rf_UserName.Text = string.Empty;
            input_um_rf_Password.Text = string.Empty;
            checkBox_um_rf_show.Checked = false;
            label_um_rf_error.Visible = false;
        }



        //=============================
        public UC_UserMang_registation()
        {
            InitializeComponent();
        }

        private void btn_um_rf_register_Click(object sender, EventArgs e)
        {
            string name = input_um_rf_name.Text.Trim();
            string NID = input_um_rf_natinalId.Text.Trim();
            string passport = input_um_rf_pssport.Text.Trim();
            string phnNum = input_um_rf_phnNum.Text.Trim();
            string gender = comboBox_um_rf_gender.Text;
            string gmail = input_um_gmail.Text.Trim();
            string natinality = input_um_rf_nationality.Text.Trim();
            string address = input_um_rf_address.Text.Trim();

            string userName = input_um_rf_UserName.Text;
            string password = input_um_rf_Password.Text;


            if (string.IsNullOrEmpty(name)
                || string.IsNullOrEmpty(NID)
                || string.IsNullOrEmpty(gender)
                || string.IsNullOrEmpty(natinality)
                || string.IsNullOrEmpty(address)
                || string.IsNullOrEmpty(userName)
                || string.IsNullOrEmpty(password)
                || string.IsNullOrEmpty(phnNum)
                )
            {
                label_um_rf_error.Visible = true;
            }
            else
            {
                label_um_rf_error.Visible = false;
                long phn;
                if (!long.TryParse(phnNum, out phn))
                {
                    MessageBox.Show("Phone Number Must be Number.");
                    return;
                }

                DataSet ds = fnObj.getData($"select userName from Users where userName = '{userName}'");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    //MessageBox.Show(""+ds.Tables[0].Rows.Count);
                    MessageBox.Show("User Name all ready is exist. User name must be unque");
                    return;
                }

                string query = $"INSERT INTO Users(realName,gender,phoneNumber,nationalID,nationality,passport,address,gmail,userName,password) VALUES('{name}','{gender}','{phn}','{NID}','{natinality}','{passport}','{address}','{gmail}','{userName}',HASHBYTES('SHA2_256','{password}'));";
                fnObj.setData(query, "Resistation successfull.");
                clearAllField_userReg();
            }
        }

        private void checkBox_um_rf_show_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_um_rf_show.Checked)
            {
                input_um_rf_Password.PasswordChar = '\0';
            }
            else
            {
                input_um_rf_Password.PasswordChar = '*';

            }
        }

        private void panel_um_regFrom_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel_um_regFrom_Leave(object sender, EventArgs e)
        {
            clearAllField_userReg();
        }
    }
}
