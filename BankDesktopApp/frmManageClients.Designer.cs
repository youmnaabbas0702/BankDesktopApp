namespace BankDesktopApp
{
    partial class frmManageClients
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
            this.tpShowClients = new System.Windows.Forms.TabPage();
            this.cmsClients = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmDeposit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmWithdraw = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmTransfer = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.tpAddNewClient = new System.Windows.Forms.TabPage();
            this.lblPercentage = new System.Windows.Forms.Label();
            this.pbAddProfile = new System.Windows.Forms.ProgressBar();
            this.btnAddClient = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.nudAddBalance = new System.Windows.Forms.NumericUpDown();
            this.txtAddPhone = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtAddEmail = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtAddName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAddPinCode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAddAccNum = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tpUpdateClient = new System.Windows.Forms.TabPage();
            this.cmbAccountNumbers = new System.Windows.Forms.ComboBox();
            this.btnUpdateClient = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.nudUpdateBalance = new System.Windows.Forms.NumericUpDown();
            this.txtUpdatePhone = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtUpdateEmail = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtUpdateName = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtUpdatePinCode = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.epUniqueAccNum = new System.Windows.Forms.ErrorProvider(this.components);
            this.epRequired = new System.Windows.Forms.ErrorProvider(this.components);
            this.dgvAllClients = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblClientsCount = new System.Windows.Forms.Label();
            this.rbAsc = new System.Windows.Forms.RadioButton();
            this.rbDesc = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            TabControl1 = new System.Windows.Forms.TabControl();
            TabControl1.SuspendLayout();
            this.tpShowClients.SuspendLayout();
            this.cmsClients.SuspendLayout();
            this.tpAddNewClient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAddBalance)).BeginInit();
            this.tpUpdateClient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpdateBalance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epUniqueAccNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epRequired)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllClients)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // TabControl1
            // 
            TabControl1.Controls.Add(this.tpShowClients);
            TabControl1.Controls.Add(this.tpAddNewClient);
            TabControl1.Controls.Add(this.tpUpdateClient);
            TabControl1.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            TabControl1.Location = new System.Drawing.Point(297, 12);
            TabControl1.Name = "TabControl1";
            TabControl1.SelectedIndex = 0;
            TabControl1.Size = new System.Drawing.Size(1091, 599);
            TabControl1.TabIndex = 2;
            // 
            // tpShowClients
            // 
            this.tpShowClients.Controls.Add(this.groupBox1);
            this.tpShowClients.Controls.Add(this.lblClientsCount);
            this.tpShowClients.Controls.Add(this.txtSearch);
            this.tpShowClients.Controls.Add(this.label2);
            this.tpShowClients.Controls.Add(this.dgvAllClients);
            this.tpShowClients.Location = new System.Drawing.Point(4, 30);
            this.tpShowClients.Name = "tpShowClients";
            this.tpShowClients.Padding = new System.Windows.Forms.Padding(3);
            this.tpShowClients.Size = new System.Drawing.Size(1083, 565);
            this.tpShowClients.TabIndex = 0;
            this.tpShowClients.Text = "Show clients";
            this.tpShowClients.UseVisualStyleBackColor = true;
            // 
            // cmsClients
            // 
            this.cmsClients.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsClients.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmDeposit,
            this.tsmWithdraw,
            this.tsmTransfer,
            this.tsmDelete});
            this.cmsClients.Name = "cmsClients";
            this.cmsClients.Size = new System.Drawing.Size(161, 132);
            // 
            // tsmDeposit
            // 
            this.tsmDeposit.Name = "tsmDeposit";
            this.tsmDeposit.Size = new System.Drawing.Size(160, 32);
            this.tsmDeposit.Text = "Deposit";
            // 
            // tsmWithdraw
            // 
            this.tsmWithdraw.Name = "tsmWithdraw";
            this.tsmWithdraw.Size = new System.Drawing.Size(160, 32);
            this.tsmWithdraw.Text = "Withdraw";
            // 
            // tsmTransfer
            // 
            this.tsmTransfer.Name = "tsmTransfer";
            this.tsmTransfer.Size = new System.Drawing.Size(160, 32);
            this.tsmTransfer.Text = "Transfer";
            // 
            // tsmDelete
            // 
            this.tsmDelete.Name = "tsmDelete";
            this.tsmDelete.Size = new System.Drawing.Size(160, 32);
            this.tsmDelete.Text = "Delete";
            this.tsmDelete.Click += new System.EventHandler(this.tsmDelete_Click);
            // 
            // tpAddNewClient
            // 
            this.tpAddNewClient.Controls.Add(this.lblPercentage);
            this.tpAddNewClient.Controls.Add(this.pbAddProfile);
            this.tpAddNewClient.Controls.Add(this.btnAddClient);
            this.tpAddNewClient.Controls.Add(this.label9);
            this.tpAddNewClient.Controls.Add(this.nudAddBalance);
            this.tpAddNewClient.Controls.Add(this.txtAddPhone);
            this.tpAddNewClient.Controls.Add(this.label8);
            this.tpAddNewClient.Controls.Add(this.txtAddEmail);
            this.tpAddNewClient.Controls.Add(this.label7);
            this.tpAddNewClient.Controls.Add(this.txtAddName);
            this.tpAddNewClient.Controls.Add(this.label5);
            this.tpAddNewClient.Controls.Add(this.txtAddPinCode);
            this.tpAddNewClient.Controls.Add(this.label4);
            this.tpAddNewClient.Controls.Add(this.txtAddAccNum);
            this.tpAddNewClient.Controls.Add(this.label3);
            this.tpAddNewClient.Location = new System.Drawing.Point(4, 30);
            this.tpAddNewClient.Name = "tpAddNewClient";
            this.tpAddNewClient.Padding = new System.Windows.Forms.Padding(3);
            this.tpAddNewClient.Size = new System.Drawing.Size(1083, 565);
            this.tpAddNewClient.TabIndex = 1;
            this.tpAddNewClient.Text = "Add new client";
            this.tpAddNewClient.UseVisualStyleBackColor = true;
            // 
            // lblPercentage
            // 
            this.lblPercentage.AutoSize = true;
            this.lblPercentage.BackColor = System.Drawing.Color.White;
            this.lblPercentage.CausesValidation = false;
            this.lblPercentage.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblPercentage.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercentage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPercentage.Location = new System.Drawing.Point(674, 176);
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.Size = new System.Drawing.Size(95, 25);
            this.lblPercentage.TabIndex = 28;
            this.lblPercentage.Text = "Profile : ";
            // 
            // pbAddProfile
            // 
            this.pbAddProfile.Location = new System.Drawing.Point(679, 219);
            this.pbAddProfile.Name = "pbAddProfile";
            this.pbAddProfile.Size = new System.Drawing.Size(355, 85);
            this.pbAddProfile.TabIndex = 27;
            // 
            // btnAddClient
            // 
            this.btnAddClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnAddClient.Enabled = false;
            this.btnAddClient.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddClient.ForeColor = System.Drawing.Color.White;
            this.btnAddClient.Location = new System.Drawing.Point(201, 422);
            this.btnAddClient.Name = "btnAddClient";
            this.btnAddClient.Size = new System.Drawing.Size(270, 73);
            this.btnAddClient.TabIndex = 26;
            this.btnAddClient.Text = "Add client";
            this.btnAddClient.UseVisualStyleBackColor = false;
            this.btnAddClient.Click += new System.EventHandler(this.btnAddClient_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.White;
            this.label9.CausesValidation = false;
            this.label9.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label9.Location = new System.Drawing.Point(350, 279);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(89, 25);
            this.label9.TabIndex = 25;
            this.label9.Text = "Balance";
            // 
            // nudAddBalance
            // 
            this.nudAddBalance.Location = new System.Drawing.Point(355, 316);
            this.nudAddBalance.Name = "nudAddBalance";
            this.nudAddBalance.Size = new System.Drawing.Size(209, 31);
            this.nudAddBalance.TabIndex = 24;
            this.nudAddBalance.ValueChanged += new System.EventHandler(this.InputChanged);
            // 
            // txtAddPhone
            // 
            this.txtAddPhone.Location = new System.Drawing.Point(63, 316);
            this.txtAddPhone.Name = "txtAddPhone";
            this.txtAddPhone.Size = new System.Drawing.Size(216, 31);
            this.txtAddPhone.TabIndex = 23;
            this.txtAddPhone.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddPhone.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.White;
            this.label8.CausesValidation = false;
            this.label8.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label8.Location = new System.Drawing.Point(58, 279);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 25);
            this.label8.TabIndex = 22;
            this.label8.Text = "Phone";
            // 
            // txtAddEmail
            // 
            this.txtAddEmail.Location = new System.Drawing.Point(355, 197);
            this.txtAddEmail.Name = "txtAddEmail";
            this.txtAddEmail.Size = new System.Drawing.Size(216, 31);
            this.txtAddEmail.TabIndex = 21;
            this.txtAddEmail.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddEmail.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.CausesValidation = false;
            this.label7.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label7.Location = new System.Drawing.Point(356, 160);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 25);
            this.label7.TabIndex = 20;
            this.label7.Text = "Email";
            // 
            // txtAddName
            // 
            this.txtAddName.Location = new System.Drawing.Point(63, 197);
            this.txtAddName.Name = "txtAddName";
            this.txtAddName.Size = new System.Drawing.Size(216, 31);
            this.txtAddName.TabIndex = 17;
            this.txtAddName.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddName.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.CausesValidation = false;
            this.label5.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Location = new System.Drawing.Point(58, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 25);
            this.label5.TabIndex = 16;
            this.label5.Text = "Name";
            // 
            // txtAddPinCode
            // 
            this.txtAddPinCode.Location = new System.Drawing.Point(355, 78);
            this.txtAddPinCode.Name = "txtAddPinCode";
            this.txtAddPinCode.Size = new System.Drawing.Size(216, 31);
            this.txtAddPinCode.TabIndex = 15;
            this.txtAddPinCode.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddPinCode.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.CausesValidation = false;
            this.label4.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(356, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 25);
            this.label4.TabIndex = 14;
            this.label4.Text = "PinCode";
            // 
            // txtAddAccNum
            // 
            this.txtAddAccNum.Location = new System.Drawing.Point(63, 78);
            this.txtAddAccNum.Name = "txtAddAccNum";
            this.txtAddAccNum.Size = new System.Drawing.Size(216, 31);
            this.txtAddAccNum.TabIndex = 13;
            this.txtAddAccNum.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddAccNum.Leave += new System.EventHandler(this.txtAddAccNum_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.CausesValidation = false;
            this.label3.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(64, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 25);
            this.label3.TabIndex = 12;
            this.label3.Text = "Account number";
            // 
            // tpUpdateClient
            // 
            this.tpUpdateClient.Controls.Add(this.cmbAccountNumbers);
            this.tpUpdateClient.Controls.Add(this.btnUpdateClient);
            this.tpUpdateClient.Controls.Add(this.label10);
            this.tpUpdateClient.Controls.Add(this.nudUpdateBalance);
            this.tpUpdateClient.Controls.Add(this.txtUpdatePhone);
            this.tpUpdateClient.Controls.Add(this.label11);
            this.tpUpdateClient.Controls.Add(this.txtUpdateEmail);
            this.tpUpdateClient.Controls.Add(this.label12);
            this.tpUpdateClient.Controls.Add(this.txtUpdateName);
            this.tpUpdateClient.Controls.Add(this.label13);
            this.tpUpdateClient.Controls.Add(this.txtUpdatePinCode);
            this.tpUpdateClient.Controls.Add(this.label14);
            this.tpUpdateClient.Controls.Add(this.label15);
            this.tpUpdateClient.Location = new System.Drawing.Point(4, 30);
            this.tpUpdateClient.Name = "tpUpdateClient";
            this.tpUpdateClient.Size = new System.Drawing.Size(1083, 565);
            this.tpUpdateClient.TabIndex = 2;
            this.tpUpdateClient.Text = "Update client";
            this.tpUpdateClient.UseVisualStyleBackColor = true;
            // 
            // cmbAccountNumbers
            // 
            this.cmbAccountNumbers.FormattingEnabled = true;
            this.cmbAccountNumbers.Location = new System.Drawing.Point(69, 80);
            this.cmbAccountNumbers.Name = "cmbAccountNumbers";
            this.cmbAccountNumbers.Size = new System.Drawing.Size(210, 29);
            this.cmbAccountNumbers.TabIndex = 44;
            this.cmbAccountNumbers.SelectedIndexChanged += new System.EventHandler(this.cmbAccountNumbers_SelectedIndexChanged);
            // 
            // btnUpdateClient
            // 
            this.btnUpdateClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnUpdateClient.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateClient.ForeColor = System.Drawing.Color.White;
            this.btnUpdateClient.Location = new System.Drawing.Point(201, 422);
            this.btnUpdateClient.Name = "btnUpdateClient";
            this.btnUpdateClient.Size = new System.Drawing.Size(270, 73);
            this.btnUpdateClient.TabIndex = 41;
            this.btnUpdateClient.Text = "Update client";
            this.btnUpdateClient.UseVisualStyleBackColor = false;
            this.btnUpdateClient.Click += new System.EventHandler(this.btnUpdateClient_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.White;
            this.label10.CausesValidation = false;
            this.label10.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label10.Location = new System.Drawing.Point(350, 279);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(89, 25);
            this.label10.TabIndex = 40;
            this.label10.Text = "Balance";
            // 
            // nudUpdateBalance
            // 
            this.nudUpdateBalance.Location = new System.Drawing.Point(355, 316);
            this.nudUpdateBalance.Name = "nudUpdateBalance";
            this.nudUpdateBalance.Size = new System.Drawing.Size(209, 31);
            this.nudUpdateBalance.TabIndex = 39;
            // 
            // txtUpdatePhone
            // 
            this.txtUpdatePhone.Location = new System.Drawing.Point(63, 316);
            this.txtUpdatePhone.Name = "txtUpdatePhone";
            this.txtUpdatePhone.Size = new System.Drawing.Size(216, 31);
            this.txtUpdatePhone.TabIndex = 38;
            this.txtUpdatePhone.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.White;
            this.label11.CausesValidation = false;
            this.label11.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label11.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label11.Location = new System.Drawing.Point(58, 279);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(72, 25);
            this.label11.TabIndex = 37;
            this.label11.Text = "Phone";
            // 
            // txtUpdateEmail
            // 
            this.txtUpdateEmail.Location = new System.Drawing.Point(355, 197);
            this.txtUpdateEmail.Name = "txtUpdateEmail";
            this.txtUpdateEmail.Size = new System.Drawing.Size(216, 31);
            this.txtUpdateEmail.TabIndex = 36;
            this.txtUpdateEmail.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.White;
            this.label12.CausesValidation = false;
            this.label12.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label12.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label12.Location = new System.Drawing.Point(356, 160);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 25);
            this.label12.TabIndex = 35;
            this.label12.Text = "Email";
            // 
            // txtUpdateName
            // 
            this.txtUpdateName.Location = new System.Drawing.Point(63, 197);
            this.txtUpdateName.Name = "txtUpdateName";
            this.txtUpdateName.Size = new System.Drawing.Size(216, 31);
            this.txtUpdateName.TabIndex = 34;
            this.txtUpdateName.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.White;
            this.label13.CausesValidation = false;
            this.label13.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label13.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label13.Location = new System.Drawing.Point(58, 160);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(69, 25);
            this.label13.TabIndex = 33;
            this.label13.Text = "Name";
            // 
            // txtUpdatePinCode
            // 
            this.txtUpdatePinCode.Location = new System.Drawing.Point(355, 78);
            this.txtUpdatePinCode.Name = "txtUpdatePinCode";
            this.txtUpdatePinCode.Size = new System.Drawing.Size(216, 31);
            this.txtUpdatePinCode.TabIndex = 32;
            this.txtUpdatePinCode.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.White;
            this.label14.CausesValidation = false;
            this.label14.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label14.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label14.Location = new System.Drawing.Point(356, 41);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 25);
            this.label14.TabIndex = 31;
            this.label14.Text = "PinCode";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.White;
            this.label15.CausesValidation = false;
            this.label15.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label15.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label15.Location = new System.Drawing.Point(64, 41);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(173, 25);
            this.label15.TabIndex = 29;
            this.label15.Text = "Account number";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWelcome.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(20, 240);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(104, 25);
            this.lblWelcome.TabIndex = 8;
            this.lblWelcome.Text = "Welcome";
            // 
            // epUniqueAccNum
            // 
            this.epUniqueAccNum.ContainerControl = this;
            // 
            // epRequired
            // 
            this.epRequired.ContainerControl = this;
            // 
            // dgvAllClients
            // 
            this.dgvAllClients.AllowUserToAddRows = false;
            this.dgvAllClients.AllowUserToDeleteRows = false;
            this.dgvAllClients.AllowUserToResizeColumns = false;
            this.dgvAllClients.AllowUserToResizeRows = false;
            this.dgvAllClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllClients.ContextMenuStrip = this.cmsClients;
            this.dgvAllClients.Location = new System.Drawing.Point(29, 141);
            this.dgvAllClients.Name = "dgvAllClients";
            this.dgvAllClients.RowHeadersWidth = 62;
            this.dgvAllClients.RowTemplate.Height = 28;
            this.dgvAllClients.Size = new System.Drawing.Size(1033, 419);
            this.dgvAllClients.TabIndex = 1;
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
            this.label2.Size = new System.Drawing.Size(239, 25);
            this.label2.TabIndex = 9;
            this.label2.Text = "Search account number";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(24, 62);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(251, 31);
            this.txtSearch.TabIndex = 10;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblClientsCount
            // 
            this.lblClientsCount.AutoSize = true;
            this.lblClientsCount.BackColor = System.Drawing.Color.White;
            this.lblClientsCount.CausesValidation = false;
            this.lblClientsCount.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblClientsCount.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClientsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblClientsCount.Location = new System.Drawing.Point(24, 107);
            this.lblClientsCount.Name = "lblClientsCount";
            this.lblClientsCount.Size = new System.Drawing.Size(141, 25);
            this.lblClientsCount.TabIndex = 11;
            this.lblClientsCount.Text = "Clients found";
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
            this.rbAsc.CheckedChanged += new System.EventHandler(this.SortClients);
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
            this.rbDesc.CheckedChanged += new System.EventHandler(this.SortClients);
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
            // frmManageClients
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 623);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(TabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "frmManageClients";
            this.Text = "Clients";
            this.Load += new System.EventHandler(this.ListClients_Load);
            this.Controls.SetChildIndex(TabControl1, 0);
            this.Controls.SetChildIndex(this.lblWelcome, 0);
            TabControl1.ResumeLayout(false);
            this.tpShowClients.ResumeLayout(false);
            this.tpShowClients.PerformLayout();
            this.cmsClients.ResumeLayout(false);
            this.tpAddNewClient.ResumeLayout(false);
            this.tpAddNewClient.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAddBalance)).EndInit();
            this.tpUpdateClient.ResumeLayout(false);
            this.tpUpdateClient.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpdateBalance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epUniqueAccNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epRequired)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllClients)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TabPage tpShowClients;
        private System.Windows.Forms.TabPage tpAddNewClient;
        private System.Windows.Forms.TabPage tpUpdateClient;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudAddBalance;
        private System.Windows.Forms.TextBox txtAddPhone;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtAddEmail;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtAddName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtAddPinCode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAddAccNum;
        private System.Windows.Forms.Label lblPercentage;
        private System.Windows.Forms.ProgressBar pbAddProfile;
        private System.Windows.Forms.Button btnAddClient;
        private System.Windows.Forms.ErrorProvider epUniqueAccNum;
        private System.Windows.Forms.ErrorProvider epRequired;
        private System.Windows.Forms.ComboBox cmbAccountNumbers;
        private System.Windows.Forms.Button btnUpdateClient;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown nudUpdateBalance;
        private System.Windows.Forms.TextBox txtUpdatePhone;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtUpdateEmail;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtUpdateName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtUpdatePinCode;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ContextMenuStrip cmsClients;
        private System.Windows.Forms.ToolStripMenuItem tsmDeposit;
        private System.Windows.Forms.ToolStripMenuItem tsmWithdraw;
        private System.Windows.Forms.ToolStripMenuItem tsmTransfer;
        private System.Windows.Forms.ToolStripMenuItem tsmDelete;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbDesc;
        private System.Windows.Forms.RadioButton rbAsc;
        private System.Windows.Forms.Label lblClientsCount;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvAllClients;
    }
}