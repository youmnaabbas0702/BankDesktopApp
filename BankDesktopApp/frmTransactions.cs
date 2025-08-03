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

namespace BankDesktopApp
{
    public partial class frmTransactions : ParentForm
    {
        private BindingSource _TransfersBindingSource = new BindingSource();
        private BindingSource _BalancesBindingSource = new BindingSource();
        private List<string> _AllAccounts = new List<string>();
        private bool _isUpdatingComboBoxes = false;

        public frmTransactions()
        {
            InitializeComponent();
            this.Size = new Size(1000, 500);
        }

        private void _RefreshTransferLog()
        {
            DataTable dt = clsTransferLog.GetTransferLogList();
            _TransfersBindingSource.DataSource = dt;
            dgvTransferLog.DataSource = _TransfersBindingSource;
            lblTransfersCount.Text = $"{dgvTransferLog.RowCount} Transfer(s) found";
            lblTotalBalances.Text = $"Total balances : {clsClient.GetTotalBalances()}\n {clsClient.GetTotalBalancesText()}";
        }

        private void _RefreshBalancesList()
        {
            DataTable dt = clsClient.GetBalancesList();
            _BalancesBindingSource.DataSource = dt;
            dgvTotalBalances.DataSource = _BalancesBindingSource;
            lblBalancesCount.Text = $"{dgvTotalBalances.RowCount} Clients found";
        }

        private void SetNuds()
        {
            nudDeposit.Minimum = 0;
            nudDeposit.Maximum = 1000000000;
            nudDeposit.DecimalPlaces = 2;
            nudDeposit.Increment = 100;
            nudWithdraw.Minimum = 0;
            nudWithdraw.Maximum = 1000000000;
            nudWithdraw.DecimalPlaces = 2;
            nudWithdraw.Increment = 100;
            nudTransfer.Minimum = 0;
            nudTransfer.Maximum = 1000000000;
            nudTransfer.DecimalPlaces = 2;
            nudTransfer.Increment = 100;
        }

        private void frmTransactions_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {clsLoginManager.CurrentUser.FullName}";
            _RefreshBalancesList();
            _RefreshTransferLog();
            _AllAccounts = clsClient.GetAllAccountNumbers();
            cmbDeposit.DataSource = new List<string>(_AllAccounts);
            cmbWithdraw.DataSource = new List<string>(_AllAccounts);
            cmbSourceAcc.DataSource = new List<string>(_AllAccounts);
            cmbDestAcc.DataSource = new List<string>(_AllAccounts);
            cmbSourceAcc.SelectedIndex = 0;
            cmbDestAcc.SelectedIndex = 1;

            SetNuds();
        }

        private void SortBalances(object sender, EventArgs e)
        {
            if (_BalancesBindingSource.DataSource == null)
                return;

            string sortDirection = rbBalancesAsc.Checked ? "ASC" : rbBalancesDesc.Checked ? "DESC" : "ASC";

            string columnToSort = "Balance";

            _BalancesBindingSource.Sort = $"{columnToSort} {sortDirection}";
        }

        private void SortTransfers(object sender, EventArgs e)
        {
            if (_TransfersBindingSource.DataSource == null)
                return;

            string sortDirection = rbTransferAsc.Checked ? "ASC" : rbTransferDesc.Checked ? "DESC" : "ASC";

            string columnToSort = "DateTime";

            _TransfersBindingSource.Sort = $"{columnToSort} {sortDirection}";
        }

        private void txtTransferSearch_TextChanged(object sender, EventArgs e)
        {
            _TransfersBindingSource.Filter = $"SourceAccount LIKE '%{txtTransferSearch.Text}%'";
            lblTransfersCount.Text = $"{dgvTransferLog.RowCount} Transfer(s) found";
        }

        private void txtBalancesSearch_TextChanged(object sender, EventArgs e)
        {
            _BalancesBindingSource.Filter = $"AccountNumber LIKE '%{txtBalancesSearch.Text}%'";
            lblBalancesCount.Text = $"{dgvTotalBalances.RowCount} Clients found";
        }

        private void cmbDeposit_SelectedIndexChanged(object sender, EventArgs e)
        {
            string accountNumber = cmbDeposit.SelectedItem.ToString();
            clsClient client = clsClient.Find(accountNumber);
            lblCurrentBalancetpDeposit.Text = $"Current balance is: {client.Balance}";
        }

