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
    public partial class UC_checkOut : UserControl
    {

        //=========================================== global method ===============================
        Function fnObj = new Function();
        
        private void showDataOnGridView(string query)
        {
            DataSet ds = fnObj.getData(query);
            dataGridView_co_grid.DataSource = ds.Tables[0];
            
        }

        private void UpdateCheckOutList()
        {
            int id = int.Parse(input_cr_id.Text);
            string name = input_co_name.Text;
            string roomNumber = input_co_roomNumber.Text;
            DateTime checkOutDate = DateTimePicker_co_checkOutDate.Value;
            string query1 = $"UPDATE customerRegistration SET checkOut = '{checkOutDate}', checkOutStatus = 'YES' WHERE customerID = {id} update rooms set booked = 'NO' where roomNo = '{roomNumber}';" ;
            fnObj.setData(query1, "check out successfull.");
        }


        private void clearAllField()
        {
            input_co_name.Text = string.Empty;
            input_co_roomNumber.Text = string.Empty;
            DateTimePicker_co_checkOutDate.Value = DateTime.Now;
            input_cr_id.Text = string.Empty;
            input_co_find.Text = string.Empty;
            comboBox_co_findBy.SelectedIndex = 0;
     
        }

        //============================= global method end -==========================================
        public UC_checkOut()
        {
            InitializeComponent();
        }

        private void UC_checkOut_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("load");
            comboBox_co_findBy.SelectedIndex = 0;
            string query = $"select cr.customerID as id,  rm.roomNo, cr.customerName, rm.roomType, rm.bedType, rm.price, cr.phoneNumber, cr.gender, cr.nationality, cr.dateOfBirth, cr.address, cr.gmail, cr.passport  from customerRegistration as cr inner join rooms as rm on cr.roomId = rm.roomId where cr.checkOutStatus = 'NO'";
            showDataOnGridView (query);
        }

        private void input_co_find_TextChanged(object sender, EventArgs e)
        {
            string findByText = comboBox_co_findBy.Text;
            string valueText = input_co_find.Text.Trim();
            if(findByText == "Room Number")
            {

                string query = $"select cr.customerID as id, rm.roomNo, cr.customerName, rm.roomType, rm.bedType, rm.price, cr.phoneNumber, cr.gender, cr.nationality, cr.dateOfBirth, cr.address, cr.gmail, cr.passport  from customerRegistration as cr inner join rooms as rm on cr.roomId = rm.roomId where cr.checkOutStatus = 'NO' and rm.roomNo like '{valueText}%'" ;
                showDataOnGridView(query);
                //MessageBox.Show(valueText);
            }
            else
            {
                string query = $"select cr.customerID as id, rm.roomNo, cr.customerName, rm.roomType, rm.bedType, rm.price, cr.phoneNumber, cr.gender, cr.nationality, cr.dateOfBirth, cr.address, cr.gmail, cr.passport  from customerRegistration as cr inner join rooms as rm on cr.roomId = rm.roomId where cr.checkOutStatus = 'NO' and cr.customerName like '{valueText}%'";
                showDataOnGridView(query);
            }
        }

        private void dataGridView_co_grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView_co_grid.Rows[e.RowIndex];

                input_co_name.Text = row.Cells["customerName"].Value.ToString();
                input_co_roomNumber.Text = row.Cells["roomNo"].Value.ToString();
                input_cr_id.Text = row.Cells["id"].Value.ToString();
                btn_co_checkOut.Enabled = true;

            }
        }

        private void btn_co_checkOut_Click(object sender, EventArgs e)
        {
            

            DialogResult result = MessageBox.Show("are you sure?","Confirm Check Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question );

            if (result == DialogResult.Yes)
            {
                UpdateCheckOutList();
                UC_checkOut_Load(this, e);
                clearAllField();
            }
            else
            {
           
                MessageBox.Show("Check out cancelled.");
            }
        }

        private void UC_checkOut_Leave(object sender, EventArgs e)
        {
            clearAllField();
        }

        private void UC_checkOut_VisibleChanged(object sender, EventArgs e)
        {
            string query = $"select cr.customerID as id,  rm.roomNo, cr.customerName, rm.roomType, rm.bedType, rm.price, cr.phoneNumber, cr.gender, cr.nationality, cr.dateOfBirth, cr.address, cr.gmail, cr.passport  from customerRegistration as cr inner join rooms as rm on cr.roomId = rm.roomId where cr.checkOutStatus = 'NO'";
            showDataOnGridView(query);
        }
    }
}
