using BankBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BankBusinessLayer.clsUser;

namespace BankDesktopApp
{
    public partial class frmManageUsers : ParentForm
    {
        private BindingSource _UsersBindingSource = new BindingSource();
        private BindingSource _LoginRegisterBindingSource = new BindingSource();

        public frmManageUsers()
        {
            InitializeComponent();
            this.Size = new Size(1000, 500);

        }

        private void _RefreshUsersList()
        {
            DataTable dt = clsUser.GetAllUsers();
            _UsersBindingSource.DataSource = dt;
            dgvAllUsers.DataSource = _UsersBindingSource;
            lblUsersCount.Text = $"{dgvAllUsers.RowCount} Users found";
            
        }

        private void _RefreshLoginRegister()
        {
            DataTable dtLogins = clsLoginRegister.GetLoginRegisterList();
            _LoginRegisterBindingSource.DataSource = dtLogins;
            dgvLoginRegister.DataSource = _LoginRegisterBindingSource;
            lblLoginsCount.Text = $"{dgvLoginRegister.RowCount} Logins found";

        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            _RefreshUsersList();
           _RefreshLoginRegister();

            cmbUserNames.DataSource = clsUser.GetAllUserNames();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _UsersBindingSource.Filter = $"UserName LIKE '%{txtSearch.Text}%'";
            lblUsersCount.Text = $"{dgvAllUsers.RowCount} Users found";
        }
        
        private void txtSearchLogin_TextChanged(object sender, EventArgs e)
        {
            _LoginRegisterBindingSource.Filter = $"UserName LIKE '%{txtSearchLogin.Text}%'";
            lblLoginsCount.Text = $"{dgvLoginRegister.RowCount} Logins found";
        }

        private void SortUsers(object sender, EventArgs e)
        {
            if (_UsersBindingSource.DataSource == null)
                return;

            string sortDirection = rbAsc.Checked ? "ASC" : rbDesc.Checked ? "DESC" : "ASC";
            string columnToSort = "UserName";
            _UsersBindingSource.Sort = $"{columnToSort} {sortDirection}";
        }

        private void SortLoginRegister(object sender, EventArgs e)
        {
            if (_LoginRegisterBindingSource.DataSource == null)
                return;

            string sortDirection = rbLoginsAsc.Checked ? "ASC" : rbLoginsDesc.Checked ? "DESC" : "ASC";
            string columnToSort = "LoginTime";
            _LoginRegisterBindingSource.Sort = $"{columnToSort} {sortDirection}";
        }

        private void ValidateRequiredField(TextBox txt)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
                epRequired.SetError(txt, "This field is required");
            else
                epRequired.SetError(txt, "");
        }
        
        private void ValidateUniqueUserName()
        {
            bool isTaken = cmbUserNames.Items.Cast<string>()
            .Any(un => string.Equals(un, txtAddUserName.Text, StringComparison.OrdinalIgnoreCase));

            if (isTaken)
                epUniqueUserName.SetError(txtAddUserName, "Username already exists.");
            else
                epUniqueUserName.SetError(txtAddUserName, string.Empty);
        }