        private void nudDeposit_Leave(object sender, EventArgs e)
        {

        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            string accountNumber = cmbDeposit.SelectedItem.ToString();

            DialogResult result = MessageBox.Show($"Are you sure to deposit amount ({nudDeposit.Value}) to client {accountNumber}?", "Confirm deposit", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                clsClient client = clsClient.Find(accountNumber);
                if (client.Deposit(nudDeposit.Value))
                {
                    MessageBox.Show("Transaction done successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshBalancesList();
                }
                else
                {
                    MessageBox.Show("Failed to deposit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            nudDeposit.Value = 0;
        }

        private void nudDeposit_ValueChanged(object sender, EventArgs e)
        {
            if(nudDeposit.Value > 0)
            {
                btnDeposit.Enabled = true;
            }
            else
                { btnDeposit.Enabled = false; }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            string accountNumber = cmbWithdraw.SelectedItem.ToString();

            DialogResult result = MessageBox.Show($"Are you sure to withdraw amount ({nudWithdraw.Value}) from client {accountNumber}?", "Confirm withdraw", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                clsClient client = clsClient.Find(accountNumber);
                if (client.Withdraw(nudWithdraw.Value))
                {
                    MessageBox.Show("Transaction done successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshBalancesList();
                }
                else
                {
                    MessageBox.Show("Failed to withdraw.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            nudWithdraw.Value = 0;
        }

        private void nudWithdraw_ValueChanged(object sender, EventArgs e)
        {
            string accountNumber = cmbWithdraw.SelectedItem.ToString();
            clsClient client = clsClient.Find(accountNumber);

            if(nudWithdraw.Value > client.Balance)
            {
                lblWithdrawError.Visible = true;
            }
            if (nudWithdraw.Value > 0 && nudWithdraw.Value < client.Balance)
            {
                btnWithdraw.Enabled = true;
            }
            else
            { btnWithdraw.Enabled = false; }
        }

        private void cmbWithdraw_SelectedIndexChanged(object sender, EventArgs e)
        {
            string accountNumber = cmbWithdraw.SelectedItem.ToString();
            clsClient client = clsClient.Find(accountNumber);
            lblCurrentBalancetpWithDraw.Text = $"Current balance is: {client.Balance}";
        }

        private void cmbSourceAcc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingComboBoxes || cmbSourceAcc.SelectedItem == null)
                return;

            if (cmbDestAcc.Items.Contains(cmbSourceAcc.SelectedItem) == false)
                return;

            string accountNumber = cmbSourceAcc.SelectedItem.ToString();
            clsClient client = clsClient.Find(accountNumber);
            lblSourceBalance.Text = $"Current balance is: {client.Balance}";

            

            _isUpdatingComboBoxes = true;

            var destList = _AllAccounts.Where(acc => acc != accountNumber).ToList();

            int index = cmbDestAcc.SelectedIndex;
            cmbDestAcc.DataSource = destList;
            cmbDestAcc.SelectedIndex = index;

            _isUpdatingComboBoxes = false;
        }

        private void cmbDestAcc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingComboBoxes || cmbSourceAcc.SelectedItem == null)
                return;

            if (cmbSourceAcc.Items.Contains(cmbDestAcc.SelectedItem) == false)
                return;

            string accountNumber = cmbDestAcc.SelectedItem.ToString();
            clsClient client = clsClient.Find(accountNumber);
            lblDestinationBalance.Text = $"Current balance is: {client.Balance}";

            _isUpdatingComboBoxes = true;

            var sourceList = _AllAccounts.Where(acc => acc != accountNumber).ToList();

            int index = cmbSourceAcc.SelectedIndex;
            cmbSourceAcc.DataSource = sourceList;
            cmbSourceAcc.SelectedIndex = index;

            _isUpdatingComboBoxes = false;
        }

        private void nudTransfer_ValueChanged(object sender, EventArgs e)
        {
            string accountNumber = cmbSourceAcc.SelectedItem.ToString();
            clsClient client = clsClient.Find(accountNumber);

            if (nudTransfer.Value > client.Balance)
            {
                lblWithdrawError.Visible = true;
            }
            if (nudTransfer.Value > 0 && nudTransfer.Value < client.Balance)
            {
                btnTransfer.Enabled = true;
            }
            else
            { btnTransfer.Enabled = false; }
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            string sourceAccountNumber = cmbSourceAcc.SelectedItem.ToString();
            string destAccountNumber = cmbDestAcc.SelectedItem.ToString();

            DialogResult result = MessageBox.Show($"Are you sure to transfer amount ({nudTransfer.Value}) from client ({sourceAccountNumber}) to client ({destAccountNumber}?", "Confirm transfer", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                clsClient source = clsClient.Find(sourceAccountNumber);
                clsClient destination = clsClient.Find(destAccountNumber);

                if (source.TransferTo(destination, nudTransfer.Value))
                {
                    MessageBox.Show("Transaction done successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshBalancesList();
                }
                else
                {
                    MessageBox.Show("Failed to transfer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            nudWithdraw.Value = 0;
        }
    }
}
