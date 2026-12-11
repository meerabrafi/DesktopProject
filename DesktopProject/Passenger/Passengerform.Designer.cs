namespace DesktopProject
{
    partial class Passengers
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            nameTextBox = new TextBox();
            ageTextBox = new TextBox();
            genderTextBox = new TextBox();
            passportTextBox = new TextBox();
            seatTextBox = new TextBox();
            mealTextBox = new TextBox();
            passengerTable = new DataGridView();
            PassengerId = new DataGridViewTextBoxColumn();
            NameColumn = new DataGridViewTextBoxColumn();
            Age = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewTextBoxColumn();
            passportNo = new DataGridViewTextBoxColumn();
            Seatpreference = new DataGridViewTextBoxColumn();
            Mealpreference = new DataGridViewTextBoxColumn();
            addButton = new Button();
            updateButton = new Button();
            viewAllButton = new Button();
            searchButton = new Button();
            deleteButton = new Button();
            resetButton = new Button();
            label7 = new Label();
            idTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)passengerTable).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(645, 44);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(645, 86);
            label2.Name = "label2";
            label2.Size = new Size(44, 25);
            label2.TabIndex = 1;
            label2.Text = "Age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(645, 144);
            label3.Name = "label3";
            label3.Size = new Size(69, 25);
            label3.TabIndex = 2;
            label3.Text = "Gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(645, 196);
            label4.Name = "label4";
            label4.Size = new Size(150, 25);
            label4.TabIndex = 3;
            label4.Text = "Passport Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(645, 234);
            label5.Name = "label5";
            label5.Size = new Size(134, 25);
            label5.TabIndex = 4;
            label5.Text = "Seat preference";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(645, 283);
            label6.Name = "label6";
            label6.Size = new Size(138, 25);
            label6.TabIndex = 5;
            label6.Text = "Meal preference";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(804, 41);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(150, 31);
            nameTextBox.TabIndex = 6;
            // 
            // ageTextBox
            // 
            ageTextBox.Location = new Point(804, 83);
            ageTextBox.Name = "ageTextBox";
            ageTextBox.Size = new Size(150, 31);
            ageTextBox.TabIndex = 7;
            // 
            // genderTextBox
            // 
            genderTextBox.Location = new Point(804, 123);
            genderTextBox.Name = "genderTextBox";
            genderTextBox.Size = new Size(150, 31);
            genderTextBox.TabIndex = 8;
            // 
            // passportTextBox
            // 
            passportTextBox.Location = new Point(804, 190);
            passportTextBox.Name = "passportTextBox";
            passportTextBox.Size = new Size(150, 31);
            passportTextBox.TabIndex = 9;
            // 
            // seatTextBox
            // 
            seatTextBox.Location = new Point(804, 227);
            seatTextBox.Name = "seatTextBox";
            seatTextBox.Size = new Size(150, 31);
            seatTextBox.TabIndex = 10;
            // 
            // mealTextBox
            // 
            mealTextBox.Location = new Point(804, 283);
            mealTextBox.Name = "mealTextBox";
            mealTextBox.Size = new Size(150, 31);
            mealTextBox.TabIndex = 11;
            // 
            // passengerTable
            // 
            passengerTable.AllowUserToAddRows = false;
            passengerTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            passengerTable.Columns.AddRange(new DataGridViewColumn[] { PassengerId, NameColumn, Age, Gender, passportNo, Seatpreference, Mealpreference });
            passengerTable.Location = new Point(66, 26);
            passengerTable.Name = "passengerTable";
            passengerTable.RowHeadersVisible = false;
            passengerTable.RowHeadersWidth = 62;
            passengerTable.Size = new Size(480, 352);
            passengerTable.TabIndex = 12;
            // 
            // PassengerId
            // 
            PassengerId.HeaderText = "PassengerId";
            PassengerId.MinimumWidth = 8;
            PassengerId.Name = "PassengerId";
            PassengerId.Width = 150;
            // 
            // NameColumn
            // 
            NameColumn.HeaderText = "Name";
            NameColumn.MinimumWidth = 8;
            NameColumn.Name = "NameColumn";
            NameColumn.Width = 150;
            // 
            // Age
            // 
            Age.HeaderText = "Age";
            Age.MinimumWidth = 8;
            Age.Name = "Age";
            Age.Width = 150;
            // 
            // Gender
            // 
            Gender.HeaderText = "Gender";
            Gender.MinimumWidth = 8;
            Gender.Name = "Gender";
            Gender.Width = 150;
            // 
            // passportNo
            // 
            passportNo.HeaderText = "passportNo";
            passportNo.MinimumWidth = 8;
            passportNo.Name = "passportNo";
            passportNo.Width = 150;
            // 
            // Seatpreference
            // 
            Seatpreference.HeaderText = "Seatpreference";
            Seatpreference.MinimumWidth = 8;
            Seatpreference.Name = "Seatpreference";
            Seatpreference.Width = 150;
            // 
            // Mealpreference
            // 
            Mealpreference.HeaderText = "Mealpreference";
            Mealpreference.MinimumWidth = 8;
            Mealpreference.Name = "Mealpreference";
            Mealpreference.Width = 150;
            // 
            // addButton
            // 
            addButton.Location = new Point(620, 348);
            addButton.Name = "addButton";
            addButton.Size = new Size(159, 34);
            addButton.TabIndex = 14;
            addButton.Text = "Add Passenger";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click_1;
            // 
            // updateButton
            // 
            updateButton.Location = new Point(785, 344);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(159, 34);
            updateButton.TabIndex = 15;
            updateButton.Text = "UPDATE";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // viewAllButton
            // 
            viewAllButton.Location = new Point(620, 466);
            viewAllButton.Name = "viewAllButton";
            viewAllButton.Size = new Size(159, 34);
            viewAllButton.TabIndex = 16;
            viewAllButton.Text = "VIEW ALL";
            viewAllButton.UseVisualStyleBackColor = true;
            viewAllButton.Click += viewAllButton_Click;
            // 
            // searchButton
            // 
            searchButton.Location = new Point(795, 406);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(159, 34);
            searchButton.TabIndex = 17;
            searchButton.Text = "SEARCH";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(620, 406);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(159, 34);
            deleteButton.TabIndex = 18;
            deleteButton.Text = "DELETE";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // resetButton
            // 
            resetButton.Location = new Point(785, 466);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(159, 34);
            resetButton.TabIndex = 19;
            resetButton.Text = "RESET";
            resetButton.UseVisualStyleBackColor = true;
            resetButton.Click += resetButton_Click_1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(645, 9);
            label7.Name = "label7";
            label7.Size = new Size(107, 25);
            label7.TabIndex = 20;
            label7.Text = "PassengerId";
            // 
            // idTextBox
            // 
            idTextBox.Location = new Point(804, 6);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(150, 31);
            idTextBox.TabIndex = 21;
            // 
            // Passengers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1232, 706);
            Controls.Add(idTextBox);
            Controls.Add(label7);
            Controls.Add(resetButton);
            Controls.Add(deleteButton);
            Controls.Add(searchButton);
            Controls.Add(viewAllButton);
            Controls.Add(updateButton);
            Controls.Add(addButton);
            Controls.Add(passengerTable);
            Controls.Add(mealTextBox);
            Controls.Add(seatTextBox);
            Controls.Add(passportTextBox);
            Controls.Add(genderTextBox);
            Controls.Add(ageTextBox);
            Controls.Add(nameTextBox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Passengers";
            Text = "Passenger";
            ((System.ComponentModel.ISupportInitialize)passengerTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox nameTextBox;
        private TextBox ageTextBox;
        private TextBox genderTextBox;
        private TextBox passportTextBox;
        private TextBox seatTextBox;
        private TextBox mealTextBox;
        private DataGridView passengerTable;
        private Button addButton;
        private Button updateButton;
        private Button viewAllButton;
        private Button searchButton;
        private Button deleteButton;
        private Button resetButton;
        private Label label7;
        private TextBox idTextBox;
        private DataGridViewTextBoxColumn PassengerId;
        private DataGridViewTextBoxColumn NameColumn;
        private DataGridViewTextBoxColumn Age;
        private DataGridViewTextBoxColumn Gender;
        private DataGridViewTextBoxColumn passportNo;
        private DataGridViewTextBoxColumn Seatpreference;
        private DataGridViewTextBoxColumn Mealpreference;
    }
}