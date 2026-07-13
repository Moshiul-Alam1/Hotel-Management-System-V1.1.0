using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Hotel_2__amah_.AllUserControl
{
    public partial class UC_userMang_AcMang : UserControl
    {


        //======================================== global =============================
        Function fnObj = new Function();
        private void showDataOnGrid_userMang(string query)
        {
            DataSet ds = fnObj.getData(query);
            dataGridView_um_acMang_grid.DataSource = ds.Tables[0];
        }

        private void clearAllField_acMang()
        {
            input_um_acMang_UserId.Text = string.Empty;
            input_um_acMang_userName.Text = string.Empty;
            input_um_acMang_pass.Text = string.Empty;
            input_um_acMang_search.Text = string.Empty;
            combobox_um_acMang_catagorySearch.SelectedIndex = 0;
        }

        //============================== global end -================================
        public UC_userMang_AcMang()
        {
            InitializeComponent();
        }

        private void input_um_acMang_search_TextChanged(object sender, EventArgs e)
        {
            if (combobox_um_acMang_catagorySearch.SelectedIndex == 0)
            {
                string query = $"select userID, realName, userName, password, gender, phoneNumber , active from Users where realName like '{input_um_acMang_search.Text.Trim()}%' and active = 'YES'";
                showDataOnGrid_userMang(query);
            }
            else if (combobox_um_acMang_catagorySearch.SelectedIndex == 1)
            {
                string query = $"select userID, realName, userName, password, gender, phoneNumber , active from Users where phoneNumber like '{input_um_acMang_search.Text.Trim()}%' and active = 'YES'";
                showDataOnGrid_userMang(query);
            }
        }

        private void combobox_um_acMang_catagorySearch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_um_acMang_update_Click(object sender, EventArgs e)
        {
            string pass = input_um_acMang_pass.Text;
            string uName = input_um_acMang_userName.Text;
            string userID = input_um_acMang_UserId.Text;
            if (string.IsNullOrEmpty(pass)
                || string.IsNullOrEmpty(uName)
                )
            {
                MessageBox.Show("fill all importend field.");
            }
            else
            {
                string query = $"update Users set userName = '{uName}', password = HASHBYTES('SHA2_256','{pass}'), ChangeUserNameAndPassAt = GETDATE() where userID = '{userID}'";
                fnObj.setData(query, "account updated successfull!");

                string query2 = $"select userID, realName, userName, password, gender, phoneNumber , active from Users where phoneNumber like '{input_um_acMang_search.Text.Trim()}%' and active = 'YES'";
                showDataOnGrid_userMang(query2);
                clearAllField_acMang();
            }
        }

        private void UC_userMang_AcMang_Load(object sender, EventArgs e)
        {
            combobox_um_acMang_catagorySearch.SelectedIndex = 0;
            showDataOnGrid_userMang($"select userID, realName, userName, password, gender, phoneNumber , active from Users where active = 'YES'");
        }

        private void UC_userMang_AcMang_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                showDataOnGrid_userMang($"select userID, realName, userName, password, gender, phoneNumber , active from Users where active = 'YES'");
            }
        }

        private void UC_userMang_AcMang_Leave(object sender, EventArgs e)
        {
            combobox_um_acMang_catagorySearch.SelectedIndex = 0;
            panel_um_acMang_changePanel.Enabled = false;
            clearAllField_acMang();
        }

        private void dataGridView_um_acMang_grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                panel_um_acMang_changePanel.Enabled = true;
                DataGridViewRow row = dataGridView_um_acMang_grid.Rows[e.RowIndex];
                input_um_acMang_UserId.Text = row.Cells["userID"].Value.ToString();
                input_um_acMang_userName.Text = row.Cells["userName"].Value.ToString();
                input_um_acMang_pass.Text = row.Cells["password"].Value.ToString();
            }
        }
    }
}
