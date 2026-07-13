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
    public partial class UC_customarDetails : UserControl
    {

        //+++=========================================== Global method ==============================
        Function fnObj = new Function();

        bool selectedIndxChangefromFindBtn = false;
        

        private void showDataOnGrid(string query)
        {
            DataSet ds = fnObj.getData(query);
            dataGridView_cd_grid.DataSource = ds.Tables[0];
            
        }

        private void clearAllField()
        {
            input_cd_name.Text = string.Empty;
            input_cd_roomNum.Text = string.Empty;
            dateTimePicker_cd_from.Value = DateTime.Now;
            dateTimePicker_cd_to.Value = DateTime.Now;
            
        }

        //================================================ global method end -===============================
        public UC_customarDetails()
        {
            InitializeComponent();
        }

        private void UC_customarDetails_Load(object sender, EventArgs e)
        {
            string query = $"select customerName, roomNumber, roomType, bedType, roomPrice as price , phoneNumber as phone, gender, nationality, dateOfBirth, gmail, passport, address, checkIn, checkOut  from customerRegistration";
            showDataOnGrid(query);
            comboBox_cd_filterByCatgory.SelectedIndex = 0;
        }

        private void comboBox_cd_filterByCatgory_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (selectedIndxChangefromFindBtn)
            {
                selectedIndxChangefromFindBtn = false;
                return;
            }

            //MessageBox.Show(comboBox_cd_filterByCatgory.Text);
            if (comboBox_cd_filterByCatgory.SelectedIndex == 0)
            {
                string query = $"select customerName, roomNumber, roomType, bedType, roomPrice as price , phoneNumber as phone, gender, nationality, dateOfBirth, gmail, passport, address, checkIn, checkOut  from customerRegistration";
                showDataOnGrid(query);
            }else if(comboBox_cd_filterByCatgory.SelectedIndex == 1)
            {
                string query = $"select customerName, roomNumber, roomType, bedType, roomPrice as price , phoneNumber as phone, gender, nationality, dateOfBirth, gmail, passport, address, checkIn, checkOut  from customerRegistration where checkOutStatus = 'NO'";
                showDataOnGrid(query);
            }else if(comboBox_cd_filterByCatgory.SelectedIndex == 2)
            {
                string query = $"select customerName, roomNumber, roomType, bedType, roomPrice as price , phoneNumber as phone, gender, nationality, dateOfBirth, gmail, passport, address, checkIn, checkOut  from customerRegistration where checkOutStatus = 'YES'";
                showDataOnGrid(query);
            }
            clearAllField();
                
        }

        private void checkBox_cd_dateRange_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox_cd_dateRange.Checked == true)
            {
                dateTimePicker_cd_to.Enabled = true;
                dateTimePicker_cd_from.Enabled = true;
            }
            else
            {
                dateTimePicker_cd_to.Enabled = false;
                dateTimePicker_cd_from.Enabled = false;
            }
        }

        private void btn_cd_find_Click(object sender, EventArgs e)
        {
            
            string name = input_cd_name.Text.Trim();
            string roomNum = input_cd_roomNum.Text.Trim();
            string dateFrom = dateTimePicker_cd_from.Value.ToString("yyyy-MM-dd");
            string dateTo = dateTimePicker_cd_to.Value.ToString("yyyy-MM-dd");
            if(checkBox_cd_dateRange.Checked == true)
            {
                //MessageBox.Show("" + dateFrom + dateTo);
                string query = $"select customerName, roomNumber, roomType, bedType, roomPrice as price , phoneNumber as phone, gender, nationality, dateOfBirth, gmail, passport, address, checkIn, checkOut  from customerRegistration where customerName like '%{name}%' and roomNumber like '%{roomNum}%' and (CAST(checkIn as Date) >= '{dateFrom}' and CAST(checkIn as Date) <= '{dateTo}')";
                showDataOnGrid(query);
            }
            else
            {

                string query = $"select customerName, roomNumber, roomType, bedType, roomPrice as price , phoneNumber as phone, gender, nationality, dateOfBirth, gmail, passport, address, checkIn, checkOut  from customerRegistration where customerName like '%{name}%' and roomNumber like '%{roomNum}%'";
                showDataOnGrid (query);
            }

            //MessageBox.Show("" + comboBox_cd_filterByCatgory.SelectedIndex);
            selectedIndxChangefromFindBtn = true;
            comboBox_cd_filterByCatgory.SelectedIndex = 0;
        }

        private void UC_customarDetails_Leave(object sender, EventArgs e)
        {
            selectedIndxChangefromFindBtn = false;
            comboBox_cd_filterByCatgory.SelectedIndex = 0;
            clearAllField();
        }

        private void UC_customarDetails_VisibleChanged(object sender, EventArgs e)
        {
            string query = $"select customerName, roomNumber, roomType, bedType, roomPrice as price , phoneNumber as phone, gender, nationality, dateOfBirth, gmail, passport, address, checkIn, checkOut  from customerRegistration";
            showDataOnGrid(query);
        }
    }
}
