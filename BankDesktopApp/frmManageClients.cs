using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using BankBusinessLayer;

namespace BankDesktopApp
{
    public partial class frmManageClients : ParentForm
    {
        private BindingSource _ClientsBindingSource = new BindingSource();

        public frmManageClients()
        {
            InitializeComponent();
            this.Size = new Size(1000, 500);
        }

        private void _RefreshClientsList()
        {
            DataTable dt = clsClient.GetAllClients();
            _ClientsBindingSource.DataSource = dt;
            dgvAllClients.DataSource = _ClientsBindingSource;
            lblClientsCount.Text = $"{dgvAllClients.RowCount} Clients found";
        }

        private void ListClients_Load(object sender, EventArgs e)
        {
            nudAddBalance.Minimum = 0;
            nudAddBalance.Maximum = 1000000000; 
            nudAddBalance.DecimalPlaces = 2;
            nudAddBalance.Increment = 100;
            nudUpdateBalance.Minimum = 0;
            nudUpdateBalance.Maximum = 1000000000;
            nudUpdateBalance.DecimalPlaces = 2;
            nudUpdateBalance.Increment = 100;
            lblWelcome.Text = $"Welcome, {clsLoginManager.CurrentUser.FullName}";
            _RefreshClientsList();
            cmbAccountNumbers.DataSource = clsClient.GetAllAccountNumbers();
            if (cmbAccountNumbers.Items.Count > 0)
                cmbAccountNumbers.SelectedIndex = 0;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _ClientsBindingSource.Filter = $"AccountNumber LIKE '%{txtSearch.Text}%'";
            lblClientsCount.Text = $"{dgvAllClients.RowCount} Clients found";
        }

        private void SortClients(object sender, EventArgs e)
        {
            if (_ClientsBindingSource.DataSource == null)
                return;

            string sortDirection = rbAsc.Checked ? "ASC" : rbDesc.Checked ? "DESC" : "ASC";

            string columnToSort = "AccountNumber";

            _ClientsBindingSource.Sort = $"{columnToSort} {sortDirection}";
        }

        private void _ClearAddingTab()
        {
            txtAddAccNum.Clear();
            txtAddEmail.Clear();
            txtAddName.Clear();
            txtAddPhone.Clear();
            txtAddPinCode.Clear();
            nudAddBalance.Value = nudAddBalance.Minimum;
        }
        
        private void btnAddClient_Click(object sender, EventArgs e)
        {
            clsClient newClient = new clsClient();
            newClient.AccountNumber = txtAddAccNum.Text;
            newClient.PinCode = txtAddPinCode.Text;
            newClient.Name = txtAddName.Text;
            newClient.Email = txtAddEmail.Text;
            newClient.Phone = txtAddPhone.Text;
            newClient.Balance = nudAddBalance.Value;
            
            if(newClient.Save())
            {
                MessageBox.Show("Client added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshClientsList();
                _ClearAddingTab();
            }
        }

        private void InputChanged(object sender, EventArgs e)
        {
            int filledCount = 0;

            if (!string.IsNullOrWhiteSpace(txtAddAccNum.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtAddPinCode.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtAddName.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtAddEmail.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtAddPhone.Text)) filledCount++;

            int percentage = (filledCount * 100) / 5;

            lblPercentage.Text = "Profile: " + percentage.ToString() + "%";
            pbAddProfile.Value = percentage;

            if(percentage==100)
                btnAddClient.Enabled = true;
            else
                btnAddClient.Enabled = false;
        }

        private void ValidateRequiredField(TextBox txt)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
                epRequired.SetError(txt, "This field is required");
            else
                epRequired.SetError(txt, "");
        }

        private void RequiredField_Leave(object sender, EventArgs e)
        {
            ValidateRequiredField((TextBox)sender);
        }

        private void txtAddAccNum_Leave(object sender, EventArgs e)
        {
            ValidateRequiredField((TextBox)sender);
            if (clsClient.ClientExists(txtAddAccNum.Text))
            {
                epUniqueAccNum.SetError(txtAddAccNum, "Account number already used.");
            }
            else
            {
                epUniqueAccNum.SetError(txtAddAccNum, "");
            }
        }

        private void cmbAccountNumbers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAccountNumbers.SelectedIndex != -1)
            {
                string selectedAccount = cmbAccountNumbers.SelectedItem.ToString();

                clsClient client = clsClient.Find(selectedAccount);

                if (client != null)
                {
                    txtUpdateName.Text = client.Name;
                    txtUpdateEmail.Text = client.Email;
                    txtUpdatePhone.Text = client.Phone;
                    txtUpdatePinCode.Text = client.PinCode;
                    nudUpdateBalance.Value = client.Balance;
                }
            }
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            string accountNumber = dgvAllClients.CurrentRow.Cells["AccountNumber"].Value.ToString();

            DialogResult result = MessageBox.Show($"Are you sure to delete client ({accountNumber})?", "Confirm delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                if (clsClient.DeleteClient(accountNumber))
                {
                    MessageBox.Show("Client was deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshClientsList();
                }
                else
                {
                    MessageBox.Show("Failed to delete the client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnUpdateClient_Click(object sender, EventArgs e)
        {
            string accountNumber = cmbAccountNumbers.SelectedItem.ToString();
            DialogResult result = MessageBox.Show($"Are you sure to update client ({accountNumber})?", "Confirm update", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                clsClient client = clsClient.Find(accountNumber);
                client.PinCode = txtUpdatePinCode.Text;
                client.Email = txtUpdateEmail.Text;
                client.Phone = txtUpdatePhone.Text;
                client.Balance = nudUpdateBalance.Value;

                if (client.Save())
                {
                    MessageBox.Show("Client was updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshClientsList();
                }
                else
                {
                    MessageBox.Show("Failed to update the client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
