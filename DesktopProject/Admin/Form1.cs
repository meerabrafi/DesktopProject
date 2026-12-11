
#nullable disable
using projectfinal1.Admin;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DesktopProject.Admin
{
    public partial class adminform : Form
    {
        private AdminService _adminService;

        public adminform()
        {
            InitializeComponent();

            _adminService = new AdminService();

            LoadAdmins();
        }

        private void LoadAdmins()
        {
            AdminTable.Rows.Clear();

            List<AdminModel> admins = _adminService.GetAllData();

            foreach (AdminModel a in admins)
            {
                AdminTable.Rows.Add(
                    a.GetAdminId(),
                    a.GetUsername(),
                    a.GetPassword()
                );
            }
        }

        private void AdminTable_Click(object sender, EventArgs e)
        {
            Tabletofield();
        }

        private void Tabletofield()
        {
            if (AdminTable.CurrentCell == null) return;

            int index = AdminTable.CurrentCell.RowIndex;

            if (index >= 0 &&
                AdminTable.Rows[index].Cells[0].Value != null)
            {
                AdmintextBox.Text =
                    AdminTable.Rows[index].Cells[0].Value.ToString();

                usernametextBox.Text =
                    AdminTable.Rows[index].Cells[1].Value.ToString();

                PasswordtextBox.Text =
                    AdminTable.Rows[index].Cells[2].Value.ToString();
            }
        }

        private void ClearFields()
        {
            AdmintextBox.Text = "";
            usernametextBox.Text = "";
            PasswordtextBox.Text = "";
        }

        private void AddAdminButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                AdminModel admin = new AdminModel(
                    int.Parse(AdmintextBox.Text),
                    usernametextBox.Text,
                    PasswordtextBox.Text
                );

                _adminService.AddAdmin(admin);

                LoadAdmins();
                ClearFields();

                MessageBox.Show("Admin Added Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to Add Admin");
            }

        }

        private void SearchButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(AdmintextBox.Text);

                AdminModel admin =
                    _adminService.SearchById(id);

                if (admin == null)
                {
                    MessageBox.Show("Admin Not Found");
                    return;
                }

                usernametextBox.Text = admin.GetUsername();
                PasswordtextBox.Text = admin.GetPassword();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Enter a Valid Admin ID");
            }

        }

        private void UsernameButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                bool result =
                    _adminService.CheckAdminExists(usernametextBox.Text);

                if (result)
                {
                    MessageBox.Show("Username Already Exists");
                }
                else
                {
                    MessageBox.Show("Username Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to Check Username");
            }

        }

        private void ViewAllButton_Click_1(object sender, EventArgs e)
        {
            LoadAdmins();
        }
    }
}
