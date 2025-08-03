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
    public partial class frmHome : ParentForm
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {clsLoginManager.CurrentUser.FullName}";
            if(clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageClients))
            {
                btnClients.Visible = true ;
            }
            if (clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pTransactions))
            {
                btnTransactions.Visible = true ;
            }
            if (clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pManageUsers))
            {
                btnUsers.Visible = true ;
            }
            if (clsLoginManager.CurrentUser.CheckAccessPermission(clsUser.enPermissions.pCurrencyExchange))
            {
                btnCurrency.Visible = true ;
            }

        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageClients();
            frm.ShowDialog();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            Form frm = new frmTransactions();
            frm.ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageUsers();
            frm.ShowDialog();
        }

        private void btnCurrency_Click(object sender, EventArgs e)
        {
            Form frm = new frmCurrency();
            frm.ShowDialog();
        }
    }
}
