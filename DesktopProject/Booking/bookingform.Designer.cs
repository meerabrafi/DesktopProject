namespace DesktopProject.Booking
{
    partial class bookingform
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BookingId = new Label();
            BookingStatus = new Label();
            label3 = new Label();
            txtBookingStatus = new TextBox();
            txtBookingDate = new TextBox();
            txtBookingId = new TextBox();
            bookingTable = new DataGridView();
            colBookingId = new DataGridViewTextBoxColumn();
            colBookingStatus = new DataGridViewTextBoxColumn();
            ColBookingDate = new DataGridViewTextBoxColumn();
            Bookingbutton = new Button();
            Updatebutton = new Button();
            Deletebutton = new Button();
            searchbutton = new Button();
            viewAllbutton = new Button();
            Resetbutton = new Button();
            viewconfirmbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)bookingTable).BeginInit();
            SuspendLayout();
            // 
            // BookingId
            // 
            BookingId.AutoSize = true;
            BookingId.Location = new Point(537, 56);
            BookingId.Name = "BookingId";
            BookingId.Size = new Size(94, 25);
            BookingId.TabIndex = 0;
            BookingId.Text = "BookingId";
            // 
            // BookingStatus
            // 
            BookingStatus.AutoSize = true;
            BookingStatus.Location = new Point(537, 108);
            BookingStatus.Name = "BookingStatus";
            BookingStatus.Size = new Size(126, 25);
            BookingStatus.TabIndex = 1;
            BookingStatus.Text = "BookingStatus";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(537, 157);
            label3.Name = "label3";
            label3.Size = new Size(115, 25);
            label3.TabIndex = 2;
            label3.Text = "BookingDate";
            // 
            // txtBookingStatus
            // 
            txtBookingStatus.Location = new Point(657, 102);
            txtBookingStatus.Name = "txtBookingStatus";
            txtBookingStatus.Size = new Size(150, 31);
            txtBookingStatus.TabIndex = 3;
            // 
            // txtBookingDate
            // 
            txtBookingDate.Location = new Point(657, 157);
            txtBookingDate.Name = "txtBookingDate";
            txtBookingDate.Size = new Size(150, 31);
            txtBookingDate.TabIndex = 4;
            // 
            // txtBookingId
            // 
            txtBookingId.Location = new Point(638, 50);
            txtBookingId.Name = "txtBookingId";
            txtBookingId.Size = new Size(150, 31);
            txtBookingId.TabIndex = 5;
            // 
            // bookingTable
            // 
            bookingTable.AllowUserToAddRows = false;
            bookingTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            bookingTable.Columns.AddRange(new DataGridViewColumn[] { colBookingId, colBookingStatus, ColBookingDate });
            bookingTable.Location = new Point(76, 37);
            bookingTable.Name = "bookingTable";
            bookingTable.RowHeadersWidth = 62;
            bookingTable.Size = new Size(360, 225);
            bookingTable.TabIndex = 6;
            // 
            // colBookingId
            // 
            colBookingId.HeaderText = "BookingId";
            colBookingId.MinimumWidth = 8;
            colBookingId.Name = "colBookingId";
            colBookingId.Width = 150;
            // 
            // colBookingStatus
            // 
            colBookingStatus.HeaderText = "BookingStatus";
            colBookingStatus.MinimumWidth = 8;
            colBookingStatus.Name = "colBookingStatus";
            colBookingStatus.Width = 150;
            // 
            // ColBookingDate
            // 
            ColBookingDate.HeaderText = "BookingDate";
            ColBookingDate.MinimumWidth = 8;
            ColBookingDate.Name = "ColBookingDate";
            ColBookingDate.Width = 150;
            // 
            // Bookingbutton
            // 
            Bookingbutton.Location = new Point(301, 304);
            Bookingbutton.Name = "Bookingbutton";
            Bookingbutton.Size = new Size(262, 34);
            Bookingbutton.TabIndex = 7;
            Bookingbutton.Text = "Add Booking";
            Bookingbutton.UseVisualStyleBackColor = true;
            Bookingbutton.Click += Bookingbutton_Click;
            // 
            // Updatebutton
            // 
            Updatebutton.Location = new Point(593, 304);
            Updatebutton.Name = "Updatebutton";
            Updatebutton.Size = new Size(112, 34);
            Updatebutton.TabIndex = 8;
            Updatebutton.Text = "UPDATE";
            Updatebutton.UseVisualStyleBackColor = true;
            Updatebutton.Click += Updatebutton_Click;
            // 
            // Deletebutton
            // 
            Deletebutton.Location = new Point(451, 356);
            Deletebutton.Name = "Deletebutton";
            Deletebutton.Size = new Size(112, 34);
            Deletebutton.TabIndex = 9;
            Deletebutton.Text = "DELETE";
            Deletebutton.UseVisualStyleBackColor = true;
            Deletebutton.Click += Deletebutton_Click;
            // 
            // searchbutton
            // 
            searchbutton.Location = new Point(593, 365);
            searchbutton.Name = "searchbutton";
            searchbutton.Size = new Size(112, 34);
            searchbutton.TabIndex = 10;
            searchbutton.Text = "SEARCH";
            searchbutton.UseVisualStyleBackColor = true;
            searchbutton.Click += searchbutton_Click;
            // 
            // viewAllbutton
            // 
            viewAllbutton.Location = new Point(441, 421);
            viewAllbutton.Name = "viewAllbutton";
            viewAllbutton.Size = new Size(112, 34);
            viewAllbutton.TabIndex = 11;
            viewAllbutton.Text = "VIEW ALL";
            viewAllbutton.UseVisualStyleBackColor = true;
            viewAllbutton.Click += viewAllbutton_Click;
            // 
            // Resetbutton
            // 
            Resetbutton.Location = new Point(624, 434);
            Resetbutton.Name = "Resetbutton";
            Resetbutton.Size = new Size(112, 34);
            Resetbutton.TabIndex = 12;
            Resetbutton.Text = "RESET";
            Resetbutton.UseVisualStyleBackColor = true;
            Resetbutton.Click += Resetbutton_Click;
            // 
            // viewconfirmbutton
            // 
            viewconfirmbutton.Location = new Point(451, 499);
            viewconfirmbutton.Name = "viewconfirmbutton";
            viewconfirmbutton.Size = new Size(217, 34);
            viewconfirmbutton.TabIndex = 13;
            viewconfirmbutton.Text = "VIEW CONFIRMED";
            viewconfirmbutton.UseVisualStyleBackColor = true;
            viewconfirmbutton.Click += viewconfirmbutton_Click;
            // 
            // bookingform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 684);
            Controls.Add(viewconfirmbutton);
            Controls.Add(Resetbutton);
            Controls.Add(viewAllbutton);
            Controls.Add(searchbutton);
            Controls.Add(Deletebutton);
            Controls.Add(Updatebutton);
            Controls.Add(Bookingbutton);
            Controls.Add(bookingTable);
            Controls.Add(txtBookingId);
            Controls.Add(txtBookingDate);
            Controls.Add(txtBookingStatus);
            Controls.Add(label3);
            Controls.Add(BookingStatus);
            Controls.Add(BookingId);
            Name = "bookingform";
            Text = "bookingform";
            ((System.ComponentModel.ISupportInitialize)bookingTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label BookingId;
        private Label BookingStatus;
        private Label label3;
        private TextBox txtBookingStatus;
        private TextBox txtBookingDate;
        private TextBox txtBookingId;
        private DataGridView bookingTable;
        private DataGridViewTextBoxColumn colBookingId;
        private DataGridViewTextBoxColumn colBookingStatus;
        private DataGridViewTextBoxColumn ColBookingDate;
        private Button Bookingbutton;
        private Button Updatebutton;
        private Button Deletebutton;
        private Button searchbutton;
        private Button viewAllbutton;
        private Button Resetbutton;
        private Button viewconfirmbutton;
    }
}