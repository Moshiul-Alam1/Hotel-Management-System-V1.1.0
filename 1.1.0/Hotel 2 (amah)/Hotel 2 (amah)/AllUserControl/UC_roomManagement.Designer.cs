namespace Hotel_2__amah_.AllUserControl
{
    partial class UC_roomManagement
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_roomManagement));
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.DataGridView_RoomMang = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.checkBox_rm_want_to_update = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btn_rm_update = new Guna.UI2.WinForms.Guna2Button();
            this.btn_rm_cancel = new Guna.UI2.WinForms.Guna2Button();
            this.btn_rm_delete = new Guna.UI2.WinForms.Guna2Button();
            this.label_rm_error = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btn_rm_add = new Guna.UI2.WinForms.Guna2Button();
            this.input_rm_bedType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.input_rm_roomType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.input_rm_price = new Guna.UI2.WinForms.Guna2TextBox();
            this.input_rm_roomNum = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel7 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel6 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.label_rm_roomInfo_for_delete_update_roomID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.label_rm_roomInfo_for_delete_update_roomNO = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.input_rm_searchInput = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_rm_find = new Guna.UI2.WinForms.Guna2Button();
            this.ComboBox_rm_search = new Guna.UI2.WinForms.Guna2ComboBox();
            this.input_rm_priceRangeMin = new Guna.UI2.WinForms.Guna2TextBox();
            this.input_rm_priceRangeMax = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel9 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.checkBox_rm_priceRange = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btn_rm_All = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_RoomMang)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(1015, 41);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(288, 29);
            this.guna2HtmlLabel1.TabIndex = 0;
            this.guna2HtmlLabel1.Text = "Room Management Form";
            this.guna2HtmlLabel1.Click += new System.EventHandler(this.guna2HtmlLabel1_Click);
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.ForeColor = System.Drawing.SystemColors.Highlight;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(35, 41);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(113, 29);
            this.guna2HtmlLabel2.TabIndex = 0;
            this.guna2HtmlLabel2.Text = "All Rooms";
            this.guna2HtmlLabel2.Click += new System.EventHandler(this.guna2HtmlLabel1_Click);
            // 
            // DataGridView_RoomMang
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.DataGridView_RoomMang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGridView_RoomMang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DataGridView_RoomMang.ColumnHeadersHeight = 4;
            this.DataGridView_RoomMang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DataGridView_RoomMang.DefaultCellStyle = dataGridViewCellStyle3;
            this.DataGridView_RoomMang.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.DataGridView_RoomMang.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView_RoomMang.Location = new System.Drawing.Point(19, 121);
            this.DataGridView_RoomMang.Name = "DataGridView_RoomMang";
            this.DataGridView_RoomMang.RowHeadersVisible = false;
            this.DataGridView_RoomMang.RowHeadersWidth = 51;
            this.DataGridView_RoomMang.RowTemplate.Height = 24;
            this.DataGridView_RoomMang.Size = new System.Drawing.Size(914, 599);
            this.DataGridView_RoomMang.TabIndex = 1;
            this.DataGridView_RoomMang.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView_RoomMang.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataGridView_RoomMang.ThemeStyle.HeaderStyle.Height = 4;
            this.DataGridView_RoomMang.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataGridView_RoomMang.ThemeStyle.RowsStyle.Height = 24;
            this.DataGridView_RoomMang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_RoomMang_CellClick);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.checkBox_rm_want_to_update);
            this.guna2Panel1.Controls.Add(this.btn_rm_update);
            this.guna2Panel1.Controls.Add(this.btn_rm_cancel);
            this.guna2Panel1.Controls.Add(this.btn_rm_delete);
            this.guna2Panel1.Controls.Add(this.label_rm_error);
            this.guna2Panel1.Controls.Add(this.btn_rm_add);
            this.guna2Panel1.Controls.Add(this.input_rm_bedType);
            this.guna2Panel1.Controls.Add(this.input_rm_roomType);
            this.guna2Panel1.Controls.Add(this.input_rm_price);
            this.guna2Panel1.Controls.Add(this.input_rm_roomNum);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel7);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel6);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel5);
            this.guna2Panel1.Controls.Add(this.label_rm_roomInfo_for_delete_update_roomID);
            this.guna2Panel1.Controls.Add(this.label_rm_roomInfo_for_delete_update_roomNO);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel3);
            this.guna2Panel1.Location = new System.Drawing.Point(956, 121);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(443, 622);
            this.guna2Panel1.TabIndex = 2;
            // 
            // checkBox_rm_want_to_update
            // 
            this.checkBox_rm_want_to_update.AutoSize = true;
            this.checkBox_rm_want_to_update.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.checkBox_rm_want_to_update.CheckedState.BorderRadius = 0;
            this.checkBox_rm_want_to_update.CheckedState.BorderThickness = 0;
            this.checkBox_rm_want_to_update.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.checkBox_rm_want_to_update.Enabled = false;
            this.checkBox_rm_want_to_update.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_rm_want_to_update.Location = new System.Drawing.Point(242, 459);
            this.checkBox_rm_want_to_update.Name = "checkBox_rm_want_to_update";
            this.checkBox_rm_want_to_update.Size = new System.Drawing.Size(138, 20);
            this.checkBox_rm_want_to_update.TabIndex = 9;
            this.checkBox_rm_want_to_update.Text = "Want\'s to Update";
            this.checkBox_rm_want_to_update.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.checkBox_rm_want_to_update.UncheckedState.BorderRadius = 0;
            this.checkBox_rm_want_to_update.UncheckedState.BorderThickness = 0;
            this.checkBox_rm_want_to_update.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.checkBox_rm_want_to_update.CheckedChanged += new System.EventHandler(this.checkBox_rm_want_to_update_CheckedChanged);
            // 
            // btn_rm_update
            // 
            this.btn_rm_update.BorderRadius = 5;
            this.btn_rm_update.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_rm_update.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_update.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_update.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_rm_update.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_rm_update.Enabled = false;
            this.btn_rm_update.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rm_update.ForeColor = System.Drawing.Color.White;
            this.btn_rm_update.Location = new System.Drawing.Point(242, 485);
            this.btn_rm_update.Name = "btn_rm_update";
            this.btn_rm_update.Size = new System.Drawing.Size(125, 40);
            this.btn_rm_update.TabIndex = 8;
            this.btn_rm_update.Text = "Update";
            this.btn_rm_update.Click += new System.EventHandler(this.btn_rm_update_Click);
            // 
            // btn_rm_cancel
            // 
            this.btn_rm_cancel.BorderRadius = 5;
            this.btn_rm_cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_rm_cancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_cancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_cancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_rm_cancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_rm_cancel.Enabled = false;
            this.btn_rm_cancel.FillColor = System.Drawing.Color.Red;
            this.btn_rm_cancel.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rm_cancel.ForeColor = System.Drawing.Color.White;
            this.btn_rm_cancel.Location = new System.Drawing.Point(59, 548);
            this.btn_rm_cancel.Name = "btn_rm_cancel";
            this.btn_rm_cancel.Size = new System.Drawing.Size(125, 40);
            this.btn_rm_cancel.TabIndex = 7;
            this.btn_rm_cancel.Text = "Cance";
            this.btn_rm_cancel.Click += new System.EventHandler(this.btn_rm_cancel_Click);
            // 
            // btn_rm_delete
            // 
            this.btn_rm_delete.BorderRadius = 5;
            this.btn_rm_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_rm_delete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_delete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_delete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_rm_delete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_rm_delete.Enabled = false;
            this.btn_rm_delete.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rm_delete.ForeColor = System.Drawing.Color.White;
            this.btn_rm_delete.Location = new System.Drawing.Point(59, 485);
            this.btn_rm_delete.Name = "btn_rm_delete";
            this.btn_rm_delete.Size = new System.Drawing.Size(125, 40);
            this.btn_rm_delete.TabIndex = 7;
            this.btn_rm_delete.Text = "Delete";
            this.btn_rm_delete.Click += new System.EventHandler(this.btn_rm_delete_Click);
            // 
            // label_rm_error
            // 
            this.label_rm_error.BackColor = System.Drawing.Color.Transparent;
            this.label_rm_error.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_rm_error.ForeColor = System.Drawing.Color.Red;
            this.label_rm_error.Location = new System.Drawing.Point(45, 397);
            this.label_rm_error.Name = "label_rm_error";
            this.label_rm_error.Size = new System.Drawing.Size(122, 18);
            this.label_rm_error.TabIndex = 6;
            this.label_rm_error.Text = "Fill All Of The Value";
            this.label_rm_error.Visible = false;
            // 
            // btn_rm_add
            // 
            this.btn_rm_add.BorderRadius = 5;
            this.btn_rm_add.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_rm_add.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btn_rm_add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_rm_add.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_add.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_add.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_rm_add.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_rm_add.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rm_add.ForeColor = System.Drawing.Color.White;
            this.btn_rm_add.Location = new System.Drawing.Point(262, 387);
            this.btn_rm_add.Name = "btn_rm_add";
            this.btn_rm_add.Size = new System.Drawing.Size(105, 40);
            this.btn_rm_add.TabIndex = 5;
            this.btn_rm_add.Text = "Add ";
            this.btn_rm_add.Click += new System.EventHandler(this.btn_rm_add_Click);
            // 
            // input_rm_bedType
            // 
            this.input_rm_bedType.BackColor = System.Drawing.Color.Transparent;
            this.input_rm_bedType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.input_rm_bedType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.input_rm_bedType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_bedType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_bedType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.input_rm_bedType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.input_rm_bedType.ItemHeight = 30;
            this.input_rm_bedType.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4"});
            this.input_rm_bedType.Location = new System.Drawing.Point(45, 237);
            this.input_rm_bedType.Name = "input_rm_bedType";
            this.input_rm_bedType.Size = new System.Drawing.Size(322, 36);
            this.input_rm_bedType.TabIndex = 4;
            // 
            // input_rm_roomType
            // 
            this.input_rm_roomType.BackColor = System.Drawing.Color.Transparent;
            this.input_rm_roomType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.input_rm_roomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.input_rm_roomType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_roomType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_roomType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.input_rm_roomType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.input_rm_roomType.ItemHeight = 30;
            this.input_rm_roomType.Items.AddRange(new object[] {
            "AC",
            "NON-AC"});
            this.input_rm_roomType.Location = new System.Drawing.Point(45, 152);
            this.input_rm_roomType.Name = "input_rm_roomType";
            this.input_rm_roomType.Size = new System.Drawing.Size(322, 36);
            this.input_rm_roomType.TabIndex = 4;
            // 
            // input_rm_price
            // 
            this.input_rm_price.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_rm_price.DefaultText = "";
            this.input_rm_price.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_rm_price.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_rm_price.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_price.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_price.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_price.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_rm_price.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_price.Location = new System.Drawing.Point(45, 321);
            this.input_rm_price.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_rm_price.Name = "input_rm_price";
            this.input_rm_price.PlaceholderText = "";
            this.input_rm_price.SelectedText = "";
            this.input_rm_price.Size = new System.Drawing.Size(322, 39);
            this.input_rm_price.TabIndex = 3;
            // 
            // input_rm_roomNum
            // 
            this.input_rm_roomNum.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_rm_roomNum.DefaultText = "";
            this.input_rm_roomNum.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_rm_roomNum.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_rm_roomNum.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_roomNum.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_roomNum.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_roomNum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_rm_roomNum.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_roomNum.Location = new System.Drawing.Point(45, 67);
            this.input_rm_roomNum.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_rm_roomNum.Name = "input_rm_roomNum";
            this.input_rm_roomNum.PlaceholderText = "";
            this.input_rm_roomNum.SelectedText = "";
            this.input_rm_roomNum.Size = new System.Drawing.Size(322, 39);
            this.input_rm_roomNum.TabIndex = 3;
            // 
            // guna2HtmlLabel7
            // 
            this.guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel7.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel7.Location = new System.Drawing.Point(45, 208);
            this.guna2HtmlLabel7.Name = "guna2HtmlLabel7";
            this.guna2HtmlLabel7.Size = new System.Drawing.Size(85, 23);
            this.guna2HtmlLabel7.TabIndex = 2;
            this.guna2HtmlLabel7.Text = "Bed Type:";
            // 
            // guna2HtmlLabel6
            // 
            this.guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel6.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel6.Location = new System.Drawing.Point(45, 291);
            this.guna2HtmlLabel6.Name = "guna2HtmlLabel6";
            this.guna2HtmlLabel6.Size = new System.Drawing.Size(48, 23);
            this.guna2HtmlLabel6.TabIndex = 2;
            this.guna2HtmlLabel6.Text = "Price:";
            this.guna2HtmlLabel6.Click += new System.EventHandler(this.guna2HtmlLabel6_Click);
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(45, 123);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(99, 23);
            this.guna2HtmlLabel5.TabIndex = 2;
            this.guna2HtmlLabel5.Text = "Room Type:";
            // 
            // label_rm_roomInfo_for_delete_update_roomID
            // 
            this.label_rm_roomInfo_for_delete_update_roomID.AutoSize = false;
            this.label_rm_roomInfo_for_delete_update_roomID.BackColor = System.Drawing.Color.Transparent;
            this.label_rm_roomInfo_for_delete_update_roomID.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_rm_roomInfo_for_delete_update_roomID.ForeColor = System.Drawing.Color.Red;
            this.label_rm_roomInfo_for_delete_update_roomID.Location = new System.Drawing.Point(201, 547);
            this.label_rm_roomInfo_for_delete_update_roomID.Name = "label_rm_roomInfo_for_delete_update_roomID";
            this.label_rm_roomInfo_for_delete_update_roomID.Size = new System.Drawing.Size(212, 23);
            this.label_rm_roomInfo_for_delete_update_roomID.TabIndex = 0;
            this.label_rm_roomInfo_for_delete_update_roomID.Text = "Room ID:";
            this.label_rm_roomInfo_for_delete_update_roomID.Visible = false;
            // 
            // label_rm_roomInfo_for_delete_update_roomNO
            // 
            this.label_rm_roomInfo_for_delete_update_roomNO.AutoSize = false;
            this.label_rm_roomInfo_for_delete_update_roomNO.BackColor = System.Drawing.Color.Transparent;
            this.label_rm_roomInfo_for_delete_update_roomNO.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_rm_roomInfo_for_delete_update_roomNO.ForeColor = System.Drawing.Color.Red;
            this.label_rm_roomInfo_for_delete_update_roomNO.Location = new System.Drawing.Point(201, 576);
            this.label_rm_roomInfo_for_delete_update_roomNO.Name = "label_rm_roomInfo_for_delete_update_roomNO";
            this.label_rm_roomInfo_for_delete_update_roomNO.Size = new System.Drawing.Size(212, 23);
            this.label_rm_roomInfo_for_delete_update_roomNO.TabIndex = 0;
            this.label_rm_roomInfo_for_delete_update_roomNO.Text = "Room No: ";
            this.label_rm_roomInfo_for_delete_update_roomNO.Visible = false;
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(45, 37);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(126, 23);
            this.guna2HtmlLabel3.TabIndex = 0;
            this.guna2HtmlLabel3.Text = "Room Number:";
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 10;
            this.guna2Elipse1.TargetControl = this;
            // 
            // input_rm_searchInput
            // 
            this.input_rm_searchInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_rm_searchInput.DefaultText = "";
            this.input_rm_searchInput.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_rm_searchInput.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_rm_searchInput.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_searchInput.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_searchInput.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_searchInput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_rm_searchInput.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_searchInput.Location = new System.Drawing.Point(168, 40);
            this.input_rm_searchInput.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_rm_searchInput.Name = "input_rm_searchInput";
            this.input_rm_searchInput.PlaceholderText = "Search By";
            this.input_rm_searchInput.SelectedText = "";
            this.input_rm_searchInput.Size = new System.Drawing.Size(278, 36);
            this.input_rm_searchInput.TabIndex = 3;
            this.input_rm_searchInput.TextChanged += new System.EventHandler(this.guna2TextBox1_TextChanged_1);
            // 
            // btn_rm_find
            // 
            this.btn_rm_find.BorderRadius = 5;
            this.btn_rm_find.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_rm_find.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_rm_find.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_find.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_find.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_rm_find.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_rm_find.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rm_find.ForeColor = System.Drawing.Color.White;
            this.btn_rm_find.Image = ((System.Drawing.Image)(resources.GetObject("btn_rm_find.Image")));
            this.btn_rm_find.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_rm_find.Location = new System.Drawing.Point(690, 40);
            this.btn_rm_find.Name = "btn_rm_find";
            this.btn_rm_find.Size = new System.Drawing.Size(113, 35);
            this.btn_rm_find.TabIndex = 4;
            this.btn_rm_find.Text = "Find";
            this.btn_rm_find.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_rm_find.Click += new System.EventHandler(this.btn_rm_find_Click);
            // 
            // ComboBox_rm_search
            // 
            this.ComboBox_rm_search.BackColor = System.Drawing.Color.Transparent;
            this.ComboBox_rm_search.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ComboBox_rm_search.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ComboBox_rm_search.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ComboBox_rm_search.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ComboBox_rm_search.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ComboBox_rm_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.ComboBox_rm_search.ItemHeight = 30;
            this.ComboBox_rm_search.Items.AddRange(new object[] {
            "Room Number",
            "Room Type",
            "Bed Type",
            "Price"});
            this.ComboBox_rm_search.Location = new System.Drawing.Point(483, 38);
            this.ComboBox_rm_search.Name = "ComboBox_rm_search";
            this.ComboBox_rm_search.Size = new System.Drawing.Size(180, 36);
            this.ComboBox_rm_search.TabIndex = 5;
            this.ComboBox_rm_search.SelectedIndexChanged += new System.EventHandler(this.guna2ComboBox1_SelectedIndexChanged);
            // 
            // input_rm_priceRangeMin
            // 
            this.input_rm_priceRangeMin.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_rm_priceRangeMin.DefaultText = "";
            this.input_rm_priceRangeMin.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_rm_priceRangeMin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_rm_priceRangeMin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_priceRangeMin.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_priceRangeMin.Enabled = false;
            this.input_rm_priceRangeMin.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_priceRangeMin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_rm_priceRangeMin.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_priceRangeMin.Location = new System.Drawing.Point(256, 84);
            this.input_rm_priceRangeMin.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_rm_priceRangeMin.Name = "input_rm_priceRangeMin";
            this.input_rm_priceRangeMin.PlaceholderText = "min";
            this.input_rm_priceRangeMin.SelectedText = "";
            this.input_rm_priceRangeMin.Size = new System.Drawing.Size(187, 30);
            this.input_rm_priceRangeMin.TabIndex = 6;
            this.input_rm_priceRangeMin.TextChanged += new System.EventHandler(this.guna2TextBox1_TextChanged_2);
            // 
            // input_rm_priceRangeMax
            // 
            this.input_rm_priceRangeMax.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_rm_priceRangeMax.DefaultText = "";
            this.input_rm_priceRangeMax.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_rm_priceRangeMax.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_rm_priceRangeMax.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_priceRangeMax.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_rm_priceRangeMax.Enabled = false;
            this.input_rm_priceRangeMax.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_priceRangeMax.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_rm_priceRangeMax.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_rm_priceRangeMax.Location = new System.Drawing.Point(483, 84);
            this.input_rm_priceRangeMax.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_rm_priceRangeMax.Name = "input_rm_priceRangeMax";
            this.input_rm_priceRangeMax.PlaceholderText = "max";
            this.input_rm_priceRangeMax.SelectedText = "";
            this.input_rm_priceRangeMax.Size = new System.Drawing.Size(180, 30);
            this.input_rm_priceRangeMax.TabIndex = 6;
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(162, 91);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(85, 18);
            this.guna2HtmlLabel4.TabIndex = 7;
            this.guna2HtmlLabel4.Text = "Price Range:";
            this.guna2HtmlLabel4.Click += new System.EventHandler(this.guna2HtmlLabel4_Click_1);
            // 
            // guna2HtmlLabel9
            // 
            this.guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel9.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.guna2HtmlLabel9.Location = new System.Drawing.Point(453, 91);
            this.guna2HtmlLabel9.Name = "guna2HtmlLabel9";
            this.guna2HtmlLabel9.Size = new System.Drawing.Size(15, 18);
            this.guna2HtmlLabel9.TabIndex = 9;
            this.guna2HtmlLabel9.Text = "to";
            // 
            // checkBox_rm_priceRange
            // 
            this.checkBox_rm_priceRange.AutoSize = true;
            this.checkBox_rm_priceRange.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.checkBox_rm_priceRange.CheckedState.BorderRadius = 0;
            this.checkBox_rm_priceRange.CheckedState.BorderThickness = 0;
            this.checkBox_rm_priceRange.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.checkBox_rm_priceRange.Enabled = false;
            this.checkBox_rm_priceRange.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_rm_priceRange.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.checkBox_rm_priceRange.Location = new System.Drawing.Point(680, 89);
            this.checkBox_rm_priceRange.Name = "checkBox_rm_priceRange";
            this.checkBox_rm_priceRange.Size = new System.Drawing.Size(91, 20);
            this.checkBox_rm_priceRange.TabIndex = 10;
            this.checkBox_rm_priceRange.Text = "By Range";
            this.checkBox_rm_priceRange.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.checkBox_rm_priceRange.UncheckedState.BorderRadius = 0;
            this.checkBox_rm_priceRange.UncheckedState.BorderThickness = 0;
            this.checkBox_rm_priceRange.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.checkBox_rm_priceRange.CheckedChanged += new System.EventHandler(this.checkBox_rm_priceRange_CheckedChanged);
            // 
            // btn_rm_All
            // 
            this.btn_rm_All.BorderRadius = 5;
            this.btn_rm_All.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_rm_All.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_All.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_rm_All.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_rm_All.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_rm_All.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rm_All.ForeColor = System.Drawing.Color.White;
            this.btn_rm_All.Location = new System.Drawing.Point(45, 77);
            this.btn_rm_All.Name = "btn_rm_All";
            this.btn_rm_All.Size = new System.Drawing.Size(70, 32);
            this.btn_rm_All.TabIndex = 11;
            this.btn_rm_All.Text = "ALL";
            this.btn_rm_All.Click += new System.EventHandler(this.btn_rm_All_Click);
            // 
            // UC_roomManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_rm_All);
            this.Controls.Add(this.checkBox_rm_priceRange);
            this.Controls.Add(this.guna2HtmlLabel9);
            this.Controls.Add(this.guna2HtmlLabel4);
            this.Controls.Add(this.input_rm_priceRangeMax);
            this.Controls.Add(this.input_rm_priceRangeMin);
            this.Controls.Add(this.ComboBox_rm_search);
            this.Controls.Add(this.btn_rm_find);
            this.Controls.Add(this.input_rm_searchInput);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.DataGridView_RoomMang);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Name = "UC_roomManagement";
            this.Size = new System.Drawing.Size(1430, 824);
            this.Load += new System.EventHandler(this.UC_roomManagement_Load);
            this.VisibleChanged += new System.EventHandler(this.UC_roomManagement_VisibleChanged);
            this.Leave += new System.EventHandler(this.UC_roomManagement_Leave);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_RoomMang)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_RoomMang;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel7;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel6;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2TextBox input_rm_price;
        private Guna.UI2.WinForms.Guna2TextBox input_rm_roomNum;
        private Guna.UI2.WinForms.Guna2ComboBox input_rm_bedType;
        private Guna.UI2.WinForms.Guna2ComboBox input_rm_roomType;
        private Guna.UI2.WinForms.Guna2Button btn_rm_add;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2HtmlLabel label_rm_error;
        private Guna.UI2.WinForms.Guna2TextBox input_rm_searchInput;
        private Guna.UI2.WinForms.Guna2Button btn_rm_find;
        private Guna.UI2.WinForms.Guna2ComboBox ComboBox_rm_search;
        private Guna.UI2.WinForms.Guna2TextBox input_rm_priceRangeMax;
        private Guna.UI2.WinForms.Guna2TextBox input_rm_priceRangeMin;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel9;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2CheckBox checkBox_rm_priceRange;
        private Guna.UI2.WinForms.Guna2Button btn_rm_update;
        private Guna.UI2.WinForms.Guna2Button btn_rm_delete;
        private Guna.UI2.WinForms.Guna2Button btn_rm_cancel;
        private Guna.UI2.WinForms.Guna2Button btn_rm_All;
        private Guna.UI2.WinForms.Guna2CheckBox checkBox_rm_want_to_update;
        private Guna.UI2.WinForms.Guna2HtmlLabel label_rm_roomInfo_for_delete_update_roomNO;
        private Guna.UI2.WinForms.Guna2HtmlLabel label_rm_roomInfo_for_delete_update_roomID;
    }
}
