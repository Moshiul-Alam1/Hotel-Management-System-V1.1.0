namespace Hotel_2__amah_.AllUserControl
{
    partial class UC_checkOut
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
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.dataGridView_co_grid = new Guna.UI2.WinForms.Guna2DataGridView();
            this.input_co_find = new Guna.UI2.WinForms.Guna2TextBox();
            this.comboBox_co_findBy = new Guna.UI2.WinForms.Guna2ComboBox();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.input_co_name = new Guna.UI2.WinForms.Guna2TextBox();
            this.input_co_roomNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2TextBox4 = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.DateTimePicker_co_checkOutDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.label_co_error = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btn_co_checkOut = new Guna.UI2.WinForms.Guna2Button();
            this.input_cr_id = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_co_grid)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.TargetControl = this;
            // 
            // dataGridView_co_grid
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dataGridView_co_grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_co_grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView_co_grid.ColumnHeadersHeight = 4;
            this.dataGridView_co_grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView_co_grid.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView_co_grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dataGridView_co_grid.Location = new System.Drawing.Point(21, 94);
            this.dataGridView_co_grid.Name = "dataGridView_co_grid";
            this.dataGridView_co_grid.RowHeadersVisible = false;
            this.dataGridView_co_grid.RowHeadersWidth = 51;
            this.dataGridView_co_grid.RowTemplate.Height = 24;
            this.dataGridView_co_grid.Size = new System.Drawing.Size(1358, 532);
            this.dataGridView_co_grid.TabIndex = 1;
            this.dataGridView_co_grid.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dataGridView_co_grid.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView_co_grid.ThemeStyle.HeaderStyle.Height = 4;
            this.dataGridView_co_grid.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView_co_grid.ThemeStyle.RowsStyle.Height = 24;
            this.dataGridView_co_grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_co_grid_CellClick);
            // 
            // input_co_find
            // 
            this.input_co_find.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_co_find.DefaultText = "";
            this.input_co_find.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_co_find.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_co_find.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_co_find.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_co_find.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_co_find.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_co_find.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_co_find.Location = new System.Drawing.Point(295, 39);
            this.input_co_find.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_co_find.Name = "input_co_find";
            this.input_co_find.PlaceholderText = "find..";
            this.input_co_find.SelectedText = "";
            this.input_co_find.Size = new System.Drawing.Size(254, 48);
            this.input_co_find.TabIndex = 2;
            this.input_co_find.TextChanged += new System.EventHandler(this.input_co_find_TextChanged);
            // 
            // comboBox_co_findBy
            // 
            this.comboBox_co_findBy.BackColor = System.Drawing.Color.Transparent;
            this.comboBox_co_findBy.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBox_co_findBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_co_findBy.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.comboBox_co_findBy.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.comboBox_co_findBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBox_co_findBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.comboBox_co_findBy.ItemHeight = 30;
            this.comboBox_co_findBy.Items.AddRange(new object[] {
            "Room Number",
            "Name"});
            this.comboBox_co_findBy.Location = new System.Drawing.Point(555, 39);
            this.comboBox_co_findBy.Name = "comboBox_co_findBy";
            this.comboBox_co_findBy.Size = new System.Drawing.Size(244, 36);
            this.comboBox_co_findBy.TabIndex = 3;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(46, 46);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(125, 29);
            this.guna2HtmlLabel1.TabIndex = 4;
            this.guna2HtmlLabel1.Text = "Chech Out";
            // 
            // input_co_name
            // 
            this.input_co_name.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_co_name.DefaultText = "";
            this.input_co_name.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_co_name.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_co_name.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_co_name.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_co_name.Enabled = false;
            this.input_co_name.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_co_name.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_co_name.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_co_name.Location = new System.Drawing.Point(210, 684);
            this.input_co_name.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_co_name.Name = "input_co_name";
            this.input_co_name.PlaceholderText = "Name";
            this.input_co_name.SelectedText = "";
            this.input_co_name.Size = new System.Drawing.Size(312, 48);
            this.input_co_name.TabIndex = 2;
            // 
            // input_co_roomNumber
            // 
            this.input_co_roomNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_co_roomNumber.DefaultText = "";
            this.input_co_roomNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_co_roomNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_co_roomNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_co_roomNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_co_roomNumber.Enabled = false;
            this.input_co_roomNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_co_roomNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_co_roomNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_co_roomNumber.Location = new System.Drawing.Point(540, 684);
            this.input_co_roomNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_co_roomNumber.Name = "input_co_roomNumber";
            this.input_co_roomNumber.PlaceholderText = "Room Number";
            this.input_co_roomNumber.SelectedText = "";
            this.input_co_roomNumber.Size = new System.Drawing.Size(312, 48);
            this.input_co_roomNumber.TabIndex = 2;
            // 
            // guna2TextBox4
            // 
            this.guna2TextBox4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.guna2TextBox4.DefaultText = "";
            this.guna2TextBox4.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.guna2TextBox4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.guna2TextBox4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox4.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox4.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2TextBox4.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox4.Location = new System.Drawing.Point(1720, 356);
            this.guna2TextBox4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.guna2TextBox4.Name = "guna2TextBox4";
            this.guna2TextBox4.PlaceholderText = "find by..";
            this.guna2TextBox4.SelectedText = "";
            this.guna2TextBox4.Size = new System.Drawing.Size(254, 48);
            this.guna2TextBox4.TabIndex = 2;
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(210, 654);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(54, 23);
            this.guna2HtmlLabel4.TabIndex = 5;
            this.guna2HtmlLabel4.Text = "Name";
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(540, 654);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(121, 23);
            this.guna2HtmlLabel2.TabIndex = 5;
            this.guna2HtmlLabel2.Text = "Room Number";
            // 
            // DateTimePicker_co_checkOutDate
            // 
            this.DateTimePicker_co_checkOutDate.Checked = true;
            this.DateTimePicker_co_checkOutDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.DateTimePicker_co_checkOutDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateTimePicker_co_checkOutDate.Location = new System.Drawing.Point(861, 683);
            this.DateTimePicker_co_checkOutDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.DateTimePicker_co_checkOutDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.DateTimePicker_co_checkOutDate.Name = "DateTimePicker_co_checkOutDate";
            this.DateTimePicker_co_checkOutDate.Size = new System.Drawing.Size(312, 36);
            this.DateTimePicker_co_checkOutDate.TabIndex = 6;
            this.DateTimePicker_co_checkOutDate.Value = new System.DateTime(2026, 6, 11, 12, 48, 24, 149);
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(861, 654);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(143, 23);
            this.guna2HtmlLabel3.TabIndex = 5;
            this.guna2HtmlLabel3.Text = "Check Out Date";
            // 
            // label_co_error
            // 
            this.label_co_error.BackColor = System.Drawing.Color.Transparent;
            this.label_co_error.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_co_error.ForeColor = System.Drawing.Color.Red;
            this.label_co_error.Location = new System.Drawing.Point(1267, 653);
            this.label_co_error.Name = "label_co_error";
            this.label_co_error.Size = new System.Drawing.Size(65, 18);
            this.label_co_error.TabIndex = 7;
            this.label_co_error.Text = "Fill All Info";
            this.label_co_error.Visible = false;
            // 
            // btn_co_checkOut
            // 
            this.btn_co_checkOut.BorderRadius = 5;
            this.btn_co_checkOut.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_co_checkOut.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_co_checkOut.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_co_checkOut.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_co_checkOut.Enabled = false;
            this.btn_co_checkOut.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_co_checkOut.ForeColor = System.Drawing.Color.White;
            this.btn_co_checkOut.Location = new System.Drawing.Point(1221, 683);
            this.btn_co_checkOut.Name = "btn_co_checkOut";
            this.btn_co_checkOut.Size = new System.Drawing.Size(161, 48);
            this.btn_co_checkOut.TabIndex = 8;
            this.btn_co_checkOut.Text = "Check Out";
            this.btn_co_checkOut.Click += new System.EventHandler(this.btn_co_checkOut_Click);
            // 
            // input_cr_id
            // 
            this.input_cr_id.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.input_cr_id.DefaultText = "";
            this.input_cr_id.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.input_cr_id.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.input_cr_id.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_cr_id.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.input_cr_id.Enabled = false;
            this.input_cr_id.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_cr_id.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.input_cr_id.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.input_cr_id.Location = new System.Drawing.Point(57, 684);
            this.input_cr_id.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.input_cr_id.Name = "input_cr_id";
            this.input_cr_id.PlaceholderText = "Customar id ";
            this.input_cr_id.SelectedText = "";
            this.input_cr_id.Size = new System.Drawing.Size(136, 48);
            this.input_cr_id.TabIndex = 2;
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(57, 654);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(21, 23);
            this.guna2HtmlLabel5.TabIndex = 5;
            this.guna2HtmlLabel5.Text = "ID";
            // 
            // UC_checkOut
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_co_checkOut);
            this.Controls.Add(this.label_co_error);
            this.Controls.Add(this.DateTimePicker_co_checkOutDate);
            this.Controls.Add(this.guna2HtmlLabel3);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.guna2HtmlLabel5);
            this.Controls.Add(this.guna2HtmlLabel4);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.comboBox_co_findBy);
            this.Controls.Add(this.guna2TextBox4);
            this.Controls.Add(this.input_co_roomNumber);
            this.Controls.Add(this.input_cr_id);
            this.Controls.Add(this.input_co_name);
            this.Controls.Add(this.input_co_find);
            this.Controls.Add(this.dataGridView_co_grid);
            this.Name = "UC_checkOut";
            this.Size = new System.Drawing.Size(1422, 773);
            this.Load += new System.EventHandler(this.UC_checkOut_Load);
            this.VisibleChanged += new System.EventHandler(this.UC_checkOut_VisibleChanged);
            this.Leave += new System.EventHandler(this.UC_checkOut_Leave);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_co_grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2ComboBox comboBox_co_findBy;
        private Guna.UI2.WinForms.Guna2TextBox input_co_find;
        private Guna.UI2.WinForms.Guna2DataGridView dataGridView_co_grid;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox4;
        private Guna.UI2.WinForms.Guna2TextBox input_co_roomNumber;
        private Guna.UI2.WinForms.Guna2TextBox input_co_name;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateTimePicker_co_checkOutDate;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel label_co_error;
        private Guna.UI2.WinForms.Guna2Button btn_co_checkOut;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2TextBox input_cr_id;
    }
}
