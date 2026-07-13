using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_2__amah_.AllUserControl
{
    public partial class UC_CustomarReg : UserControl
    {



        //============================== Golobal method and variable =======================
        Function fnObj = new Function();
        string query;



        // combobox set vlaue mathod  
        private void setItemOnRoomNumberComboBox()
        {
            string bedType = comboBox_cr_bed.Text.Trim();
            string roomType = comboBox_cr_roomType.Text.Trim();
            if (!string.IsNullOrWhiteSpace(bedType) && !string.IsNullOrWhiteSpace(roomType))
            {
                comboBox_cr_roomNo.Items.Clear();
                query = $"select roomNO from rooms where bedType = {bedType} and roomType = '{roomType}' and booked = 'NO'";
                //MessageBox.Show(query);

                DataSet ds = fnObj.getData(query);


                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string roomNO = ds.Tables[0].Rows[i][0].ToString();
                    comboBox_cr_roomNo.Items.Add(roomNO);
                }
                if (comboBox_cr_roomNo.Items.Count > 0)
                {
                    comboBox_cr_roomNo.SelectedIndex = 0;
                }
                else
                {
                    input_cr_price.Text = string.Empty;
                }
            }
        }


        

        // clear all field mathod 
        private void ClearAllFields()
        {
            // Clear TextBoxes
            comboBox_cr_roomNo.Items.Clear();
            input_cr_name.Clear();
            input_cr_phnNum.Clear();
            input_cr_nationality.Clear();
            input_cr_address.Clear();
            input_cr_price.Text = string.Empty;
            input_cr_gmail.Clear();
            input_cr_passport.Clear();

            // Clear ComboBoxes (reset selection)
            comboBox_cr_gender.SelectedIndex = -1;
            comboBox_cr_bed.SelectedIndex = -1;
            comboBox_cr_roomType.SelectedIndex = -1;
            comboBox_cr_roomNo.SelectedIndex = -1;

            // Reset DateTimePickers to current date
            dateTimePicker_cr_DateOfBirht.Value = DateTime.Now;
            dateTimePicker_cr_checkInDate.Value = DateTime.Now;
        }



        // ================================= global method and variable end =====================

        public UC_CustomarReg()
        {
            InitializeComponent();
        }

        private void comboBox_cr_roomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            setItemOnRoomNumberComboBox();
        }

        private void comboBox_cr_bed_SelectedIndexChanged(object sender, EventArgs e)
        {
            setItemOnRoomNumberComboBox();
        }

        private void comboBox_cr_roomNo_SelectedIndexChanged(object sender, EventArgs e)
        {
        
            if (comboBox_cr_roomNo.SelectedItem !=  null)
            {
            string roomNo = comboBox_cr_roomNo.SelectedItem.ToString();
            DataSet ds = fnObj.getData($"select price from rooms where roomNO = '{roomNo}'");
            input_cr_price.Text = ds.Tables[0].Rows[0][0].ToString();
            }
            else
            {
                input_cr_price.Text=string.Empty;
            }
        }

        private void btn_cr_confirm_Click(object sender, EventArgs e)
        {
            string name = input_cr_name.Text.Trim();
            string phnNum = string.Empty;

     
            phnNum = input_cr_phnNum.Text.Trim();
            string gender = comboBox_cr_gender.Text.Trim();
            string nationality = input_cr_nationality.Text.Trim();

            DateTime dateOfBirth = dateTimePicker_cr_DateOfBirht.Value;
            DateTime checkIn = dateTimePicker_cr_checkInDate.Value;

            string address = input_cr_address.Text.Trim();

            string bedType = comboBox_cr_bed.Text.Trim();
            string roomType = comboBox_cr_roomType.Text.Trim();
            string roomNo = comboBox_cr_roomNo.Text.Trim();
            string price = input_cr_price.Text.Trim();

            string gmail = input_cr_gmail.Text.Trim();
            string passport = input_cr_passport.Text.Trim();





            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(phnNum) ||
                string.IsNullOrWhiteSpace(gender) ||
                string.IsNullOrWhiteSpace(nationality) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(bedType) ||
                string.IsNullOrWhiteSpace(roomType) ||
                string.IsNullOrWhiteSpace(roomNo) ||
                string.IsNullOrWhiteSpace(price))
            {
                label_cr_error.Visible = true;


            }
            else
            {
                label_cr_error.Visible = false;

                if (!long.TryParse(input_cr_phnNum.Text, out long phone))
                {
                    MessageBox.Show("Only numbers allowed in Phone Number");
                    return;
                }
                else
                {
                    phnNum = input_cr_phnNum.Text.Trim();
                }

                DataSet ds = fnObj.getData($"select roomId from rooms where roomNO = '{roomNo}'");
                int roomId = int.Parse(ds.Tables[0].Rows[0][0].ToString());

                //string query = $"INSERT INTO customerRegistration (customerName, phoneNumber, gender, nationality, dateOfBirth, gmail, passport, address, bedType, roomType, roomNumber, roomPrice, checkIn, roomId) VALUES ('{name}', '{phnNum}', '{gender}', '{nationality}', '{dateOfBirth}', '{gmail}', '{passport}', '{address}', '{bedType}', '{roomType}', '{roomNo}', '{price}', '{checkIn}', '{roomId}')";
                //fnObj.setData(query, "customar registation successfull.");

                string query = @"INSERT INTO customerRegistration
                                (customerName, phoneNumber, gender, nationality, dateOfBirth,
                                 gmail, passport, address, bedType, roomType,
                                 roomNumber, roomPrice, checkIn, roomId)
                                VALUES
                                (@name, @phone, @gender, @nationality, @dob,
                                 @gmail, @passport, @address, @bedType, @roomType,
                                 @roomNo, @price, @checkIn, @roomId)";

                SqlConnection con = fnObj.getConnection();
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@phone", phnNum);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@nationality", nationality);
                cmd.Parameters.AddWithValue("@dob", dateOfBirth);

                cmd.Parameters.AddWithValue("@gmail", string.IsNullOrWhiteSpace(gmail) ? DBNull.Value : (object)gmail);
                cmd.Parameters.AddWithValue("@passport", string.IsNullOrWhiteSpace(passport) ? DBNull.Value : (object)passport);

                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@bedType", bedType);
                cmd.Parameters.AddWithValue("@roomType", roomType);
                cmd.Parameters.AddWithValue("@roomNo", roomNo);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@checkIn", checkIn);
                cmd.Parameters.AddWithValue("@roomId", roomId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                string updateBookingQuery = $"update rooms set booked = 'YES' where roomId = {roomId} ";
                fnObj.setData(updateBookingQuery, $"{roomNo} is booked");

                //MessageBox.Show(comboBox_cr_gender.SelectedIndex.ToString());
                ClearAllFields();

                //MessageBox.Show(input_cr_price.Text);

            }
        }

        private void UC_CustomarReg_Leave(object sender, EventArgs e)
        {
            ClearAllFields() ;
        }
    }
}
