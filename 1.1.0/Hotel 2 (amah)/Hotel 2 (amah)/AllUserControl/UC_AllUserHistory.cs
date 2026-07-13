using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Hotel_2__amah_.AllUserControl
{
    public partial class UC_AllUserHistory : UserControl
    {


        //========================= global METHOD ======================

        Function fnObj = new Function();

        private void show_data_on_allUserHistGrid(string query)
        {
            DataSet ds = fnObj.getData(query);
            dataGridView_um_AlluserHist_grid.DataSource = ds.Tables[0];
        }

        private void clearLabel_and_emable_delete_and_access_btn()
        {
            label_um_allUserHist_name.Text = "Empty";
            label_um_allUserHist_userID.Text = "Empty";
            label_um_allUserHist_gamil.Text = "Empty";
            label_um_allUserHist_joinDate.Text = "Empty";
            label_um_allUserHist_deleteDate.Text = "Empty";
            label_um_allUserHist_access.Text = "Empty";
            btn_um_alluserHistAceess.Enabled = false;
            btn_um_allUserHis_deleteParmanet.Enabled = false;
        }
        //=============================== global end ==========================
        public UC_AllUserHistory()
        {
            InitializeComponent();
        }

        private void UC_AllUserHistory_Load(object sender, EventArgs e)
        {
            combobox_um_allUserHist_filterBy.SelectedIndex = 0;
            combobox_um_allUserHis_catagorySearch.SelectedIndex = 0;
            string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users";
            show_data_on_allUserHistGrid (q);
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void btn_um_allUserHis_deleteParmanet_Click(object sender, EventArgs e)
        {
            string id = label_um_allUserHist_userID.Text;
            if (!string.IsNullOrEmpty(id))
            {
                DialogResult res = MessageBox.Show("are you sure? do you want to delete parmanently?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                {
                    string q = $"delete from Users where userID = '{id}'";
                    fnObj.setData(q, "user has beed deleted parmanently!");
                    show_data_on_allUserHistGrid("select userID, realName, userName, phoneNumber, nationality, active from Users");
                    clearLabel_and_emable_delete_and_access_btn();
                }
                else
                {
                    MessageBox.Show("cencel");
                }
                
            }
        }

        private void label_um_allUserHist_access_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel10_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {

        }

        private void label_um_allUserHist_gamil_Click(object sender, EventArgs e)
        {

        }

        private void label_um_allUserHist_deleteDate_Click(object sender, EventArgs e)
        {

        }

        private void label_um_allUserHist_userID_Click(object sender, EventArgs e)
        {

        }

        private void label_um_allUserHist_joinDate_Click(object sender, EventArgs e)
        {

        }

        private void label_um_allUserHist_name_Click(object sender, EventArgs e)
        {

        }

        private void UC_AllUserHistory_VisibleChanged(object sender, EventArgs e)
        {
            if(this.Visible)
            {
                combobox_um_allUserHist_filterBy.SelectedIndex = 0;
                combobox_um_allUserHis_catagorySearch.SelectedIndex = 0;
                string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users";
                show_data_on_allUserHistGrid(q);
            }
        }

        private void combobox_um_allUserHist_filterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            input_um_allUserHis_search.Text = string.Empty;
            if(combobox_um_allUserHist_filterBy.SelectedIndex == 0)
            {
                string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users";
                show_data_on_allUserHistGrid(q);
            }else if (combobox_um_allUserHist_filterBy.SelectedIndex == 1)
            {
                string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users where active = 'NO'";
                show_data_on_allUserHistGrid(q);
            }
        }

        private void input_um_allUserHis_search_TextChanged(object sender, EventArgs e)
        {
            string text = input_um_allUserHis_search.Text;
            if(string.IsNullOrEmpty(text))
            {
                if (combobox_um_allUserHist_filterBy.SelectedIndex == 0)
                {
                    string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users";
                    show_data_on_allUserHistGrid(q);
                }
                else if (combobox_um_allUserHist_filterBy.SelectedIndex == 1)
                {
                    string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users where active = 'NO'";
                    show_data_on_allUserHistGrid(q);
                }

                return;
            }

            if (combobox_um_allUserHist_filterBy.SelectedIndex == 0)
            {
                //MessageBox.Show("" + text + combobox_um_allUserHist_filterBy.SelectedIndex + "cata"+combobox_um_allUserHis_catagorySearch.SelectedIndex);
                
                if (combobox_um_allUserHis_catagorySearch.SelectedIndex == 0)
                {
                    string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users where realName like '{text}%'";
                    show_data_on_allUserHistGrid(q);
                }else if (combobox_um_allUserHis_catagorySearch.SelectedIndex == 1)
                {
                    string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users where phoneNumber like '{text}%'";
                    show_data_on_allUserHistGrid(q);
                }
            }
            else if (combobox_um_allUserHist_filterBy.SelectedIndex == 1)
            {
                if (combobox_um_allUserHis_catagorySearch.SelectedIndex == 0)
                {
                    string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users where realName like '{text}%' and active = 'NO'";
                    show_data_on_allUserHistGrid(q);
                }
                else if (combobox_um_allUserHis_catagorySearch.SelectedIndex == 1)
                {
                    string q = $"select userID, realName, userName, phoneNumber, nationality, active from Users where phoneNumber like '{text}%' and active = 'NO'";
                    show_data_on_allUserHistGrid(q);
                }
            }
        }

        private void dataGridView_um_AlluserHist_grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_um_AlluserHist_grid.Rows[e.RowIndex];
                string userID =  row.Cells["userID"].Value.ToString();
                DataSet ds = fnObj.getData($"select gmail, createdAt as joinDate, deletedAt as deleteDate from Users where userID = '{userID}'");

                label_um_allUserHist_name.Text = row.Cells["realName"].Value.ToString();
                label_um_allUserHist_userID.Text = userID;
                label_um_allUserHist_gamil.Text = ds.Tables[0].Rows[0]["gmail"].ToString();
                label_um_allUserHist_joinDate.Text = ds.Tables[0].Rows[0]["joinDate"].ToString();
                label_um_allUserHist_deleteDate.Text = ds.Tables[0].Rows[0]["deleteDate"].ToString() ;

                string activeStatus = row.Cells["active"].Value.ToString();
                label_um_allUserHist_access.Text = activeStatus;

                if (activeStatus == "NO")
                {
                    btn_um_alluserHistAceess.Enabled = true;
                    btn_um_allUserHis_deleteParmanet.Enabled = true;
                }
                else
                {
                    btn_um_alluserHistAceess.Enabled = false;
                    btn_um_allUserHis_deleteParmanet.Enabled = false;
                }
               
            }
        }

        private void btn_um_alluserHistAceess_Click(object sender, EventArgs e)
        {
            string id = label_um_allUserHist_userID.Text;
            if (!string.IsNullOrEmpty(id))
            {
                string q = $"update Users set active = 'YES' where userID = '{id}'";
                fnObj.setData(q, "now User has been Activeted");
                show_data_on_allUserHistGrid("select userID, realName, userName, phoneNumber, nationality, active from Users");
                clearLabel_and_emable_delete_and_access_btn();
            }
        }

        private void UC_AllUserHistory_Leave(object sender, EventArgs e)
        {
            clearLabel_and_emable_delete_and_access_btn();
            combobox_um_allUserHist_filterBy.SelectedIndex = 0;
            combobox_um_allUserHis_catagorySearch.SelectedIndex = 0;
            input_um_allUserHis_search.Text = string.Empty;
        }
    }
}
