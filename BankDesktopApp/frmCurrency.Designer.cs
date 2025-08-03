namespace BankDesktopApp
{
    partial class frmCurrency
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TabControl TabControl1;
            this.tpShowCurrencies = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbDesc = new System.Windows.Forms.RadioButton();
            this.rbAsc = new System.Windows.Forms.RadioButton();
            this.lblCurrenciesCount = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvAllCurrencies = new System.Windows.Forms.DataGridView();
            this.tpUpdateRate = new System.Windows.Forms.TabPage();
            this.cmbCurrencies = new System.Windows.Forms.ComboBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.nudRate = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.tpCalculator = new System.Windows.Forms.TabPage();
            this.btnConvert = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblRate = new System.Windows.Forms.Label();
            this.epValidateRate = new System.Windows.Forms.ErrorProvider(this.components);
            this.cmbSourceCurrency = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbDestCurrency = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblSourceRate = new System.Windows.Forms.Label();
            this.lblSourceName = new System.Windows.Forms.Label();
            this.lblSourceCountry = new System.Windows.Forms.Label();
            this.lblDestRate = new System.Windows.Forms.Label();
            this.lblDestName = new System.Windows.Forms.Label();
            this.lblDestCountry = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.lblResult = new System.Windows.Forms.Label();
            TabControl1 = new System.Windows.Forms.TabControl();
            TabControl1.SuspendLayout();
            this.tpShowCurrencies.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllCurrencies)).BeginInit();
            this.tpUpdateRate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRate)).BeginInit();
            this.tpCalculator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.epValidateRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // TabControl1
            // 
            TabControl1.Controls.Add(this.tpShowCurrencies);
            TabControl1.Controls.Add(this.tpUpdateRate);
            TabControl1.Controls.Add(this.tpCalculator);
            TabControl1.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            TabControl1.Location = new System.Drawing.Point(297, 12);
            TabControl1.Name = "TabControl1";
            TabControl1.SelectedIndex = 0;
            TabControl1.Size = new System.Drawing.Size(1091, 599);
            TabControl1.TabIndex = 9;
            // 
            // tpShowCurrencies
            // 
            this.tpShowCurrencies.Controls.Add(this.groupBox1);
            this.tpShowCurrencies.Controls.Add(this.lblCurrenciesCount);
            this.tpShowCurrencies.Controls.Add(this.txtSearch);
            this.tpShowCurrencies.Controls.Add(this.label2);
            this.tpShowCurrencies.Controls.Add(this.dgvAllCurrencies);
            this.tpShowCurrencies.Location = new System.Drawing.Point(4, 30);
            this.tpShowCurrencies.Name = "tpShowCurrencies";
            this.tpShowCurrencies.Padding = new System.Windows.Forms.Padding(3);
            this.tpShowCurrencies.Size = new System.Drawing.Size(1083, 565);
            this.tpShowCurrencies.TabIndex = 0;
            this.tpShowCurrencies.Text = "Show currencies";
            this.tpShowCurrencies.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbDesc);
            this.groupBox1.Controls.Add(this.rbAsc);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox1.Location = new System.Drawing.Point(868, 57);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(193, 74);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sort";
            // 
            // rbDesc
            // 
            this.rbDesc.AutoSize = true;
            this.rbDesc.Location = new System.Drawing.Point(110, 31);
            this.rbDesc.Name = "rbDesc";
            this.rbDesc.Size = new System.Drawing.Size(71, 25);
            this.rbDesc.TabIndex = 1;
            this.rbDesc.TabStop = true;
            this.rbDesc.Text = "desc";
            this.rbDesc.UseVisualStyleBackColor = true;
            this.rbDesc.CheckedChanged += new System.EventHandler(this.SortCurrencies);
            // 
            // rbAsc
            // 
            this.rbAsc.AutoSize = true;
            this.rbAsc.Location = new System.Drawing.Point(7, 31);
            this.rbAsc.Name = "rbAsc";
            this.rbAsc.Size = new System.Drawing.Size(61, 25);
            this.rbAsc.TabIndex = 0;
            this.rbAsc.TabStop = true;
            this.rbAsc.Text = "asc";
            this.rbAsc.UseVisualStyleBackColor = true;
            this.rbAsc.CheckedChanged += new System.EventHandler(this.SortCurrencies);
            // 
            // lblCurrenciesCount
            // 
            this.lblCurrenciesCount.AutoSize = true;
            this.lblCurrenciesCount.BackColor = System.Drawing.Color.White;
            this.lblCurrenciesCount.CausesValidation = false;
            this.lblCurrenciesCount.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblCurrenciesCount.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrenciesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCurrenciesCount.Location = new System.Drawing.Point(24, 107);
            this.lblCurrenciesCount.Name = "lblCurrenciesCount";
            this.lblCurrenciesCount.Size = new System.Drawing.Size(178, 25);
            this.lblCurrenciesCount.TabIndex = 11;
            this.lblCurrenciesCount.Text = "Currencies found";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(24, 62);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(251, 31);
            this.txtSearch.TabIndex = 10;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.CausesValidation = false;
            this.label2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(24, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(314, 25);
            this.label2.TabIndex = 9;
            this.label2.Text = "Search currency code / country";
            // 
            // dgvAllCurrencies
            // 
            this.dgvAllCurrencies.AllowUserToAddRows = false;
            this.dgvAllCurrencies.AllowUserToDeleteRows = false;
            this.dgvAllCurrencies.AllowUserToResizeColumns = false;
            this.dgvAllCurrencies.AllowUserToResizeRows = false;
            this.dgvAllCurrencies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllCurrencies.Location = new System.Drawing.Point(29, 141);
            this.dgvAllCurrencies.Name = "dgvAllCurrencies";
            this.dgvAllCurrencies.RowHeadersWidth = 62;
            this.dgvAllCurrencies.RowTemplate.Height = 28;
            this.dgvAllCurrencies.Size = new System.Drawing.Size(907, 419);
            this.dgvAllCurrencies.TabIndex = 1;
            // 
            // tpUpdateRate
            // 
            this.tpUpdateRate.Controls.Add(this.lblRate);
            this.tpUpdateRate.Controls.Add(this.lblName);
            this.tpUpdateRate.Controls.Add(this.lblCountry);
            this.tpUpdateRate.Controls.Add(this.cmbCurrencies);
            this.tpUpdateRate.Controls.Add(this.btnUpdate);
            this.tpUpdateRate.Controls.Add(this.label9);
            this.tpUpdateRate.Controls.Add(this.nudRate);
            this.tpUpdateRate.Controls.Add(this.label3);
            this.tpUpdateRate.Location = new System.Drawing.Point(4, 30);
            this.tpUpdateRate.Name = "tpUpdateRate";
            this.tpUpdateRate.Padding = new System.Windows.Forms.Padding(3);
            this.tpUpdateRate.Size = new System.Drawing.Size(1083, 565);
            this.tpUpdateRate.TabIndex = 1;
            this.tpUpdateRate.Text = "Update rate";
            this.tpUpdateRate.UseVisualStyleBackColor = true;
            // 
            // cmbCurrencies
            // 
            this.cmbCurrencies.FormattingEnabled = true;
            this.cmbCurrencies.Location = new System.Drawing.Point(109, 94);
            this.cmbCurrencies.Name = "cmbCurrencies";
            this.cmbCurrencies.Size = new System.Drawing.Size(210, 29);
            this.cmbCurrencies.TabIndex = 45;
            this.cmbCurrencies.SelectedIndexChanged += new System.EventHandler(this.cmbCurrencies_SelectedIndexChanged);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnUpdate.Enabled = false;
            this.btnUpdate.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(201, 422);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(270, 73);
            this.btnUpdate.TabIndex = 26;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.White;
            this.label9.CausesValidation = false;
            this.label9.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label9.Location = new System.Drawing.Point(362, 57);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(128, 25);
            this.label9.TabIndex = 25;
            this.label9.Text = "New rate($)";
            // 
            // nudRate
            // 
            this.nudRate.DecimalPlaces = 4;
            this.nudRate.Location = new System.Drawing.Point(367, 94);
            this.nudRate.Name = "nudRate";
            this.nudRate.Size = new System.Drawing.Size(209, 31);
            this.nudRate.TabIndex = 24;
            this.nudRate.ValueChanged += new System.EventHandler(this.nudRate_ValueChanged);
            this.nudRate.Leave += new System.EventHandler(this.nudRate_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.CausesValidation = false;
            this.label3.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(110, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 25);
            this.label3.TabIndex = 12;
            this.label3.Text = "Currency code";
            // 
            // tpCalculator
            // 
            this.tpCalculator.Controls.Add(this.lblResult);
            this.tpCalculator.Controls.Add(this.label6);
            this.tpCalculator.Controls.Add(this.nudAmount);
            this.tpCalculator.Controls.Add(this.lblDestRate);
            this.tpCalculator.Controls.Add(this.lblDestName);
            this.tpCalculator.Controls.Add(this.lblDestCountry);
            this.tpCalculator.Controls.Add(this.lblSourceRate);
            this.tpCalculator.Controls.Add(this.lblSourceName);
            this.tpCalculator.Controls.Add(this.lblSourceCountry);
            this.tpCalculator.Controls.Add(this.cmbDestCurrency);
            this.tpCalculator.Controls.Add(this.label5);
            this.tpCalculator.Controls.Add(this.cmbSourceCurrency);
            this.tpCalculator.Controls.Add(this.label4);
            this.tpCalculator.Controls.Add(this.btnConvert);
            this.tpCalculator.Location = new System.Drawing.Point(4, 30);
            this.tpCalculator.Name = "tpCalculator";
            this.tpCalculator.Size = new System.Drawing.Size(1083, 565);
            this.tpCalculator.TabIndex = 2;
            this.tpCalculator.Text = "Currency calculator";
            this.tpCalculator.UseVisualStyleBackColor = true;
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnConvert.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(148, 396);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(270, 73);
            this.btnConvert.TabIndex = 41;
            this.btnConvert.Text = "Convert";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWelcome.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(16, 239);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(104, 25);
            this.lblWelcome.TabIndex = 8;
            this.lblWelcome.Text = "Welcome";
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.BackColor = System.Drawing.Color.White;
            this.lblCountry.CausesValidation = false;
            this.lblCountry.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblCountry.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCountry.Location = new System.Drawing.Point(104, 181);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(82, 21);
            this.lblCountry.TabIndex = 46;
            this.lblCountry.Text = "Country:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.White;
            this.lblName.CausesValidation = false;
            this.lblName.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblName.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblName.Location = new System.Drawing.Point(104, 222);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(64, 21);
            this.lblName.TabIndex = 47;
            this.lblName.Text = "Name:";
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.BackColor = System.Drawing.Color.White;
            this.lblRate.CausesValidation = false;
            this.lblRate.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblRate.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblRate.Location = new System.Drawing.Point(104, 263);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(53, 21);
            this.lblRate.TabIndex = 48;
            this.lblRate.Text = "Rate:";
            // 
            // epValidateRate
            // 
            this.epValidateRate.ContainerControl = this;
            // 
            // cmbSourceCurrency
            // 
            this.cmbSourceCurrency.FormattingEnabled = true;
            this.cmbSourceCurrency.Location = new System.Drawing.Point(60, 88);
            this.cmbSourceCurrency.Name = "cmbSourceCurrency";
            this.cmbSourceCurrency.Size = new System.Drawing.Size(210, 29);
            this.cmbSourceCurrency.TabIndex = 47;
            this.cmbSourceCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbSourceCurrency_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.CausesValidation = false;
            this.label4.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(61, 51);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(149, 25);
            this.label4.TabIndex = 46;
            this.label4.Text = "Convert from:";
            // 
            // cmbDestCurrency
            // 
            this.cmbDestCurrency.FormattingEnabled = true;
            this.cmbDestCurrency.Location = new System.Drawing.Point(408, 88);
            this.cmbDestCurrency.Name = "cmbDestCurrency";
            this.cmbDestCurrency.Size = new System.Drawing.Size(210, 29);
            this.cmbDestCurrency.TabIndex = 49;
            this.cmbDestCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbDestCurrency_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.CausesValidation = false;
            this.label5.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Location = new System.Drawing.Point(409, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 25);
            this.label5.TabIndex = 48;
            this.label5.Text = "Convert to:";
            // 
            // lblSourceRate
            // 
            this.lblSourceRate.AutoSize = true;
            this.lblSourceRate.BackColor = System.Drawing.Color.White;
            this.lblSourceRate.CausesValidation = false;
            this.lblSourceRate.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblSourceRate.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSourceRate.Location = new System.Drawing.Point(62, 232);
            this.lblSourceRate.Name = "lblSourceRate";
            this.lblSourceRate.Size = new System.Drawing.Size(53, 21);
            this.lblSourceRate.TabIndex = 52;
            this.lblSourceRate.Text = "Rate:";
            // 
            // lblSourceName
            // 
            this.lblSourceName.AutoSize = true;
            this.lblSourceName.BackColor = System.Drawing.Color.White;
            this.lblSourceName.CausesValidation = false;
            this.lblSourceName.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblSourceName.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSourceName.Location = new System.Drawing.Point(62, 191);
            this.lblSourceName.Name = "lblSourceName";
            this.lblSourceName.Size = new System.Drawing.Size(64, 21);
            this.lblSourceName.TabIndex = 51;
            this.lblSourceName.Text = "Name:";
            // 
            // lblSourceCountry
            // 
            this.lblSourceCountry.AutoSize = true;
            this.lblSourceCountry.BackColor = System.Drawing.Color.White;
            this.lblSourceCountry.CausesValidation = false;
            this.lblSourceCountry.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblSourceCountry.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceCountry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSourceCountry.Location = new System.Drawing.Point(62, 150);
            this.lblSourceCountry.Name = "lblSourceCountry";
            this.lblSourceCountry.Size = new System.Drawing.Size(82, 21);
            this.lblSourceCountry.TabIndex = 50;
            this.lblSourceCountry.Text = "Country:";
            // 
            // lblDestRate
            // 
            this.lblDestRate.AutoSize = true;
            this.lblDestRate.BackColor = System.Drawing.Color.White;
            this.lblDestRate.CausesValidation = false;
            this.lblDestRate.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblDestRate.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDestRate.Location = new System.Drawing.Point(410, 232);
            this.lblDestRate.Name = "lblDestRate";
            this.lblDestRate.Size = new System.Drawing.Size(53, 21);
            this.lblDestRate.TabIndex = 55;
            this.lblDestRate.Text = "Rate:";
            // 
            // lblDestName
            // 
            this.lblDestName.AutoSize = true;
            this.lblDestName.BackColor = System.Drawing.Color.White;
            this.lblDestName.CausesValidation = false;
            this.lblDestName.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblDestName.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDestName.Location = new System.Drawing.Point(410, 191);
            this.lblDestName.Name = "lblDestName";
            this.lblDestName.Size = new System.Drawing.Size(64, 21);
            this.lblDestName.TabIndex = 54;
            this.lblDestName.Text = "Name:";
            // 
            // lblDestCountry
            // 
            this.lblDestCountry.AutoSize = true;
            this.lblDestCountry.BackColor = System.Drawing.Color.White;
            this.lblDestCountry.CausesValidation = false;
            this.lblDestCountry.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblDestCountry.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestCountry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDestCountry.Location = new System.Drawing.Point(410, 150);
            this.lblDestCountry.Name = "lblDestCountry";
            this.lblDestCountry.Size = new System.Drawing.Size(82, 21);
            this.lblDestCountry.TabIndex = 53;
            this.lblDestCountry.Text = "Country:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.CausesValidation = false;
            this.label6.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label6.Location = new System.Drawing.Point(172, 284);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(220, 25);
            this.label6.TabIndex = 57;
            this.label6.Text = "Amount to exchange:";
            // 
            // nudAmount
            // 
            this.nudAmount.DecimalPlaces = 4;
            this.nudAmount.Location = new System.Drawing.Point(177, 321);
            this.nudAmount.Name = "nudAmount";
            this.nudAmount.Size = new System.Drawing.Size(209, 31);
            this.nudAmount.TabIndex = 56;
            this.nudAmount.ValueChanged += new System.EventHandler(this.nudAmount_ValueChanged);
            this.nudAmount.Leave += new System.EventHandler(this.nudAmount_Leave);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.BackColor = System.Drawing.Color.White;
            this.lblResult.CausesValidation = false;
            this.lblResult.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblResult.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblResult.Location = new System.Drawing.Point(172, 502);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(85, 30);
            this.lblResult.TabIndex = 58;
            this.lblResult.Text = "Result";
            // 
            // frmCurrency
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1415, 603);
            this.Controls.Add(TabControl1);
            this.Controls.Add(this.lblWelcome);
            this.Name = "frmCurrency";
            this.Text = "frmCurrency";
            this.Load += new System.EventHandler(this.frmCurrency_Load);
            this.Controls.SetChildIndex(this.lblWelcome, 0);
            this.Controls.SetChildIndex(TabControl1, 0);
            TabControl1.ResumeLayout(false);
            this.tpShowCurrencies.ResumeLayout(false);
            this.tpShowCurrencies.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllCurrencies)).EndInit();
            this.tpUpdateRate.ResumeLayout(false);
            this.tpUpdateRate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRate)).EndInit();
            this.tpCalculator.ResumeLayout(false);
            this.tpCalculator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.epValidateRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.TabPage tpShowCurrencies;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbDesc;
        private System.Windows.Forms.RadioButton rbAsc;
        private System.Windows.Forms.Label lblCurrenciesCount;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvAllCurrencies;
        private System.Windows.Forms.TabPage tpUpdateRate;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudRate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabPage tpCalculator;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.ComboBox cmbCurrencies;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.ErrorProvider epValidateRate;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private System.Windows.Forms.Label lblDestRate;
        private System.Windows.Forms.Label lblDestName;
        private System.Windows.Forms.Label lblDestCountry;
        private System.Windows.Forms.Label lblSourceRate;
        private System.Windows.Forms.Label lblSourceName;
        private System.Windows.Forms.Label lblSourceCountry;
        private System.Windows.Forms.ComboBox cmbDestCurrency;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbSourceCurrency;
        private System.Windows.Forms.Label label4;
    }
}