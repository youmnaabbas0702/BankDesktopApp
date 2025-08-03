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
    public partial class frmCurrency : ParentForm
    {
        private BindingSource _CurrenciesBindingSource = new BindingSource();
        private List<string> _CurrencyCodes = new List<string>();
        public frmCurrency()
        {
            InitializeComponent();
            this.Size = new Size(1000, 500);
        }

        private void _RefreshCurrenciesList()
        {
            DataTable dt = clsCurrency.GetAllCurrencies();
            _CurrenciesBindingSource.DataSource = dt;
            dgvAllCurrencies.DataSource = _CurrenciesBindingSource;
            lblCurrenciesCount.Text = $"{dgvAllCurrencies.RowCount} Currencies found";
        }
        private void frmCurrency_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {clsLoginManager.CurrentUser.FullName}";
            _RefreshCurrenciesList();
            _CurrencyCodes = clsCurrency.GetAllCurrencyCodes();

            cmbCurrencies.DataSource = new List<string>(_CurrencyCodes);
            cmbDestCurrency.DataSource = new List<string>(_CurrencyCodes);
            cmbSourceCurrency.DataSource = new List<string>(_CurrencyCodes);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _CurrenciesBindingSource.Filter = $"Code LIKE '%{txtSearch.Text}%' OR CountryName LIKE '%{txtSearch.Text}%'";
            lblCurrenciesCount.Text = $"{dgvAllCurrencies.RowCount} Currencies found";
        }

        private void SortCurrencies(object sender, EventArgs e)
        {
            if (_CurrenciesBindingSource.DataSource == null)
                return;

            string sortDirection = rbAsc.Checked ? "ASC" :
                                   rbDesc.Checked ? "DESC" : "ASC";

            string columnToSort = "Code";

            _CurrenciesBindingSource.Sort = $"{columnToSort} {sortDirection}";
        }

        private void cmbCurrencies_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCode = cmbCurrencies.SelectedItem.ToString();

            clsCurrency currency = clsCurrency.FindByCode(selectedCode);

            if (currency != null)
            {
                lblCountry.Text = "Country: " + currency.CountryName;
                lblName.Text = "Name: " + currency.Name;
                lblRate.Text = "Rate:" + currency.Rate.ToString("0.00");
                nudRate.Value = currency.Rate;
            }
        }

        private void nudRate_ValueChanged(object sender, EventArgs e)
        {
            if (nudRate.Value > 0)
            {
                btnUpdate.Enabled = true;
            }
            else
                { btnUpdate.Enabled = false; }
        }

        private void nudRate_Leave(object sender, EventArgs e)
        {
            if (nudRate.Value <= 0)
            {
                epValidateRate.SetError((NumericUpDown)sender, "Rate should be greater than 0");
            }
            else
                epValidateRate.SetError((NumericUpDown)sender, "");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string code = cmbCurrencies.SelectedItem.ToString();
            clsCurrency currency = clsCurrency.FindByCode(code);
            currency.Rate = nudRate.Value;

            if(currency.Save())
            {
                MessageBox.Show("Currency rate was updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshCurrenciesList();
                cmbCurrencies.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Failed to update the currency rate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbSourceCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCode = cmbSourceCurrency.SelectedItem.ToString();

            clsCurrency currency = clsCurrency.FindByCode(selectedCode);

            if (currency != null)
            {
                lblSourceCountry.Text = "Country: " + currency.CountryName;
                lblSourceName.Text = "Name: " + currency.Name;
                lblSourceRate.Text = "Rate:" + currency.Rate.ToString("0.00");
            }
        }

        private void cmbDestCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCode = cmbDestCurrency.SelectedItem.ToString();

            clsCurrency currency = clsCurrency.FindByCode(selectedCode);

            if (currency != null)
            {
                lblDestCountry.Text = "Country: " + currency.CountryName;
                lblDestName.Text = "Name: " + currency.Name;
                lblDestRate.Text = "Rate:" + currency.Rate.ToString("0.00");
            }
        }

        private void nudAmount_ValueChanged(object sender, EventArgs e)
        {
            if (nudAmount.Value > 0)
            {
                btnConvert.Enabled = true;
            }
            else
            { btnConvert.Enabled = false; }
        }

        private void nudAmount_Leave(object sender, EventArgs e)
        {
            if (nudAmount.Value <= 0)
            {
                epValidateRate.SetError((NumericUpDown)sender, "Amount should be greater than 0");
            }
            else
                epValidateRate.SetError((NumericUpDown)sender, "");
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            clsCurrency from = clsCurrency.FindByCode(cmbSourceCurrency.SelectedItem.ToString());
            clsCurrency to = clsCurrency.FindByCode(cmbDestCurrency.SelectedItem.ToString());

            decimal result = from.Convert(nudAmount.Value, to);
            if (result != 0)
            {
                lblResult.Text = $"{nudAmount.Value} {from.Code} = {result} {to.Code}";
            }
        }
    }
}
