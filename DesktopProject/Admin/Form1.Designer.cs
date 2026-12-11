namespace DesktopProject.Admin
{
    partial class adminform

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
            AdminTable = new DataGridView();
            colAdminId = new DataGridViewTextBoxColumn();
            colusername = new DataGridViewTextBoxColumn();
            password = new DataGridViewTextBoxColumn();
            AdmintextBox = new TextBox();
            usernametextBox = new TextBox();
            PasswordtextBox = new TextBox();
            Id = new Label();
            passwordlabel = new Label();
            usernameLabel = new Label();
            AddAdminButton = new Button();
            SearchButton = new Button();
            UsernameButton = new Button();
            ViewAllButton = new Button();
            ((System.ComponentModel.ISupportInitialize)AdminTable).BeginInit();
            SuspendLayout();
            // 
            // AdminTable
            // 
            AdminTable.AllowUserToAddRows = false;
            AdminTable.AllowUserToDeleteRows = false;
            AdminTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AdminTable.Columns.AddRange(new DataGridViewColumn[] { colAdminId, colusername, password });
            AdminTable.Location = new Point(80, 12);
            AdminTable.Name = "AdminTable";
            AdminTable.RowHeadersWidth = 62;
            AdminTable.Size = new Size(360, 225);
            AdminTable.TabIndex = 0;
            // 
            // colAdminId
            // 
            colAdminId.HeaderText = "AdminID";
            colAdminId.MinimumWidth = 8;
            colAdminId.Name = "colAdminId";
            colAdminId.Width = 150;
            // 
            // colusername
            // 
            colusername.HeaderText = "Username ";
            colusername.MinimumWidth = 8;
            colusername.Name = "colusername";
            colusername.Width = 150;
            // 
            // password
            // 
            password.HeaderText = "Password";
            password.MinimumWidth = 8;
            password.Name = "password";
            password.Width = 150;
            // 
            // AdmintextBox
            // 
            AdmintextBox.Location = new Point(638, 53);
            AdmintextBox.Name = "AdmintextBox";
            AdmintextBox.Size = new Size(150, 31);
            AdmintextBox.TabIndex = 1;
            // 
            // usernametextBox
            // 
            usernametextBox.Location = new Point(638, 90);
            usernametextBox.Name = "usernametextBox";
            usernametextBox.Size = new Size(150, 31);
            usernametextBox.TabIndex = 2;
            // 
            // PasswordtextBox
            // 
            PasswordtextBox.Location = new Point(638, 145);
            PasswordtextBox.Name = "PasswordtextBox";
            PasswordtextBox.Size = new Size(150, 31);
            PasswordtextBox.TabIndex = 3;
            // 
            // Id
            // 
            Id.AutoSize = true;
            Id.Location = new Point(491, 59);
            Id.Name = "Id";
            Id.Size = new Size(81, 25);
            Id.TabIndex = 5;
            Id.Text = "AdminId";
            // 
            // passwordlabel
            // 
            passwordlabel.AutoSize = true;
            passwordlabel.Location = new Point(491, 151);
            passwordlabel.Name = "passwordlabel";
            passwordlabel.Size = new Size(87, 25);
            passwordlabel.TabIndex = 6;
            passwordlabel.Text = "Password";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Location = new Point(491, 105);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(91, 25);
            usernameLabel.TabIndex = 7;
            usernameLabel.Text = "Username";
            // 
            // AddAdminButton
            // 
            AddAdminButton.Location = new Point(491, 203);
            AddAdminButton.Name = "AddAdminButton";
            AddAdminButton.Size = new Size(112, 34);
            AddAdminButton.TabIndex = 8;
            AddAdminButton.Text = "Add Admin ";
            AddAdminButton.UseVisualStyleBackColor = true;
            AddAdminButton.Click += AddAdminButton_Click_1;
            // 
            // SearchButton
            // 
            SearchButton.Location = new Point(656, 203);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(112, 34);
            SearchButton.TabIndex = 9;
            SearchButton.Text = "Search";
            SearchButton.UseVisualStyleBackColor = true;
            SearchButton.Click += SearchButton_Click_1;
            // 
            // UsernameButton
            // 
            UsernameButton.Location = new Point(459, 298);
            UsernameButton.Name = "UsernameButton";
            UsernameButton.Size = new Size(255, 34);
            UsernameButton.TabIndex = 10;
            UsernameButton.Text = "Check Username ";
            UsernameButton.UseVisualStyleBackColor = true;
            UsernameButton.Click += UsernameButton_Click_1;
            // 
            // ViewAllButton
            // 
            ViewAllButton.Location = new Point(544, 371);
            ViewAllButton.Name = "ViewAllButton";
            ViewAllButton.Size = new Size(112, 34);
            ViewAllButton.TabIndex = 11;
            ViewAllButton.Text = "ViewAll";
            ViewAllButton.UseVisualStyleBackColor = true;
            ViewAllButton.Click += ViewAllButton_Click_1;
            // 
            // adminform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ViewAllButton);
            Controls.Add(UsernameButton);
            Controls.Add(SearchButton);
            Controls.Add(AddAdminButton);
            Controls.Add(usernameLabel);
            Controls.Add(passwordlabel);
            Controls.Add(Id);
            Controls.Add(PasswordtextBox);
            Controls.Add(usernametextBox);
            Controls.Add(AdmintextBox);
            Controls.Add(AdminTable);
            Name = "adminform";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AdminTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView AdminTable;
        private TextBox AdmintextBox;
        private TextBox usernametextBox;
        private TextBox PasswordtextBox;
        private DataGridViewTextBoxColumn colAdminId;
        private DataGridViewTextBoxColumn colusername;
        private DataGridViewTextBoxColumn password;
        private Label label1;
        private Label Id;
        private Label passwordlabel;
        private Label usernameLabel;
        private Button AddAdminButton;
        private Button SearchButton;
        private Button UsernameButton;
        private Button ViewAllButton;
    }
}