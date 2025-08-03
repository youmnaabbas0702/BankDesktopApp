namespace BankDesktopApp
{
    partial class frmTransactions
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
            System.Windows.Forms.TabControl TabControl1;
            this.tpDeposit = new System.Windows.Forms.TabPage();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.nudDeposit = new System.Windows.Forms.NumericUpDown();
            this.lblCurrentBalancetpDeposit = new System.Windows.Forms.Label();
            this.cmbDeposit = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tpWithdraw = new System.Windows.Forms.TabPage();
            this.lblWithdrawError = new System.Windows.Forms.Label();
            this.btnWithdraw = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.nudWithdraw = new System.Windows.Forms.NumericUpDown();
            this.lblCurrentBalancetpWithDraw = new System.Windows.Forms.Label();
            this.cmbWithdraw = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tpTransfer = new System.Windows.Forms.TabPage();
            this.lblDestinationBalance = new System.Windows.Forms.Label();
            this.cmbDestAcc = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.nudTransfer = new System.Windows.Forms.NumericUpDown();
            this.lblSourceBalance = new System.Windows.Forms.Label();
            this.cmbSourceAcc = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tpTransferLog = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbTransferDesc = new System.Windows.Forms.RadioButton();
            this.rbTransferAsc = new System.Windows.Forms.RadioButton();
            this.lblTransfersCount = new System.Windows.Forms.Label();
            this.txtTransferSearch = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.dgvTransferLog = new System.Windows.Forms.DataGridView();
            this.tpBalances = new System.Windows.Forms.TabPage();
            this.lblTotalBalances = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbBalancesDesc = new System.Windows.Forms.RadioButton();
            this.rbBalancesAsc = new System.Windows.Forms.RadioButton();
            this.lblBalancesCount = new System.Windows.Forms.Label();
            this.txtBalancesSearch = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.dgvTotalBalances = new System.Windows.Forms.DataGridView();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTransferError = new System.Windows.Forms.Label();
            TabControl1 = new System.Windows.Forms.TabControl();
            TabControl1.SuspendLayout();
            this.tpDeposit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeposit)).BeginInit();
            this.tpWithdraw.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWithdraw)).BeginInit();
            this.tpTransfer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTransfer)).BeginInit();
            this.tpTransferLog.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransferLog)).BeginInit();
            this.tpBalances.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalBalances)).BeginInit();
            this.SuspendLayout();
            // 
            // TabControl1
            // 
            TabControl1.Controls.Add(this.tpDeposit);
            TabControl1.Controls.Add(this.tpWithdraw);
            TabControl1.Controls.Add(this.tpTransfer);
            TabControl1.Controls.Add(this.tpTransferLog);
            TabControl1.Controls.Add(this.tpBalances);
            TabControl1.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            TabControl1.Location = new System.Drawing.Point(297, 12);
            TabControl1.Name = "TabControl1";
            TabControl1.SelectedIndex = 0;
            TabControl1.Size = new System.Drawing.Size(1091, 599);
            TabControl1.TabIndex = 9;
            // 
            // tpDeposit
            // 
            this.tpDeposit.Controls.Add(this.btnDeposit);
            this.tpDeposit.Controls.Add(this.label6);
            this.tpDeposit.Controls.Add(this.nudDeposit);
            this.tpDeposit.Controls.Add(this.lblCurrentBalancetpDeposit);
            this.tpDeposit.Controls.Add(this.cmbDeposit);
            this.tpDeposit.Controls.Add(this.label2);
            this.tpDeposit.Location = new System.Drawing.Point(4, 30);
            this.tpDeposit.Name = "tpDeposit";
            this.tpDeposit.Padding = new System.Windows.Forms.Padding(3);
            this.tpDeposit.Size = new System.Drawing.Size(1083, 565);
            this.tpDeposit.TabIndex = 0;
            this.tpDeposit.Text = "Deposit";
            this.tpDeposit.UseVisualStyleBackColor = true;
            // 
            // btnDeposit
            // 
            this.btnDeposit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnDeposit.Enabled = false;
            this.btnDeposit.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeposit.ForeColor = System.Drawing.Color.White;
            this.btnDeposit.Location = new System.Drawing.Point(29, 318);
            this.btnDeposit.Name = "btnDeposit";
            this.btnDeposit.Size = new System.Drawing.Size(270, 73);
            this.btnDeposit.TabIndex = 50;
            this.btnDeposit.Text = "Deposit";
            this.btnDeposit.UseVisualStyleBackColor = false;
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.CausesValidation = false;
            this.label6.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label6.Location = new System.Drawing.Point(29, 195);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(171, 25);
            this.label6.TabIndex = 49;
            this.label6.Text = "Deposit amount:";
            // 
            // nudDeposit
            // 
            this.nudDeposit.Location = new System.Drawing.Point(34, 232);
            this.nudDeposit.Name = "nudDeposit";
            this.nudDeposit.Size = new System.Drawing.Size(209, 31);
            this.nudDeposit.TabIndex = 48;
            this.nudDeposit.ValueChanged += new System.EventHandler(this.nudDeposit_ValueChanged);
            this.nudDeposit.Leave += new System.EventHandler(this.nudDeposit_Leave);
            // 
            // lblCurrentBalancetpDeposit
            // 
            this.lblCurrentBalancetpDeposit.AutoSize = true;
            this.lblCurrentBalancetpDeposit.BackColor = System.Drawing.Color.White;
            this.lblCurrentBalancetpDeposit.CausesValidation = false;
            this.lblCurrentBalancetpDeposit.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblCurrentBalancetpDeposit.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentBalancetpDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCurrentBalancetpDeposit.Location = new System.Drawing.Point(29, 120);
            this.lblCurrentBalancetpDeposit.Name = "lblCurrentBalancetpDeposit";
            this.lblCurrentBalancetpDeposit.Size = new System.Drawing.Size(200, 25);
            this.lblCurrentBalancetpDeposit.TabIndex = 47;
            this.lblCurrentBalancetpDeposit.Text = "Current balance is: ";
            // 
            // cmbDeposit
            // 
            this.cmbDeposit.FormattingEnabled = true;
            this.cmbDeposit.Location = new System.Drawing.Point(29, 69);
            this.cmbDeposit.Name = "cmbDeposit";
            this.cmbDeposit.Size = new System.Drawing.Size(210, 29);
            this.cmbDeposit.TabIndex = 46;
            this.cmbDeposit.SelectedIndexChanged += new System.EventHandler(this.cmbDeposit_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.CausesValidation = false;
            this.label2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(29, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 25);
            this.label2.TabIndex = 45;
            this.label2.Text = "Account number";
            // 
            // tpWithdraw
            // 
            this.tpWithdraw.Controls.Add(this.lblWithdrawError);
            this.tpWithdraw.Controls.Add(this.btnWithdraw);
            this.tpWithdraw.Controls.Add(this.label3);
            this.tpWithdraw.Controls.Add(this.nudWithdraw);
            this.tpWithdraw.Controls.Add(this.lblCurrentBalancetpWithDraw);
            this.tpWithdraw.Controls.Add(this.cmbWithdraw);
            this.tpWithdraw.Controls.Add(this.label5);
            this.tpWithdraw.Location = new System.Drawing.Point(4, 30);
            this.tpWithdraw.Name = "tpWithdraw";
            this.tpWithdraw.Padding = new System.Windows.Forms.Padding(3);
            this.tpWithdraw.Size = new System.Drawing.Size(1083, 565);
            this.tpWithdraw.TabIndex = 1;
            this.tpWithdraw.Text = "Withdraw";
            this.tpWithdraw.UseVisualStyleBackColor = true;
            // 
            // lblWithdrawError
            // 
            this.lblWithdrawError.AutoSize = true;
            this.lblWithdrawError.BackColor = System.Drawing.Color.White;
            this.lblWithdrawError.CausesValidation = false;
            this.lblWithdrawError.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblWithdrawError.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWithdrawError.ForeColor = System.Drawing.Color.Red;
            this.lblWithdrawError.Location = new System.Drawing.Point(30, 281);
            this.lblWithdrawError.Name = "lblWithdrawError";
            this.lblWithdrawError.Size = new System.Drawing.Size(271, 21);
            this.lblWithdrawError.TabIndex = 57;
            this.lblWithdrawError.Text = "Amount is greater than balance!";
            this.lblWithdrawError.Visible = false;
            // 
            // btnWithdraw
            // 
            this.btnWithdraw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnWithdraw.Enabled = false;
            this.btnWithdraw.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWithdraw.ForeColor = System.Drawing.Color.White;
            this.btnWithdraw.Location = new System.Drawing.Point(30, 318);
            this.btnWithdraw.Name = "btnWithdraw";
            this.btnWithdraw.Size = new System.Drawing.Size(270, 73);
            this.btnWithdraw.TabIndex = 56;
            this.btnWithdraw.Text = "Withdraw";
            this.btnWithdraw.UseVisualStyleBackColor = false;
            this.btnWithdraw.Click += new System.EventHandler(this.btnWithdraw_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.CausesValidation = false;
            this.label3.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(30, 195);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(193, 25);
            this.label3.TabIndex = 55;
            this.label3.Text = "Withdraw amount:";
            // 
            // nudWithdraw
            // 
            this.nudWithdraw.Location = new System.Drawing.Point(35, 232);
            this.nudWithdraw.Name = "nudWithdraw";
            this.nudWithdraw.Size = new System.Drawing.Size(209, 31);
            this.nudWithdraw.TabIndex = 54;
            this.nudWithdraw.ValueChanged += new System.EventHandler(this.nudWithdraw_ValueChanged);
            // 
            // lblCurrentBalancetpWithDraw
            // 
            this.lblCurrentBalancetpWithDraw.AutoSize = true;
            this.lblCurrentBalancetpWithDraw.BackColor = System.Drawing.Color.White;
            this.lblCurrentBalancetpWithDraw.CausesValidation = false;
            this.lblCurrentBalancetpWithDraw.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblCurrentBalancetpWithDraw.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentBalancetpWithDraw.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCurrentBalancetpWithDraw.Location = new System.Drawing.Point(30, 120);
            this.lblCurrentBalancetpWithDraw.Name = "lblCurrentBalancetpWithDraw";
            this.lblCurrentBalancetpWithDraw.Size = new System.Drawing.Size(203, 25);
            this.lblCurrentBalancetpWithDraw.TabIndex = 53;
            this.lblCurrentBalancetpWithDraw.Text = "Current Balance is: ";
            // 
            // cmbWithdraw
            // 
            this.cmbWithdraw.FormattingEnabled = true;
            this.cmbWithdraw.Location = new System.Drawing.Point(30, 69);
            this.cmbWithdraw.Name = "cmbWithdraw";
            this.cmbWithdraw.Size = new System.Drawing.Size(210, 29);
            this.cmbWithdraw.TabIndex = 52;
            this.cmbWithdraw.SelectedIndexChanged += new System.EventHandler(this.cmbWithdraw_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.CausesValidation = false;
            this.label5.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Location = new System.Drawing.Point(30, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(173, 25);
            this.label5.TabIndex = 51;
            this.label5.Text = "Account number";
            // 
            // tpTransfer
            // 
            this.tpTransfer.Controls.Add(this.lblTransferError);
            this.tpTransfer.Controls.Add(this.lblDestinationBalance);
            this.tpTransfer.Controls.Add(this.cmbDestAcc);
            this.tpTransfer.Controls.Add(this.label11);
            this.tpTransfer.Controls.Add(this.btnTransfer);
            this.tpTransfer.Controls.Add(this.label7);
            this.tpTransfer.Controls.Add(this.nudTransfer);
            this.tpTransfer.Controls.Add(this.lblSourceBalance);
            this.tpTransfer.Controls.Add(this.cmbSourceAcc);
            this.tpTransfer.Controls.Add(this.label9);
            this.tpTransfer.Location = new System.Drawing.Point(4, 30);
            this.tpTransfer.Name = "tpTransfer";
            this.tpTransfer.Size = new System.Drawing.Size(1083, 565);
            this.tpTransfer.TabIndex = 2;
            this.tpTransfer.Text = "Transfer";
            this.tpTransfer.UseVisualStyleBackColor = true;
            // 
            // lblDestinationBalance
            // 
            this.lblDestinationBalance.AutoSize = true;
            this.lblDestinationBalance.BackColor = System.Drawing.Color.White;
            this.lblDestinationBalance.CausesValidation = false;
            this.lblDestinationBalance.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblDestinationBalance.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestinationBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDestinationBalance.Location = new System.Drawing.Point(364, 123);
            this.lblDestinationBalance.Name = "lblDestinationBalance";
            this.lblDestinationBalance.Size = new System.Drawing.Size(200, 25);
            this.lblDestinationBalance.TabIndex = 65;
            this.lblDestinationBalance.Text = "Current balance is: ";
            // 
            // cmbDestAcc
            // 
            this.cmbDestAcc.FormattingEnabled = true;
            this.cmbDestAcc.Location = new System.Drawing.Point(364, 72);
            this.cmbDestAcc.Name = "cmbDestAcc";
            this.cmbDestAcc.Size = new System.Drawing.Size(210, 29);
            this.cmbDestAcc.TabIndex = 64;
            this.cmbDestAcc.SelectedIndexChanged += new System.EventHandler(this.cmbDestAcc_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.White;
            this.label11.CausesValidation = false;
            this.label11.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label11.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label11.Location = new System.Drawing.Point(364, 33);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(283, 25);
            this.label11.TabIndex = 63;
            this.label11.Text = "Destination account number";
            // 
            // btnTransfer
            // 
            this.btnTransfer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnTransfer.Enabled = false;
            this.btnTransfer.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransfer.ForeColor = System.Drawing.Color.White;
            this.btnTransfer.Location = new System.Drawing.Point(32, 321);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(270, 73);
            this.btnTransfer.TabIndex = 62;
            this.btnTransfer.Text = "Transfer";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.CausesValidation = false;
            this.label7.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label7.Location = new System.Drawing.Point(32, 198);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(179, 25);
            this.label7.TabIndex = 61;
            this.label7.Text = "Transfer amount:";
            // 
            // nudTransfer
            // 
            this.nudTransfer.Location = new System.Drawing.Point(37, 235);
            this.nudTransfer.Name = "nudTransfer";
            this.nudTransfer.Size = new System.Drawing.Size(209, 31);
            this.nudTransfer.TabIndex = 60;
            this.nudTransfer.ValueChanged += new System.EventHandler(this.nudTransfer_ValueChanged);
            // 
            // lblSourceBalance
            // 
            this.lblSourceBalance.AutoSize = true;
            this.lblSourceBalance.BackColor = System.Drawing.Color.White;
            this.lblSourceBalance.CausesValidation = false;
            this.lblSourceBalance.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblSourceBalance.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSourceBalance.Location = new System.Drawing.Point(32, 123);
            this.lblSourceBalance.Name = "lblSourceBalance";
            this.lblSourceBalance.Size = new System.Drawing.Size(200, 25);
            this.lblSourceBalance.TabIndex = 59;
            this.lblSourceBalance.Text = "Current balance is: ";
            // 
            // cmbSourceAcc
            // 
            this.cmbSourceAcc.FormattingEnabled = true;
            this.cmbSourceAcc.Location = new System.Drawing.Point(32, 72);
            this.cmbSourceAcc.Name = "cmbSourceAcc";
            this.cmbSourceAcc.Size = new System.Drawing.Size(210, 29);
            this.cmbSourceAcc.TabIndex = 58;
            this.cmbSourceAcc.SelectedIndexChanged += new System.EventHandler(this.cmbSourceAcc_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.White;
            this.label9.CausesValidation = false;
            this.label9.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label9.Location = new System.Drawing.Point(32, 33);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(240, 25);
            this.label9.TabIndex = 57;
            this.label9.Text = "Source account number";
            // 
            // tpTransferLog
            // 
            this.tpTransferLog.Controls.Add(this.groupBox1);
            this.tpTransferLog.Controls.Add(this.lblTransfersCount);
            this.tpTransferLog.Controls.Add(this.txtTransferSearch);
            this.tpTransferLog.Controls.Add(this.label16);
            this.tpTransferLog.Controls.Add(this.dgvTransferLog);
            this.tpTransferLog.Location = new System.Drawing.Point(4, 30);
            this.tpTransferLog.Name = "tpTransferLog";
            this.tpTransferLog.Size = new System.Drawing.Size(1083, 565);
            this.tpTransferLog.TabIndex = 4;
            this.tpTransferLog.Text = "Transfer Log";
            this.tpTransferLog.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbTransferDesc);
            this.groupBox1.Controls.Add(this.rbTransferAsc);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox1.Location = new System.Drawing.Point(866, 42);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(193, 74);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sort";
            // 
            // rbTransferDesc
            // 
            this.rbTransferDesc.AutoSize = true;
            this.rbTransferDesc.Location = new System.Drawing.Point(110, 31);
            this.rbTransferDesc.Name = "rbTransferDesc";
            this.rbTransferDesc.Size = new System.Drawing.Size(71, 25);
            this.rbTransferDesc.TabIndex = 1;
            this.rbTransferDesc.TabStop = true;
            this.rbTransferDesc.Text = "desc";
            this.rbTransferDesc.UseVisualStyleBackColor = true;
            this.rbTransferDesc.CheckedChanged += new System.EventHandler(this.SortTransfers);
            // 
            // rbTransferAsc
            // 
            this.rbTransferAsc.AutoSize = true;
            this.rbTransferAsc.Location = new System.Drawing.Point(7, 31);
            this.rbTransferAsc.Name = "rbTransferAsc";
            this.rbTransferAsc.Size = new System.Drawing.Size(61, 25);
            this.rbTransferAsc.TabIndex = 0;
            this.rbTransferAsc.TabStop = true;
            this.rbTransferAsc.Text = "asc";
            this.rbTransferAsc.UseVisualStyleBackColor = true;
            this.rbTransferAsc.CheckedChanged += new System.EventHandler(this.SortTransfers);
            // 
            // lblTransfersCount
            // 
            this.lblTransfersCount.AutoSize = true;
            this.lblTransfersCount.BackColor = System.Drawing.Color.White;
            this.lblTransfersCount.CausesValidation = false;
            this.lblTransfersCount.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblTransfersCount.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTransfersCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTransfersCount.Location = new System.Drawing.Point(22, 92);
            this.lblTransfersCount.Name = "lblTransfersCount";
            this.lblTransfersCount.Size = new System.Drawing.Size(165, 25);
            this.lblTransfersCount.TabIndex = 16;
            this.lblTransfersCount.Text = "Transfers found";
            // 
            // txtTransferSearch
            // 
            this.txtTransferSearch.Location = new System.Drawing.Point(22, 47);
            this.txtTransferSearch.Name = "txtTransferSearch";
            this.txtTransferSearch.Size = new System.Drawing.Size(251, 31);
            this.txtTransferSearch.TabIndex = 15;
            this.txtTransferSearch.TextChanged += new System.EventHandler(this.txtTransferSearch_TextChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.White;
            this.label16.CausesValidation = false;
            this.label16.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label16.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label16.Location = new System.Drawing.Point(22, 19);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(239, 25);
            this.label16.TabIndex = 14;
            this.label16.Text = "Search account number";
            // 
            // dgvTransferLog
            // 
            this.dgvTransferLog.AllowUserToAddRows = false;
            this.dgvTransferLog.AllowUserToDeleteRows = false;
            this.dgvTransferLog.AllowUserToResizeColumns = false;
            this.dgvTransferLog.AllowUserToResizeRows = false;
            this.dgvTransferLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransferLog.Location = new System.Drawing.Point(27, 126);
            this.dgvTransferLog.Name = "dgvTransferLog";
            this.dgvTransferLog.RowHeadersWidth = 62;
            this.dgvTransferLog.RowTemplate.Height = 28;
            this.dgvTransferLog.Size = new System.Drawing.Size(1033, 419);
            this.dgvTransferLog.TabIndex = 13;
            // 
            // tpBalances
            // 
            this.tpBalances.Controls.Add(this.lblTotalBalances);
            this.tpBalances.Controls.Add(this.groupBox2);
            this.tpBalances.Controls.Add(this.lblBalancesCount);
            this.tpBalances.Controls.Add(this.txtBalancesSearch);
            this.tpBalances.Controls.Add(this.label18);
            this.tpBalances.Controls.Add(this.dgvTotalBalances);
            this.tpBalances.Location = new System.Drawing.Point(4, 30);
            this.tpBalances.Name = "tpBalances";
            this.tpBalances.Size = new System.Drawing.Size(1083, 565);
            this.tpBalances.TabIndex = 3;
            this.tpBalances.Text = "Total balances";
            this.tpBalances.UseVisualStyleBackColor = true;
            // 
            // lblTotalBalances
            // 
            this.lblTotalBalances.BackColor = System.Drawing.Color.White;
            this.lblTotalBalances.CausesValidation = false;
            this.lblTotalBalances.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblTotalBalances.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBalances.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTotalBalances.Location = new System.Drawing.Point(243, 15);
            this.lblTotalBalances.Name = "lblTotalBalances";
            this.lblTotalBalances.Size = new System.Drawing.Size(554, 74);
            this.lblTotalBalances.TabIndex = 18;
            this.lblTotalBalances.Text = "Total Balances";
            this.lblTotalBalances.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbBalancesDesc);
            this.groupBox2.Controls.Add(this.rbBalancesAsc);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox2.Location = new System.Drawing.Point(778, 130);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(193, 74);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Sort";
            // 
            // rbBalancesDesc
            // 
            this.rbBalancesDesc.AutoSize = true;
            this.rbBalancesDesc.Location = new System.Drawing.Point(110, 31);
            this.rbBalancesDesc.Name = "rbBalancesDesc";
            this.rbBalancesDesc.Size = new System.Drawing.Size(71, 25);
            this.rbBalancesDesc.TabIndex = 1;
            this.rbBalancesDesc.TabStop = true;
            this.rbBalancesDesc.Text = "desc";
            this.rbBalancesDesc.UseVisualStyleBackColor = true;
            this.rbBalancesDesc.CheckedChanged += new System.EventHandler(this.SortBalances);
            // 
            // rbBalancesAsc
            // 
            this.rbBalancesAsc.AutoSize = true;
            this.rbBalancesAsc.Location = new System.Drawing.Point(7, 31);
            this.rbBalancesAsc.Name = "rbBalancesAsc";
            this.rbBalancesAsc.Size = new System.Drawing.Size(61, 25);
            this.rbBalancesAsc.TabIndex = 0;
            this.rbBalancesAsc.TabStop = true;
            this.rbBalancesAsc.Text = "asc";
            this.rbBalancesAsc.UseVisualStyleBackColor = true;
            this.rbBalancesAsc.CheckedChanged += new System.EventHandler(this.SortBalances);
            // 
            // lblBalancesCount
            // 
            this.lblBalancesCount.AutoSize = true;
            this.lblBalancesCount.BackColor = System.Drawing.Color.White;
            this.lblBalancesCount.CausesValidation = false;
            this.lblBalancesCount.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblBalancesCount.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBalancesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblBalancesCount.Location = new System.Drawing.Point(27, 193);
            this.lblBalancesCount.Name = "lblBalancesCount";
            this.lblBalancesCount.Size = new System.Drawing.Size(141, 25);
            this.lblBalancesCount.TabIndex = 16;
            this.lblBalancesCount.Text = "Clients found";
            // 
            // txtBalancesSearch
            // 
            this.txtBalancesSearch.Location = new System.Drawing.Point(27, 148);
            this.txtBalancesSearch.Name = "txtBalancesSearch";
            this.txtBalancesSearch.Size = new System.Drawing.Size(251, 31);
            this.txtBalancesSearch.TabIndex = 15;
            this.txtBalancesSearch.TextChanged += new System.EventHandler(this.txtBalancesSearch_TextChanged);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.White;
            this.label18.CausesValidation = false;
            this.label18.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label18.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label18.Location = new System.Drawing.Point(22, 120);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(239, 25);
            this.label18.TabIndex = 14;
            this.label18.Text = "Search account number";
            // 
            // dgvTotalBalances
            // 
            this.dgvTotalBalances.AllowUserToAddRows = false;
            this.dgvTotalBalances.AllowUserToDeleteRows = false;
            this.dgvTotalBalances.AllowUserToResizeColumns = false;
            this.dgvTotalBalances.AllowUserToResizeRows = false;
            this.dgvTotalBalances.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTotalBalances.Location = new System.Drawing.Point(27, 222);
            this.dgvTotalBalances.Name = "dgvTotalBalances";
            this.dgvTotalBalances.RowHeadersWidth = 62;
            this.dgvTotalBalances.RowTemplate.Height = 28;
            this.dgvTotalBalances.Size = new System.Drawing.Size(944, 323);
            this.dgvTotalBalances.TabIndex = 13;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWelcome.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(17, 237);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(104, 25);
            this.lblWelcome.TabIndex = 8;
            this.lblWelcome.Text = "Welcome";
            // 
            // lblTransferError
            // 
            this.lblTransferError.AutoSize = true;
            this.lblTransferError.BackColor = System.Drawing.Color.White;
            this.lblTransferError.CausesValidation = false;
            this.lblTransferError.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblTransferError.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTransferError.ForeColor = System.Drawing.Color.Red;
            this.lblTransferError.Location = new System.Drawing.Point(33, 285);
            this.lblTransferError.Name = "lblTransferError";
            this.lblTransferError.Size = new System.Drawing.Size(397, 21);
            this.lblTransferError.TabIndex = 66;
            this.lblTransferError.Text = "Amount is greater than source account balance!";
            this.lblTransferError.Visible = false;
            // 
            // frmTransactions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1376, 625);
            this.Controls.Add(TabControl1);
            this.Controls.Add(this.lblWelcome);
            this.Name = "frmTransactions";
            this.Text = "frmTransactions";
            this.Load += new System.EventHandler(this.frmTransactions_Load);
            this.Controls.SetChildIndex(this.lblWelcome, 0);
            this.Controls.SetChildIndex(TabControl1, 0);
            TabControl1.ResumeLayout(false);
            this.tpDeposit.ResumeLayout(false);
            this.tpDeposit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeposit)).EndInit();
            this.tpWithdraw.ResumeLayout(false);
            this.tpWithdraw.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWithdraw)).EndInit();
            this.tpTransfer.ResumeLayout(false);
            this.tpTransfer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTransfer)).EndInit();
            this.tpTransferLog.ResumeLayout(false);
            this.tpTransferLog.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransferLog)).EndInit();
            this.tpBalances.ResumeLayout(false);
            this.tpBalances.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalBalances)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.TabPage tpDeposit;
        private System.Windows.Forms.TabPage tpWithdraw;
        private System.Windows.Forms.TabPage tpTransfer;
        private System.Windows.Forms.TabPage tpTransferLog;
        private System.Windows.Forms.TabPage tpBalances;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudDeposit;
        private System.Windows.Forms.Label lblCurrentBalancetpDeposit;
        private System.Windows.Forms.ComboBox cmbDeposit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbTransferDesc;
        private System.Windows.Forms.RadioButton rbTransferAsc;
        private System.Windows.Forms.Label lblTransfersCount;
        private System.Windows.Forms.TextBox txtTransferSearch;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView dgvTransferLog;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbBalancesDesc;
        private System.Windows.Forms.RadioButton rbBalancesAsc;
        private System.Windows.Forms.Label lblBalancesCount;
        private System.Windows.Forms.TextBox txtBalancesSearch;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.DataGridView dgvTotalBalances;
        private System.Windows.Forms.Button btnWithdraw;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudWithdraw;
        private System.Windows.Forms.Label lblCurrentBalancetpWithDraw;
        private System.Windows.Forms.ComboBox cmbWithdraw;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDestinationBalance;
        private System.Windows.Forms.ComboBox cmbDestAcc;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudTransfer;
        private System.Windows.Forms.Label lblSourceBalance;
        private System.Windows.Forms.ComboBox cmbSourceAcc;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblTotalBalances;
        private System.Windows.Forms.Label lblWithdrawError;
        private System.Windows.Forms.Label lblTransferError;
    }
}