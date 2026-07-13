using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Hotel_2__amah_.AllUserControl
{
    public partial class UC_roomManagement : UserControl
    {


        //======================= global method ==========================

        // 1. create a object to call the Function class (where we have mathods connection sql, setdata, getdata)
        Function fnObj = new Function();
        string query;

        int roomID_for_update_room = -1;
        int selectedRowInx_for_update_if_not_booked = -1;

        // show data on grid view method
        private void showDataOnGrid(string qureyStr)
        {
            DataSet ds = fnObj.getData(qureyStr);
            DataGridView_RoomMang.DataSource = ds.Tables[0];
        }
        
        // clean the all input field . 
        private void addRoomCleanAllInputField()
        {
            input_rm_roomNum.Text = string.Empty;
            input_rm_roomType.SelectedItem = null;
            input_rm_bedType.SelectedItem = null;
            input_rm_price.Text = string.Empty;
        }
        private void clearAllField()
        {
            input_rm_roomNum.Text = string.Empty;
            input_rm_roomType.SelectedItem = null;
            input_rm_bedType.SelectedItem = null;
            input_rm_price.Text = string.Empty;
            input_rm_priceRangeMax.Text = string.Empty;
            input_rm_priceRangeMin.Text = string.Empty;
            input_rm_searchInput.Text = string.Empty;
            ComboBox_rm_search.SelectedIndex = 0;

            btn_rm_add.Enabled = true;
            btn_rm_delete.Enabled = false;
            checkBox_rm_want_to_update.Enabled = false;
            checkBox_rm_want_to_update.Checked = false;
            btn_rm_update.Enabled = false;
            btn_rm_cancel.Enabled = false;

            roomID_for_update_room = -1;
            selectedRowInx_for_update_if_not_booked = -1;

            input_rm_roomNum.Enabled = true;
            input_rm_roomType.Enabled = true;
            input_rm_bedType.Enabled = true;
            input_rm_price.Enabled = true;

            //label_rm_roomInfo_for_delete_update_roomNO.Text = $"Room Number:   \r\nRoom ID:";
            //label_rm_roomInfo_for_delete_update_roomNO.Visible = false;

            label_rm_roomInfo_for_delete_update_roomNO.Text = $"Room Number: ";
            label_rm_roomInfo_for_delete_update_roomNO.Visible = false;

            label_rm_roomInfo_for_delete_update_roomID.Text = $"Room ID: ";
            label_rm_roomInfo_for_delete_update_roomID.Visible = false;
        }

        


        //=================================== end global method ================================
        public UC_roomManagement()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {

        }

        private void UC_roomManagement_Load(object sender, EventArgs e )
        {
            //2. to show data on the data grid view from the qsl database table . 
            Cursor.Current = Cursors.WaitCursor;
            query = "select * from rooms order by roomNo ASC";
            showDataOnGrid(query);
            ComboBox_rm_search.SelectedIndex = 0;
            Cursor.Current = Cursors.Default;
            //MessageBox.Show("load");
        }

        private void btn_rm_add_Click(object sender, EventArgs e)
        {
            string roomNo = input_rm_roomNum.Text.Trim();
            string roomType = input_rm_roomType.Text.Trim();
            string bedType = input_rm_bedType.Text.Trim();
            string priceText = input_rm_price.Text.Trim();
     

            if (!string.IsNullOrWhiteSpace(roomNo) &&
                !string.IsNullOrWhiteSpace(roomType) &&
                !string.IsNullOrWhiteSpace(bedType) &&
                !string.IsNullOrWhiteSpace(priceText))
            { 
                label_rm_error.Visible = false;  // if error lable is showing . 

                

                // check allready room exist or not 
                DataSet ds = fnObj.getData($"select roomNo from rooms where roomNo = '{roomNo}'");

                if(ds.Tables[0].Rows.Count > 0) {

                    MessageBox.Show($"Room Number {roomNo} is allready exist. please add another room.");
                    input_rm_roomNum.Text = string.Empty;
                    return;
                }


                // conver the string to int 

                Int64 price;
                if (!Int64.TryParse(priceText, out price))
                {
                    MessageBox.Show("Price value must be a valid number.");
                    return;
                }


                // add room 
                query = "INSERT INTO rooms(roomNo, roomType, bedType, price) " +
                        "VALUES('" + roomNo + "','" + roomType + "','" + bedType + "'," + price + ")";
             
                fnObj.setData(query, "room added successfully.");

                // clean all input filed off add room field 
                addRoomCleanAllInputField();

                // agin show data on the grid view 
                query = "select * from rooms order by roomNo ASC";
                showDataOnGrid(query);
            }
            else
            {
                label_rm_error.Visible = true; // if any box is not filled. 
            }
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btn_rm_find_Click(object sender, EventArgs e)
        {
            string searchText = input_rm_searchInput.Text.Trim();
            string searchBy = ComboBox_rm_search.SelectedItem.ToString();

            
            //select* from rooms WHERE price BETWEEN 1000 AND 3000;

            // if the range is unlook 
            if (checkBox_rm_priceRange.Checked == true)
            {

                string min = input_rm_priceRangeMin.Text.Trim();
                string max = input_rm_priceRangeMax.Text.Trim();
                
                Int64 intMin;
                Int64 intMax;
                if (!Int64.TryParse(min, out intMin) || !Int64.TryParse(max, out intMax))
                {
                    MessageBox.Show("Price range value must be a valid number.");
                    return;
                }
                query = $"select* from rooms WHERE price BETWEEN '{intMin}' AND '{intMax}'";
                //MessageBox.Show(query);
                showDataOnGrid(query);
            }


            if(input_rm_searchInput.Enabled == false)
            {
                return;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {

                    if (searchBy == "Room Number")
                    {

                        //MessageBox.Show(searchBy);
                        query = $"select * from rooms where roomNo like '%{searchText}%'";
                        showDataOnGrid(query);
                    }
                    else if (searchBy == "Room Type")
                    {
                        //MessageBox.Show(searchBy);
                        query = $"select * from rooms where roomType like '{searchText}%'";
                        showDataOnGrid(query);
                    }
                    else if (searchBy == "Bed Type")
                    {
                        //MessageBox.Show(searchBy);
                        query = $"select * from rooms where bedType like '%{searchText}%'";
                        showDataOnGrid(query);
                    }
                    else if (searchBy == "Price")
                    {
                        Int64 intSearchText;
                        if (!Int64.TryParse(searchText, out intSearchText))
                        {
                            MessageBox.Show("Price value must be a valid number.");
                            return;
                        }
                        query = $"select* from rooms WHERE price = '{intSearchText}'";
                        showDataOnGrid(query);
                    }
                }
                else
                {
                    MessageBox.Show("input search value.");
                }
            }

            

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ComboBox_rm_search.SelectedItem.ToString() == "Price")
            {
                //input_rm_searchInput.Enabled = false;
                checkBox_rm_priceRange.Enabled = true;
                checkBox_rm_priceRange.Checked = false;
            }
            else
            {
                checkBox_rm_priceRange.Checked = false;
                checkBox_rm_priceRange.Enabled = false;

                input_rm_searchInput.Enabled = true;

                input_rm_priceRangeMin.Enabled = false;
                input_rm_priceRangeMax.Enabled = false;

                input_rm_priceRangeMin.Text = string.Empty;
                input_rm_priceRangeMax.Text = string.Empty;

            }
        }

        private void guna2TextBox1_TextChanged_2(object sender, EventArgs e)
        {
            
        }

        private void guna2HtmlLabel4_Click_1(object sender, EventArgs e)
        {

        }

        private void checkBox_rm_priceRange_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_rm_priceRange.Checked == true)
            {
                input_rm_searchInput.Enabled = false;
                input_rm_priceRangeMin.Enabled = true;
                input_rm_priceRangeMax.Enabled = true;
            }
            else
            {
                input_rm_searchInput.Enabled = true;
                input_rm_priceRangeMin.Enabled = false;
                input_rm_priceRangeMax.Enabled = false;
            }
        }

        private void UC_roomManagement_Leave(object sender, EventArgs e)
        {
            query = "select * from rooms order by roomNo ASC";
            showDataOnGrid(query);
            clearAllField();
            
        }

        private void DataGridView_RoomMang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = DataGridView_RoomMang.Rows[e.RowIndex];
                string booked = row.Cells["booked"].Value.ToString();

                string roomID = row.Cells["roomId"].Value.ToString();
                string roomNO = row.Cells["roomNo"].Value.ToString();
                string roomType = row.Cells["roomType"].Value.ToString();
                string bed = row.Cells["bedType"].Value.ToString();
                string price = row.Cells["price"].Value.ToString();

                if (booked.ToLower() == "yes")
                {
                    MessageBox.Show("room is already booked. frist you need to free the room then you can update or delete the room.");
                    clearAllField();
                    input_rm_roomNum.Enabled = true;
                    input_rm_roomType.Enabled = true;
                    input_rm_bedType.Enabled = true;
                    input_rm_price.Enabled = true;

                }
                else
                {
                    btn_rm_add.Enabled = false;

                    btn_rm_delete.Enabled = true;
                    //btn_rm_update.Enabled = true;
                    btn_rm_cancel.Enabled = true;
                    checkBox_rm_want_to_update.Enabled = true;

                    input_rm_roomNum.Enabled = false;
                    input_rm_roomType.Enabled = false;
                    input_rm_bedType.Enabled = false;
                    input_rm_price.Enabled = false;

                    input_rm_roomNum.Text = roomNO;
                    input_rm_roomType.Text = roomType;
                    input_rm_bedType.Text = bed;
                    input_rm_price.Text = price;
                    roomID_for_update_room = int.Parse(roomID);
                    selectedRowInx_for_update_if_not_booked = e.RowIndex;

                    label_rm_roomInfo_for_delete_update_roomNO.Visible = true;
                    label_rm_roomInfo_for_delete_update_roomNO.Text = $"Room Number: {roomNO}";

                    label_rm_roomInfo_for_delete_update_roomID.Visible = true;
                    label_rm_roomInfo_for_delete_update_roomID.Text = $"Room ID: {roomID}";
                }

            }
        }

        private void btn_rm_cancel_Click(object sender, EventArgs e)
        {

            //btn_rm_add.Enabled = true;
            //btn_rm_delete.Enabled = false;
            //btn_rm_update.Enabled = false;
            //btn_rm_cancel.Enabled = false;

            input_rm_roomNum.Text = string.Empty;
            input_rm_roomType.SelectedItem = null;
            input_rm_bedType.SelectedItem = null;
            input_rm_price.Text = string.Empty;


            btn_rm_add.Enabled = true;
            btn_rm_delete.Enabled = false;
            checkBox_rm_want_to_update.Enabled = false;
            checkBox_rm_want_to_update.Checked = false;
            btn_rm_update.Enabled = false;
            btn_rm_cancel.Enabled = false;

            roomID_for_update_room = -1;
            selectedRowInx_for_update_if_not_booked = -1;

            input_rm_roomNum.Enabled = true;
            input_rm_roomType.Enabled = true;
            input_rm_bedType.Enabled = true;
            input_rm_price.Enabled = true;

            label_rm_roomInfo_for_delete_update_roomNO.Text = $"Room Number: ";
            label_rm_roomInfo_for_delete_update_roomNO.Visible = false;

            label_rm_roomInfo_for_delete_update_roomID.Text = $"Room ID: ";
            label_rm_roomInfo_for_delete_update_roomID.Visible = false;
        }

        private void btn_rm_All_Click(object sender, EventArgs e)
        {
            query = "select * from rooms order by roomNo ASC";
            showDataOnGrid(query);
        }

        private void btn_rm_delete_Click(object sender, EventArgs e)
        {
            string roomNo = input_rm_roomNum.Text.Trim();

            DialogResult result = MessageBox.Show("are you sure? Really want to delete parmanently?", "Confirm Check Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string q = $"delete from rooms where roomNo = '{roomNo}'";
                fnObj.setData(q, $"ROOM NO : {roomNo} is deleted!");

                query = "select * from rooms order by roomNo ASC";
                showDataOnGrid(query);
                clearAllField();
            }
            else
            {

                MessageBox.Show("delete has been canceled!");
            }
        }

        private void btn_rm_update_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("are you sure? Really want to update parmanently?", "Confirm Check Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string roomNo = input_rm_roomNum.Text.Trim();
                string roomType = input_rm_roomType.Text.Trim();
                string bedType = input_rm_bedType.Text.Trim();
                string priceText = input_rm_price.Text.Trim();


                if (!string.IsNullOrWhiteSpace(roomNo) &&
                    !string.IsNullOrWhiteSpace(roomType) &&
                    !string.IsNullOrWhiteSpace(bedType) &&
                    !string.IsNullOrWhiteSpace(priceText))
                {
                    label_rm_error.Visible = false;  // if error lable is showing . 

                    // conver the string to int 

                    Int64 price;
                    if (!Int64.TryParse(priceText, out price))
                    {
                        MessageBox.Show("Price value must be a valid number.");
                        return;
                    }


                    // add room 
                    query = $"update rooms set roomNo = '{roomNo}', roomType = '{roomType}' , bedType = {bedType}, price = '{price}' where roomId = '{roomID_for_update_room}'";

                    fnObj.setData(query, $"Room NO: {roomNo}  has been successfully updated.");

                    // clean all input filed off add room field 
                    clearAllField() ;

                    // agin show data on the grid view 
                    query = "select * from rooms order by roomNo ASC";
                    showDataOnGrid(query);
                }
                else
                {
                    label_rm_error.Visible = true; // if any box is not filled. 
                }
            }
            else
            {

                MessageBox.Show("update has been canceled!");
            }
        }

        private void checkBox_rm_want_to_update_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox_rm_want_to_update.Checked) 
            { 
                btn_rm_delete.Enabled = false;
                btn_rm_update.Enabled = true;

                input_rm_roomNum.Enabled = true;
                input_rm_roomType.Enabled = true;
                input_rm_bedType.Enabled = true;
                input_rm_price.Enabled = true;
            }
            else
            {
              
                
                if(checkBox_rm_want_to_update.Enabled == true)
                {
                    btn_rm_delete.Enabled = true;
                    btn_rm_update.Enabled = false;

                    DataGridViewRow row = DataGridView_RoomMang.Rows[selectedRowInx_for_update_if_not_booked];
                    string booked = row.Cells["booked"].Value.ToString();

                    string roomID = row.Cells["roomId"].Value.ToString();
                    string roomNO = row.Cells["roomNo"].Value.ToString();
                    string roomType = row.Cells["roomType"].Value.ToString();
                    string bed = row.Cells["bedType"].Value.ToString();
                    string price = row.Cells["price"].Value.ToString();


                    input_rm_roomNum.Text = roomNO;
                    input_rm_roomType.Text = roomType;
                    input_rm_bedType.Text = bed;
                    input_rm_price.Text = price;
                    roomID_for_update_room = int.Parse(roomID);

                    input_rm_roomNum.Enabled = false;
                    input_rm_roomType.Enabled = false;
                    input_rm_bedType.Enabled = false;
                    input_rm_price.Enabled = false;
                }

            }
        }

        private void UC_roomManagement_VisibleChanged(object sender, EventArgs e)
        {
            query = "select * from rooms order by roomNo ASC";
            showDataOnGrid(query);
            clearAllField();
        }
    }
}
