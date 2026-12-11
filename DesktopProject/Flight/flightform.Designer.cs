namespace DesktopProject
{
    partial class Flights
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            flightsTable = new DataGridView();
            FlightID = new DataGridViewTextBoxColumn();
            Destination = new DataGridViewTextBoxColumn();
            Source = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Travel_class = new DataGridViewTextBoxColumn();
            label2 = new Label();
            flightNoTextBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            destinationTextBox = new TextBox();
            label5 = new Label();
            sourceTextBox = new TextBox();
            label6 = new Label();
            PricetextBox = new TextBox();
            TravelClass = new Label();
            ClasstextBox = new TextBox();
            currentBooking = new DataGridView();
            Flight = new DataGridViewTextBoxColumn();
            TicketPrice = new DataGridViewTextBoxColumn();
            Tickets = new DataGridViewTextBoxColumn();
            Discount = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            label8 = new Label();
            button1 = new Button();
            label9 = new Label();
            button2 = new Button();
            gTotalLabel = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            TicketTextBox = new TextBox();
            DiscountTextBox = new TextBox();
            totalTextBox = new Label();
            ((System.ComponentModel.ISupportInitialize)flightsTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)currentBooking).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 0;
            label1.Text = "All flights ";
            // 
            // flightsTable
            // 
            flightsTable.AllowUserToAddRows = false;
            flightsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            flightsTable.Columns.AddRange(new DataGridViewColumn[] { FlightID, Destination, Source, Price, Travel_class });
            flightsTable.Location = new Point(-24, 36);
            flightsTable.Name = "flightsTable";
            flightsTable.RowHeadersVisible = false;
            flightsTable.RowHeadersWidth = 62;
            flightsTable.Size = new Size(577, 280);
            flightsTable.TabIndex = 1;
            flightsTable.Click += flightsTable_Click;
            flightsTable.KeyDown += flightsTable_KeyDown;
            // 
            // FlightID
            // 
            FlightID.HeaderText = "FlightNumber";
            FlightID.MinimumWidth = 8;
            FlightID.Name = "FlightID";
            FlightID.Width = 150;
            // 
            // Destination
            // 
            Destination.HeaderText = "Destination";
            Destination.MinimumWidth = 8;
            Destination.Name = "Destination";
            Destination.Width = 150;
            // 
            // Source
            // 
            Source.HeaderText = "Source";
            Source.MinimumWidth = 8;
            Source.Name = "Source";
            Source.Width = 150;
            // 
            // Price
            // 
            Price.HeaderText = "TicketPrice";
            Price.MinimumWidth = 8;
            Price.Name = "Price";
            Price.Width = 150;
            // 
            // Travel_class
            // 
            Travel_class.HeaderText = "Travel_class";
            Travel_class.MinimumWidth = 8;
            Travel_class.Name = "Travel_class";
            Travel_class.Width = 150;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(595, 9);
            label2.Name = "label2";
            label2.Size = new Size(92, 25);
            label2.TabIndex = 2;
            label2.Text = "Add flight";
            // 
            // flightNoTextBox
            // 
            flightNoTextBox.Location = new Point(650, 30);
            flightNoTextBox.Name = "flightNoTextBox";
            flightNoTextBox.Size = new Size(95, 31);
            flightNoTextBox.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(564, 34);
            label3.Name = "label3";
            label3.Size = new Size(80, 25);
            label3.TabIndex = 4;
            label3.Text = "FlightNo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(765, 30);
            label4.Name = "label4";
            label4.Size = new Size(102, 25);
            label4.TabIndex = 5;
            label4.Text = "Destination";
            // 
            // destinationTextBox
            // 
            destinationTextBox.Location = new Point(859, 24);
            destinationTextBox.Name = "destinationTextBox";
            destinationTextBox.Size = new Size(95, 31);
            destinationTextBox.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(952, 24);
            label5.Name = "label5";
            label5.Size = new Size(66, 25);
            label5.TabIndex = 7;
            label5.Text = "Source";
            // 
            // sourceTextBox
            // 
            sourceTextBox.Location = new Point(1016, 27);
            sourceTextBox.Name = "sourceTextBox";
            sourceTextBox.Size = new Size(95, 31);
            sourceTextBox.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(580, 59);
            label6.Name = "label6";
            label6.Size = new Size(49, 25);
            label6.TabIndex = 9;
            label6.Text = "Price";
            // 
            // PricetextBox
            // 
            PricetextBox.Location = new Point(650, 59);
            PricetextBox.Name = "PricetextBox";
            PricetextBox.Size = new Size(95, 31);
            PricetextBox.TabIndex = 10;
            // 
            // TravelClass
            // 
            TravelClass.AutoSize = true;
            TravelClass.Location = new Point(775, 65);
            TravelClass.Name = "TravelClass";
            TravelClass.Size = new Size(93, 25);
            TravelClass.TabIndex = 11;
            TravelClass.Text = "Travelclass";
            // 
            // ClasstextBox
            // 
            ClasstextBox.Location = new Point(874, 65);
            ClasstextBox.Name = "ClasstextBox";
            ClasstextBox.Size = new Size(95, 31);
            ClasstextBox.TabIndex = 12;
            // 
            // currentBooking
            // 
            currentBooking.AllowUserToAddRows = false;
            currentBooking.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            currentBooking.Columns.AddRange(new DataGridViewColumn[] { Flight, TicketPrice, Tickets, Discount, Total });
            currentBooking.Location = new Point(574, 226);
            currentBooking.Name = "currentBooking";
            currentBooking.RowHeadersVisible = false;
            currentBooking.RowHeadersWidth = 62;
            currentBooking.Size = new Size(682, 225);
            currentBooking.TabIndex = 13;
            // 
            // Flight
            // 
            Flight.HeaderText = "Flight";
            Flight.MinimumWidth = 8;
            Flight.Name = "Flight";
            Flight.Width = 150;
            // 
            // TicketPrice
            // 
            TicketPrice.HeaderText = "TicketPrice";
            TicketPrice.MinimumWidth = 8;
            TicketPrice.Name = "TicketPrice";
            TicketPrice.Width = 150;
            // 
            // Tickets
            // 
            Tickets.HeaderText = "Tickets";
            Tickets.MinimumWidth = 8;
            Tickets.Name = "Tickets";
            Tickets.Width = 150;
            // 
            // Discount
            // 
            Discount.HeaderText = "Discount";
            Discount.MinimumWidth = 8;
            Discount.Name = "Discount";
            Discount.Width = 150;
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.MinimumWidth = 8;
            Total.Name = "Total";
            Total.Width = 150;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(574, 186);
            label8.Name = "label8";
            label8.Size = new Size(141, 25);
            label8.TabIndex = 14;
            label8.Text = "Current Booking";
            // 
            // button1
            // 
            button1.Location = new Point(963, 177);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 15;
            button1.Text = "ADD ITEM";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(564, 472);
            label9.Name = "label9";
            label9.Size = new Size(65, 25);
            label9.TabIndex = 16;
            label9.Text = "G.Total";
            // 
            // button2
            // 
            button2.Location = new Point(978, 488);
            button2.Name = "button2";
            button2.Size = new Size(86, 34);
            button2.TabIndex = 17;
            button2.Text = "Print Bill";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // gTotalLabel
            // 
            gTotalLabel.AutoSize = true;
            gTotalLabel.Location = new Point(650, 472);
            gTotalLabel.Name = "gTotalLabel";
            gTotalLabel.Size = new Size(22, 25);
            gTotalLabel.TabIndex = 18;
            gTotalLabel.Text = "0";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(559, 105);
            label11.Name = "label11";
            label11.Size = new Size(65, 25);
            label11.TabIndex = 19;
            label11.Text = "Tickets";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(665, 105);
            label12.Name = "label12";
            label12.Size = new Size(80, 25);
            label12.TabIndex = 20;
            label12.Text = "discount";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(800, 143);
            label13.Name = "label13";
            label13.Size = new Size(49, 25);
            label13.TabIndex = 21;
            label13.Text = "Total";
            // 
            // TicketTextBox
            // 
            TicketTextBox.Location = new Point(568, 143);
            TicketTextBox.Name = "TicketTextBox";
            TicketTextBox.Size = new Size(71, 31);
            TicketTextBox.TabIndex = 22;
            // 
            // DiscountTextBox
            // 
            DiscountTextBox.Location = new Point(665, 143);
            DiscountTextBox.Name = "DiscountTextBox";
            DiscountTextBox.Size = new Size(71, 31);
            DiscountTextBox.TabIndex = 23;
            DiscountTextBox.TextChanged += DiscountTextBox_TextChanged;
            DiscountTextBox.KeyUp += DiscountTextBox_KeyUp;
            // 
            // totalTextBox
            // 
            totalTextBox.AutoSize = true;
            totalTextBox.Location = new Point(859, 143);
            totalTextBox.Name = "totalTextBox";
            totalTextBox.Size = new Size(22, 25);
            totalTextBox.TabIndex = 24;
            totalTextBox.Text = "0";
            // 
            // Flights
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1398, 598);
            Controls.Add(totalTextBox);
            Controls.Add(DiscountTextBox);
            Controls.Add(TicketTextBox);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(gTotalLabel);
            Controls.Add(button2);
            Controls.Add(label9);
            Controls.Add(button1);
            Controls.Add(label8);
            Controls.Add(currentBooking);
            Controls.Add(ClasstextBox);
            Controls.Add(TravelClass);
            Controls.Add(PricetextBox);
            Controls.Add(label6);
            Controls.Add(sourceTextBox);
            Controls.Add(label5);
            Controls.Add(destinationTextBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(flightNoTextBox);
            Controls.Add(label2);
            Controls.Add(flightsTable);
            Controls.Add(label1);
            Name = "Flights";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)flightsTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)currentBooking).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn FlightNo;
        private Label label2;
        private TextBox flightNoTextBox;
        private Label label3;
        private Label label4;
        private TextBox destinationTextBox;
        private Label label5;
        private TextBox sourceTextBox;
        private Label label6;
        private TextBox PricetextBox;
        private Label TravelClass;
        private TextBox ClasstextBox;
        private DataGridView currentBooking;
        private Label label8;
        private Button button1;
        private Label label9;
        private Button button2;
        private Label gTotalLabel;
        private DataGridView flightsTable;
        private Label label11;
        private Label label12;
        private Label label13;
        private TextBox TicketTextBox;
        private TextBox DiscountTextBox;
        private Label totalTextBox;
        private DataGridViewTextBoxColumn Flight;
        private DataGridViewTextBoxColumn TicketPrice;
        private DataGridViewTextBoxColumn Tickets;
        private DataGridViewTextBoxColumn Discount;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn FlightID;
        private DataGridViewTextBoxColumn Destination;
        private DataGridViewTextBoxColumn Source;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Travel_class;
    }
}
