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
    public partial class UC_userMang_ActiveUser : UserControl
    {


        //=================================== global method ============================

        Function fnObj = new Function();
        private void showDataOnGrid_users(string query)
        {
            DataSet ds = fnObj.getData(query);
            dataGridView_um_u_grid.DataSource = ds.Tables[0];

        }

        private void clearAllField_users()
        {
            input_um_u_name.Text = string.Empty;
            comboBox_um_u_gender.SelectedIndex = -1;
            input_um_u_phnNum.Text = string.Empty;
            input_um_u_nid.Text = string.Empty;
            input_um_u_nationality.Text = string.Empty;
            input_um_u_passport.Text = string.Empty;
            input_um_u_address.Text = string.Empty;
            input_um_u_gmail.Text = string.Empty;
            input_um_u_userId.Text = string.Empty;
        }


        //=============================== globel method end  =============================
        public UC_userMang_ActiveUser()
        {
            InitializeComponent();
        }

        private void input_um_u_search_TextChanged(object sender, EventArgs e)
        {
            if (comboBox_um_u_searchByCatagory.SelectedIndex == 0)
            {
                string query = $"select * from Users where realName like '{input_um_u_search.Text.Trim()}%' and active = 'YES'";
                showDataOnGrid_users(query);
            }
            else if (comboBox_um_u_searchByCatagory.SelectedIndex == 1)
            {
                string query = $"select * from Users where phoneNumber like '{input_um_u_search.Text.Trim()}%' and active = 'YES'";
                showDataOnGrid_users(query);
            }
        }

        private void dataGridView_um_u_grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                panel_um_u_parsonalInfoUpdate.Enabled = true;
                //MessageBox.Show("index ace");
                DataGridViewRow row = dataGridView_um_u_grid.Rows[e.RowIndex];
                input_um_u_name.Text = row.Cells["realName"].Value.ToString();
                comboBox_um_u_gender.Text = row.Cells["gender"].Value.ToString();
                input_um_u_phnNum.Text = row.Cells["phoneNumber"].Value.ToString();
                input_um_u_nid.Text = row.Cells["nationalID"].Value.ToString();
                input_um_u_nationality.Text = row.Cells["nationality"].Value.ToString();
                input_um_u_passport.Text = row.Cells["passport"].Value.ToString();
                input_um_u_address.Text = row.Cells["address"].Value.ToString();
                input_um_u_gmail.Text = row.Cells["gmail"].Value.ToString();
                input_um_u_userId.Text = row.Cells["userID"].Value.ToString();
            }
        }

        private void btn_um_u_delete_Click(object sender, EventArgs e)
        {
            string userId = input_um_u_userId.Text;
            string q = $"update Users set active = 'NO', deletedAt = GETDATE() where userID = {userId}";
            fnObj.setData(q, "delete successfull.");
            showDataOnGrid_users("select * from Users where active = 'YES'");
            clearAllField_users();
        }

        private void btn_um_u_update_Click(object sender, EventArgs e)
        {
            string name = input_um_u_name.Text;
            string gender = comboBox_um_u_gender.Text;
            string phnStr = input_um_u_phnNum.Text;
            string nid = input_um_u_nid.Text;
            string nationality = input_um_u_nationality.Text;
            string passport = input_um_u_passport.Text;
            string address = input_um_u_address.Text;
            string gmail = input_um_u_gmail.Text;
            string userId = input_um_u_userId.Text;



            if (string.IsNullOrEmpty(name)
                || string.IsNullOrEmpty(gender)
                || string.IsNullOrEmpty(phnStr)
                || string.IsNullOrEmpty(nid)
                || string.IsNullOrEmpty(nationality)
                || string.IsNullOrEmpty(address)
                )
            {
                MessageBox.Show("fill all importend field.");
            }
            else
            {
                long phn;
                if (!long.TryParse(phnStr, out phn))
                {
                    MessageBox.Show("Phone Number Must be Number.");
                    return;
                }

                //DataSet ds = fnObj.getData($"select userName from Users where userName = '{userName}'");
                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    //MessageBox.Show(""+ds.Tables[0].Rows.Count);
                //    MessageBox.Show("User Name all ready is exist. User name must be unque");
                //    return;
                //}

                string query = $"update Users set realName ='{name}',gender = '{gender}', phoneNumber ='{phn}',nationalID = '{nid}', nationality = '{nationality}', passport = '{passport}', address = '{address}', gmail = '{gmail}', updatedAt = GETDATE() where userID = {userId}";
                fnObj.setData(query, "User Information updated. successfull!");
                showDataOnGrid_users("select * from Users where active = 'YES'");
                clearAllField_users();
            }
        }

        private void UC_userMang_ActiveUser_Load(object sender, EventArgs e)
        {

            showDataOnGrid_users("select * from Users where active = 'YES'");
            comboBox_um_u_searchByCatagory.SelectedIndex = 0;
        }

        private void UC_userMang_ActiveUser_Leave(object sender, EventArgs e)
        {
            clearAllField_users();
            comboBox_um_u_searchByCatagory.SelectedIndex = 0;
            panel_um_u_parsonalInfoUpdate.Enabled = false;
        }

        private void UC_userMang_ActiveUser_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                showDataOnGrid_users("select * from Users where active = 'YES'");
            }
        }
    }
}