        private void RequiredField_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            ValidateRequiredField(txt);
            if(txt.Text == txtAddUserName.Text)
                ValidateUniqueUserName();
        }

        private void _TogglePermissionCheckboxes(bool enabled)
        {
            chkManageClients.Enabled = enabled;
            chkManageUsers.Enabled = enabled;
            chkClientsTransactions.Enabled = enabled;
            chkCurrency.Enabled = enabled;
        }

        private void rbFullAccessYes_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFullAccessYes.Checked)
            {
                _TogglePermissionCheckboxes(false);

                chkManageClients.Checked = false;
                chkManageUsers.Checked = false;
                chkClientsTransactions.Checked = false;
                chkCurrency.Checked = false;
            }
        }

        private void rbFullAccessNo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFullAccessNo.Checked)
            {
                _TogglePermissionCheckboxes(true);
            }
        }

        private int _GetPermissionsFromUI()
        {
            if (rbFullAccessYes.Checked)
                return (int)enPermissions.eAll;

            int permissions = 0;

            if (chkManageClients.Checked)
                permissions |= (int)enPermissions.pManageClients;

            if (chkManageUsers.Checked)
                permissions |= (int)enPermissions.pManageUsers;

            if (chkClientsTransactions.Checked)
                permissions |= (int)enPermissions.pTransactions;

            if (chkCurrency.Checked)
                permissions |= (int)enPermissions.pCurrencyExchange;

            return permissions;
        }

        private void _ClearAddUserTab()
        {
            txtAddUserName.Clear();
            txtAddName.Clear();
            txtAddPhone.Clear();
            txtAddEmail.Clear();
            txtAddPassword.Clear();

            rbFullAccessNo.Checked = true;
            chkManageClients.Checked = false;
            chkManageUsers.Checked = false;
            chkClientsTransactions.Checked = false;
            chkCurrency.Checked = false;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            clsUser newUser = new clsUser
            {
                UserName = txtAddUserName.Text.Trim(),
                FullName = txtAddName.Text.Trim(),
                Phone = txtAddPhone.Text.Trim(),
                Email = txtAddEmail.Text.Trim(),
                Password = txtAddPassword.Text,
                Permissions = _GetPermissionsFromUI()
            };

            if (newUser.Save())
            {
                MessageBox.Show("User added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                _ClearAddUserTab();
                _RefreshUsersList();
            }
            else
            {
                MessageBox.Show("Failed to add user. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InputChanged(object sender, EventArgs e)
        {
            int filledCount = 0;

            if (!string.IsNullOrWhiteSpace(txtAddUserName.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtAddName.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtAddPhone.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtAddEmail.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtAddPassword.Text)) filledCount++;

            bool hasPermissions =
       rbFullAccessYes.Checked ||
       chkManageClients.Checked || chkClientsTransactions.Checked || chkManageUsers.Checked || chkCurrency.Checked;

            if (hasPermissions)
                filledCount++;

            int percentage = (filledCount * 100) / 6;

            lblPercentage.Text = "Profile: " + percentage.ToString() + "%";
            pbAddProfile.Value = percentage;

            btnAddUser.Enabled = (percentage == 100);
        }

        private void _SetPermissionsToUI(int permissions)
        {
            if (permissions == (int)enPermissions.eAll)
            {
                rbFullAccessYestpUpdate.Checked = true;
                return;
            }

            rbFullAccessNotpUpdate.Checked = true;

            chkManageClientstpUpdate.Checked = ((permissions & (int)enPermissions.pManageClients) == (int)enPermissions.pManageClients);
            chkManageUserstpUpdate.Checked = ((permissions & (int)enPermissions.pManageUsers) == (int)enPermissions.pManageUsers);
            chkClientsTransactionstpUpdate.Checked = ((permissions & (int)enPermissions.pTransactions) == (int)enPermissions.pTransactions);
            chkCurrencytpUpdate.Checked = ((permissions & (int)enPermissions.pCurrencyExchange) == (int)enPermissions.pCurrencyExchange);
        }

        private void cmbUserNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUserNames.SelectedIndex != -1)
            {
                string selectedUserName = cmbUserNames.SelectedItem.ToString();

                clsUser user = clsUser.Find(selectedUserName);

                if (user != null)
                {
                    txtUpdateName.Text = user.FullName;
                    txtUpdateEmail.Text = user.Email;
                    txtUpdatePhone.Text = user.Phone;
                    txtUpdatePassword.Text = user.Password;
                    _SetPermissionsToUI(user.Permissions);
                }
            }
        }

        private int GetNewUserPermissions()
        {
            int permissions = 0;
            if (rbFullAccessYestpUpdate.Checked)
            {
                permissions = (int)enPermissions.eAll;
            }
            else
            {
                if (chkManageClientstpUpdate.Checked)
                    permissions |= (int)enPermissions.pManageClients;

                if (chkManageUserstpUpdate.Checked)
                    permissions |= (int)enPermissions.pManageUsers;

                if (chkClientsTransactionstpUpdate.Checked)
                    permissions |= (int)enPermissions.pTransactions;

                if (chkCurrencytpUpdate.Checked)
                    permissions |= (int)enPermissions.pCurrencyExchange;

            }
            return permissions;
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            string selectedUserName = cmbUserNames.SelectedItem.ToString();

            clsUser user = clsUser.Find(selectedUserName);

            if (user == null)
            {
                MessageBox.Show("User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            user.FullName = txtUpdateName.Text.Trim();
            user.Email = txtUpdateEmail.Text.Trim();
            user.Phone = txtUpdatePhone.Text.Trim();
            user.Password = txtUpdatePassword.Text.Trim();

            user.Permissions = GetNewUserPermissions();

            if (user.Save())
            {
                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshUsersList();
            }
            else
            {
                MessageBox.Show("Failed to update user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
