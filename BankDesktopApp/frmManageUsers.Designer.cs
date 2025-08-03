namespace BankDesktopApp
{
    partial class frmManageUsers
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
            this.tpShowUsers = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbDesc = new System.Windows.Forms.RadioButton();
            this.rbAsc = new System.Windows.Forms.RadioButton();
            this.lblUsersCount = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvAllUsers = new System.Windows.Forms.DataGridView();
            this.tpAddNewUser = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chkCurrency = new System.Windows.Forms.CheckBox();
            this.chkClientsTransactions = new System.Windows.Forms.CheckBox();
            this.chkManageUsers = new System.Windows.Forms.CheckBox();
            this.chkManageClients = new System.Windows.Forms.CheckBox();
            this.rbFullAccessNo = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.rbFullAccessYes = new System.Windows.Forms.RadioButton();
            this.lblPercentage = new System.Windows.Forms.Label();
            this.pbAddProfile = new System.Windows.Forms.ProgressBar();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.txtAddPassword = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtAddEmail = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtAddPhone = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAddName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAddUserName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tpUpdateUser = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.chkCurrencytpUpdate = new System.Windows.Forms.CheckBox();
            this.chkClientsTransactionstpUpdate = new System.Windows.Forms.CheckBox();
            this.chkManageUserstpUpdate = new System.Windows.Forms.CheckBox();
            this.chkManageClientstpUpdate = new System.Windows.Forms.CheckBox();
            this.rbFullAccessNotpUpdate = new System.Windows.Forms.RadioButton();
            this.label9 = new System.Windows.Forms.Label();
            this.rbFullAccessYestpUpdate = new System.Windows.Forms.RadioButton();
            this.btnUpdateUser = new System.Windows.Forms.Button();
            this.txtUpdatePassword = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtUpdateEmail = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtUpdatePhone = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtUpdateName = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.cmbUserNames = new System.Windows.Forms.ComboBox();
            this.tpLoginRegister = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbLoginsDesc = new System.Windows.Forms.RadioButton();
            this.rbLoginsAsc = new System.Windows.Forms.RadioButton();
            this.lblLoginsCount = new System.Windows.Forms.Label();
            this.txtSearchLogin = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.dgvLoginRegister = new System.Windows.Forms.DataGridView();
            this.epRequired = new System.Windows.Forms.ErrorProvider(this.components);
            this.epUniqueUserName = new System.Windows.Forms.ErrorProvider(this.components);
            TabControl1 = new System.Windows.Forms.TabControl();
            TabControl1.SuspendLayout();
            this.tpShowUsers.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllUsers)).BeginInit();
            this.tpAddNewUser.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tpUpdateUser.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tpLoginRegister.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoginRegister)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epRequired)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epUniqueUserName)).BeginInit();
            this.SuspendLayout();
            // 
            // TabControl1
            // 
            TabControl1.Controls.Add(this.tpShowUsers);
            TabControl1.Controls.Add(this.tpAddNewUser);
            TabControl1.Controls.Add(this.tpUpdateUser);
            TabControl1.Controls.Add(this.tpLoginRegister);
            TabControl1.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            TabControl1.Location = new System.Drawing.Point(308, 12);
            TabControl1.Name = "TabControl1";
            TabControl1.SelectedIndex = 0;
            TabControl1.Size = new System.Drawing.Size(1128, 599);
            TabControl1.TabIndex = 3;
            // 
            // tpShowUsers
            // 
            this.tpShowUsers.Controls.Add(this.groupBox1);
            this.tpShowUsers.Controls.Add(this.lblUsersCount);
            this.tpShowUsers.Controls.Add(this.txtSearch);
            this.tpShowUsers.Controls.Add(this.label2);
            this.tpShowUsers.Controls.Add(this.dgvAllUsers);
            this.tpShowUsers.Location = new System.Drawing.Point(4, 30);
            this.tpShowUsers.Name = "tpShowUsers";
            this.tpShowUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tpShowUsers.Size = new System.Drawing.Size(1120, 565);
            this.tpShowUsers.TabIndex = 0;
            this.tpShowUsers.Text = "Show users";
            this.tpShowUsers.UseVisualStyleBackColor = true;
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
            this.rbDesc.CheckedChanged += new System.EventHandler(this.SortUsers);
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
            this.rbAsc.CheckedChanged += new System.EventHandler(this.SortUsers);
            // 
            // lblUsersCount
            // 
            this.lblUsersCount.AutoSize = true;
            this.lblUsersCount.BackColor = System.Drawing.Color.White;
            this.lblUsersCount.CausesValidation = false;
            this.lblUsersCount.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblUsersCount.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsersCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblUsersCount.Location = new System.Drawing.Point(24, 107);
            this.lblUsersCount.Name = "lblUsersCount";
            this.lblUsersCount.Size = new System.Drawing.Size(128, 25);
            this.lblUsersCount.TabIndex = 11;
            this.lblUsersCount.Text = "Users found";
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
            this.label2.Size = new System.Drawing.Size(176, 25);
            this.label2.TabIndex = 9;
            this.label2.Text = "Search username";
            // 
            // dgvAllUsers
            // 
            this.dgvAllUsers.AllowUserToAddRows = false;
            this.dgvAllUsers.AllowUserToDeleteRows = false;
            this.dgvAllUsers.AllowUserToResizeColumns = false;
            this.dgvAllUsers.AllowUserToResizeRows = false;
            this.dgvAllUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllUsers.Location = new System.Drawing.Point(29, 141);
            this.dgvAllUsers.Name = "dgvAllUsers";
            this.dgvAllUsers.RowHeadersWidth = 62;
            this.dgvAllUsers.RowTemplate.Height = 28;
            this.dgvAllUsers.Size = new System.Drawing.Size(1033, 419);
            this.dgvAllUsers.TabIndex = 1;
            // 
            // tpAddNewUser
            // 
            this.tpAddNewUser.Controls.Add(this.groupBox3);
            this.tpAddNewUser.Controls.Add(this.lblPercentage);
            this.tpAddNewUser.Controls.Add(this.pbAddProfile);
            this.tpAddNewUser.Controls.Add(this.btnAddUser);
            this.tpAddNewUser.Controls.Add(this.txtAddPassword);
            this.tpAddNewUser.Controls.Add(this.label8);
            this.tpAddNewUser.Controls.Add(this.txtAddEmail);
            this.tpAddNewUser.Controls.Add(this.label7);
            this.tpAddNewUser.Controls.Add(this.txtAddPhone);
            this.tpAddNewUser.Controls.Add(this.label5);
            this.tpAddNewUser.Controls.Add(this.txtAddName);
            this.tpAddNewUser.Controls.Add(this.label4);
            this.tpAddNewUser.Controls.Add(this.txtAddUserName);
            this.tpAddNewUser.Controls.Add(this.label3);
            this.tpAddNewUser.Location = new System.Drawing.Point(4, 30);
            this.tpAddNewUser.Name = "tpAddNewUser";
            this.tpAddNewUser.Padding = new System.Windows.Forms.Padding(3);
            this.tpAddNewUser.Size = new System.Drawing.Size(1120, 565);
            this.tpAddNewUser.TabIndex = 1;
            this.tpAddNewUser.Text = "Add new user";
            this.tpAddNewUser.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.chkCurrency);
            this.groupBox3.Controls.Add(this.chkClientsTransactions);
            this.groupBox3.Controls.Add(this.chkManageUsers);
            this.groupBox3.Controls.Add(this.chkManageClients);
            this.groupBox3.Controls.Add(this.rbFullAccessNo);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.rbFullAccessYes);
            this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox3.Location = new System.Drawing.Point(596, 40);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(515, 159);
            this.groupBox3.TabIndex = 29;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Permissions";
            // 
            // chkCurrency
            // 
            this.chkCurrency.AutoSize = true;
            this.chkCurrency.Location = new System.Drawing.Point(278, 122);
            this.chkCurrency.Name = "chkCurrency";
            this.chkCurrency.Size = new System.Drawing.Size(192, 25);
            this.chkCurrency.TabIndex = 35;
            this.chkCurrency.Text = "Currency exchange";
            this.chkCurrency.UseVisualStyleBackColor = true;
            this.chkCurrency.CheckedChanged += new System.EventHandler(this.InputChanged);
            // 
            // chkClientsTransactions
            // 
            this.chkClientsTransactions.AutoSize = true;
            this.chkClientsTransactions.Location = new System.Drawing.Point(24, 120);
            this.chkClientsTransactions.Name = "chkClientsTransactions";
            this.chkClientsTransactions.Size = new System.Drawing.Size(197, 25);
            this.chkClientsTransactions.TabIndex = 34;
            this.chkClientsTransactions.Text = "Clients transactions";
            this.chkClientsTransactions.UseVisualStyleBackColor = true;
            this.chkClientsTransactions.CheckedChanged += new System.EventHandler(this.InputChanged);
            // 
            // chkManageUsers
            // 
            this.chkManageUsers.AutoSize = true;
            this.chkManageUsers.Location = new System.Drawing.Point(278, 74);
            this.chkManageUsers.Name = "chkManageUsers";
            this.chkManageUsers.Size = new System.Drawing.Size(148, 25);
            this.chkManageUsers.TabIndex = 33;
            this.chkManageUsers.Text = "Manage users";
            this.chkManageUsers.UseVisualStyleBackColor = true;
            this.chkManageUsers.CheckedChanged += new System.EventHandler(this.InputChanged);
            // 
            // chkManageClients
            // 
            this.chkManageClients.AutoSize = true;
            this.chkManageClients.Location = new System.Drawing.Point(24, 74);
            this.chkManageClients.Name = "chkManageClients";
            this.chkManageClients.Size = new System.Drawing.Size(160, 25);
            this.chkManageClients.TabIndex = 32;
            this.chkManageClients.Text = "Manage clients";
            this.chkManageClients.UseVisualStyleBackColor = true;
            this.chkManageClients.CheckedChanged += new System.EventHandler(this.InputChanged);
            // 
            // rbFullAccessNo
            // 
            this.rbFullAccessNo.AutoSize = true;
            this.rbFullAccessNo.Location = new System.Drawing.Point(266, 44);
            this.rbFullAccessNo.Name = "rbFullAccessNo";
            this.rbFullAccessNo.Size = new System.Drawing.Size(59, 25);
            this.rbFullAccessNo.TabIndex = 31;
            this.rbFullAccessNo.TabStop = true;
            this.rbFullAccessNo.Text = "No";
            this.rbFullAccessNo.UseVisualStyleBackColor = true;
            this.rbFullAccessNo.CheckedChanged += new System.EventHandler(this.InputChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.CausesValidation = false;
            this.label6.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label6.Location = new System.Drawing.Point(157, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(149, 21);
            this.label6.TabIndex = 30;
            this.label6.Text = "Give full access?";
            // 
            // rbFullAccessYes
            // 
            this.rbFullAccessYes.AutoSize = true;
            this.rbFullAccessYes.Location = new System.Drawing.Point(152, 44);
            this.rbFullAccessYes.Name = "rbFullAccessYes";
            this.rbFullAccessYes.Size = new System.Drawing.Size(66, 25);
            this.rbFullAccessYes.TabIndex = 0;
            this.rbFullAccessYes.TabStop = true;
            this.rbFullAccessYes.Text = "Yes";
            this.rbFullAccessYes.UseVisualStyleBackColor = true;
            this.rbFullAccessYes.CheckedChanged += new System.EventHandler(this.InputChanged);
            // 
            // lblPercentage
            // 
            this.lblPercentage.AutoSize = true;
            this.lblPercentage.BackColor = System.Drawing.Color.White;
            this.lblPercentage.CausesValidation = false;
            this.lblPercentage.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblPercentage.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercentage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPercentage.Location = new System.Drawing.Point(674, 229);
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.Size = new System.Drawing.Size(95, 25);
            this.lblPercentage.TabIndex = 28;
            this.lblPercentage.Text = "Profile : ";
            // 
            // pbAddProfile
            // 
            this.pbAddProfile.Location = new System.Drawing.Point(679, 272);
            this.pbAddProfile.Name = "pbAddProfile";
            this.pbAddProfile.Size = new System.Drawing.Size(355, 85);
            this.pbAddProfile.TabIndex = 27;
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnAddUser.Enabled = false;
            this.btnAddUser.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(155, 417);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(270, 73);
            this.btnAddUser.TabIndex = 26;
            this.btnAddUser.Text = "Add user";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // txtAddPassword
            // 
            this.txtAddPassword.Location = new System.Drawing.Point(63, 316);
            this.txtAddPassword.Name = "txtAddPassword";
            this.txtAddPassword.Size = new System.Drawing.Size(216, 31);
            this.txtAddPassword.TabIndex = 23;
            this.txtAddPassword.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddPassword.Leave += new System.EventHandler(this.RequiredField_Leave);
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
            this.label8.Size = new System.Drawing.Size(103, 25);
            this.label8.TabIndex = 22;
            this.label8.Text = "Password";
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
            // txtAddPhone
            // 
            this.txtAddPhone.Location = new System.Drawing.Point(63, 197);
            this.txtAddPhone.Name = "txtAddPhone";
            this.txtAddPhone.Size = new System.Drawing.Size(216, 31);
            this.txtAddPhone.TabIndex = 17;
            this.txtAddPhone.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddPhone.Leave += new System.EventHandler(this.RequiredField_Leave);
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
            this.label5.Size = new System.Drawing.Size(72, 25);
            this.label5.TabIndex = 16;
            this.label5.Text = "Phone";
            // 
            // txtAddName
            // 
            this.txtAddName.Location = new System.Drawing.Point(355, 78);
            this.txtAddName.Name = "txtAddName";
            this.txtAddName.Size = new System.Drawing.Size(216, 31);
            this.txtAddName.TabIndex = 15;
            this.txtAddName.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddName.Leave += new System.EventHandler(this.RequiredField_Leave);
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
            this.label4.Size = new System.Drawing.Size(69, 25);
            this.label4.TabIndex = 14;
            this.label4.Text = "Name";
            // 
            // txtAddUserName
            // 
            this.txtAddUserName.Location = new System.Drawing.Point(63, 78);
            this.txtAddUserName.Name = "txtAddUserName";
            this.txtAddUserName.Size = new System.Drawing.Size(216, 31);
            this.txtAddUserName.TabIndex = 13;
            this.txtAddUserName.TextChanged += new System.EventHandler(this.InputChanged);
            this.txtAddUserName.Leave += new System.EventHandler(this.RequiredField_Leave);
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
            this.label3.Size = new System.Drawing.Size(109, 25);
            this.label3.TabIndex = 12;
            this.label3.Text = "Username";
            // 
            // tpUpdateUser
            // 
            this.tpUpdateUser.Controls.Add(this.groupBox4);
            this.tpUpdateUser.Controls.Add(this.btnUpdateUser);
            this.tpUpdateUser.Controls.Add(this.txtUpdatePassword);
            this.tpUpdateUser.Controls.Add(this.label11);
            this.tpUpdateUser.Controls.Add(this.txtUpdateEmail);
            this.tpUpdateUser.Controls.Add(this.label12);
            this.tpUpdateUser.Controls.Add(this.txtUpdatePhone);
            this.tpUpdateUser.Controls.Add(this.label13);
            this.tpUpdateUser.Controls.Add(this.txtUpdateName);
            this.tpUpdateUser.Controls.Add(this.label14);
            this.tpUpdateUser.Controls.Add(this.label15);
            this.tpUpdateUser.Controls.Add(this.cmbUserNames);
            this.tpUpdateUser.Location = new System.Drawing.Point(4, 30);
            this.tpUpdateUser.Name = "tpUpdateUser";
            this.tpUpdateUser.Size = new System.Drawing.Size(1120, 565);
            this.tpUpdateUser.TabIndex = 2;
            this.tpUpdateUser.Text = "Update user";
            this.tpUpdateUser.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.chkCurrencytpUpdate);
            this.groupBox4.Controls.Add(this.chkClientsTransactionstpUpdate);
            this.groupBox4.Controls.Add(this.chkManageUserstpUpdate);
            this.groupBox4.Controls.Add(this.chkManageClientstpUpdate);
            this.groupBox4.Controls.Add(this.rbFullAccessNotpUpdate);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.rbFullAccessYestpUpdate);
            this.groupBox4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox4.Location = new System.Drawing.Point(572, 57);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(515, 159);
            this.groupBox4.TabIndex = 58;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Permissions";
            // 
            // chkCurrencytpUpdate
            // 
            this.chkCurrencytpUpdate.AutoSize = true;
            this.chkCurrencytpUpdate.Location = new System.Drawing.Point(278, 122);
            this.chkCurrencytpUpdate.Name = "chkCurrencytpUpdate";
            this.chkCurrencytpUpdate.Size = new System.Drawing.Size(192, 25);
            this.chkCurrencytpUpdate.TabIndex = 35;
            this.chkCurrencytpUpdate.Text = "Currency exchange";
            this.chkCurrencytpUpdate.UseVisualStyleBackColor = true;
            // 
            // chkClientsTransactionstpUpdate
            // 
            this.chkClientsTransactionstpUpdate.AutoSize = true;
            this.chkClientsTransactionstpUpdate.Location = new System.Drawing.Point(24, 120);
            this.chkClientsTransactionstpUpdate.Name = "chkClientsTransactionstpUpdate";
            this.chkClientsTransactionstpUpdate.Size = new System.Drawing.Size(197, 25);
            this.chkClientsTransactionstpUpdate.TabIndex = 34;
            this.chkClientsTransactionstpUpdate.Text = "Clients transactions";
            this.chkClientsTransactionstpUpdate.UseVisualStyleBackColor = true;
            // 
            // chkManageUserstpUpdate
            // 
            this.chkManageUserstpUpdate.AutoSize = true;
            this.chkManageUserstpUpdate.Location = new System.Drawing.Point(278, 74);
            this.chkManageUserstpUpdate.Name = "chkManageUserstpUpdate";
            this.chkManageUserstpUpdate.Size = new System.Drawing.Size(148, 25);
            this.chkManageUserstpUpdate.TabIndex = 33;
            this.chkManageUserstpUpdate.Text = "Manage users";
            this.chkManageUserstpUpdate.UseVisualStyleBackColor = true;
            // 
            // chkManageClientstpUpdate
            // 
            this.chkManageClientstpUpdate.AutoSize = true;
            this.chkManageClientstpUpdate.Location = new System.Drawing.Point(24, 74);
            this.chkManageClientstpUpdate.Name = "chkManageClientstpUpdate";
            this.chkManageClientstpUpdate.Size = new System.Drawing.Size(160, 25);
            this.chkManageClientstpUpdate.TabIndex = 32;
            this.chkManageClientstpUpdate.Text = "Manage clients";
            this.chkManageClientstpUpdate.UseVisualStyleBackColor = true;
            // 
            // rbFullAccessNotpUpdate
            // 
            this.rbFullAccessNotpUpdate.AutoSize = true;
            this.rbFullAccessNotpUpdate.Location = new System.Drawing.Point(266, 44);
            this.rbFullAccessNotpUpdate.Name = "rbFullAccessNotpUpdate";
            this.rbFullAccessNotpUpdate.Size = new System.Drawing.Size(59, 25);
            this.rbFullAccessNotpUpdate.TabIndex = 31;
            this.rbFullAccessNotpUpdate.TabStop = true;
            this.rbFullAccessNotpUpdate.Text = "No";
            this.rbFullAccessNotpUpdate.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.White;
            this.label9.CausesValidation = false;
            this.label9.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label9.Location = new System.Drawing.Point(157, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(149, 21);
            this.label9.TabIndex = 30;
            this.label9.Text = "Give full access?";
            // 
            // rbFullAccessYestpUpdate
            // 
            this.rbFullAccessYestpUpdate.AutoSize = true;
            this.rbFullAccessYestpUpdate.Location = new System.Drawing.Point(152, 44);
            this.rbFullAccessYestpUpdate.Name = "rbFullAccessYestpUpdate";
            this.rbFullAccessYestpUpdate.Size = new System.Drawing.Size(66, 25);
            this.rbFullAccessYestpUpdate.TabIndex = 0;
            this.rbFullAccessYestpUpdate.TabStop = true;
            this.rbFullAccessYestpUpdate.Text = "Yes";
            this.rbFullAccessYestpUpdate.UseVisualStyleBackColor = true;
            // 
            // btnUpdateUser
            // 
            this.btnUpdateUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnUpdateUser.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateUser.ForeColor = System.Drawing.Color.White;
            this.btnUpdateUser.Location = new System.Drawing.Point(131, 434);
            this.btnUpdateUser.Name = "btnUpdateUser";
            this.btnUpdateUser.Size = new System.Drawing.Size(270, 73);
            this.btnUpdateUser.TabIndex = 55;
            this.btnUpdateUser.Text = "Update user";
            this.btnUpdateUser.UseVisualStyleBackColor = false;
            this.btnUpdateUser.Click += new System.EventHandler(this.btnUpdateUser_Click);
            // 
            // txtUpdatePassword
            // 
            this.txtUpdatePassword.Location = new System.Drawing.Point(39, 333);
            this.txtUpdatePassword.Name = "txtUpdatePassword";
            this.txtUpdatePassword.Size = new System.Drawing.Size(216, 31);
            this.txtUpdatePassword.TabIndex = 54;
            this.txtUpdatePassword.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.White;
            this.label11.CausesValidation = false;
            this.label11.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label11.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label11.Location = new System.Drawing.Point(34, 296);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(103, 25);
            this.label11.TabIndex = 53;
            this.label11.Text = "Password";
            // 
            // txtUpdateEmail
            // 
            this.txtUpdateEmail.Location = new System.Drawing.Point(331, 214);
            this.txtUpdateEmail.Name = "txtUpdateEmail";
            this.txtUpdateEmail.Size = new System.Drawing.Size(216, 31);
            this.txtUpdateEmail.TabIndex = 52;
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
            this.label12.Location = new System.Drawing.Point(332, 177);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 25);
            this.label12.TabIndex = 51;
            this.label12.Text = "Email";
            // 
            // txtUpdatePhone
            // 
            this.txtUpdatePhone.Location = new System.Drawing.Point(39, 214);
            this.txtUpdatePhone.Name = "txtUpdatePhone";
            this.txtUpdatePhone.Size = new System.Drawing.Size(216, 31);
            this.txtUpdatePhone.TabIndex = 50;
            this.txtUpdatePhone.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.White;
            this.label13.CausesValidation = false;
            this.label13.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label13.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label13.Location = new System.Drawing.Point(34, 177);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(72, 25);
            this.label13.TabIndex = 49;
            this.label13.Text = "Phone";
            // 
            // txtUpdateName
            // 
            this.txtUpdateName.Location = new System.Drawing.Point(331, 95);
            this.txtUpdateName.Name = "txtUpdateName";
            this.txtUpdateName.Size = new System.Drawing.Size(216, 31);
            this.txtUpdateName.TabIndex = 48;
            this.txtUpdateName.Leave += new System.EventHandler(this.RequiredField_Leave);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.White;
            this.label14.CausesValidation = false;
            this.label14.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label14.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label14.Location = new System.Drawing.Point(332, 58);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(69, 25);
            this.label14.TabIndex = 47;
            this.label14.Text = "Name";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.White;
            this.label15.CausesValidation = false;
            this.label15.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label15.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label15.Location = new System.Drawing.Point(40, 58);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(109, 25);
            this.label15.TabIndex = 45;
            this.label15.Text = "Username";
            // 
            // cmbUserNames
            // 
            this.cmbUserNames.FormattingEnabled = true;
            this.cmbUserNames.Location = new System.Drawing.Point(39, 97);
            this.cmbUserNames.Name = "cmbUserNames";
            this.cmbUserNames.Size = new System.Drawing.Size(210, 29);
            this.cmbUserNames.TabIndex = 44;
            this.cmbUserNames.SelectedIndexChanged += new System.EventHandler(this.cmbUserNames_SelectedIndexChanged);
            // 
            // tpLoginRegister
            // 
            this.tpLoginRegister.Controls.Add(this.groupBox2);
            this.tpLoginRegister.Controls.Add(this.lblLoginsCount);
            this.tpLoginRegister.Controls.Add(this.txtSearchLogin);
            this.tpLoginRegister.Controls.Add(this.label16);
            this.tpLoginRegister.Controls.Add(this.dgvLoginRegister);
            this.tpLoginRegister.Location = new System.Drawing.Point(4, 30);
            this.tpLoginRegister.Name = "tpLoginRegister";
            this.tpLoginRegister.Size = new System.Drawing.Size(1120, 565);
            this.tpLoginRegister.TabIndex = 3;
            this.tpLoginRegister.Text = "Login register";
            this.tpLoginRegister.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbLoginsDesc);
            this.groupBox2.Controls.Add(this.rbLoginsAsc);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox2.Location = new System.Drawing.Point(885, 42);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(193, 74);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Sort";
            // 
            // rbLoginsDesc
            // 
            this.rbLoginsDesc.AutoSize = true;
            this.rbLoginsDesc.Location = new System.Drawing.Point(110, 31);
            this.rbLoginsDesc.Name = "rbLoginsDesc";
            this.rbLoginsDesc.Size = new System.Drawing.Size(71, 25);
            this.rbLoginsDesc.TabIndex = 1;
            this.rbLoginsDesc.TabStop = true;
            this.rbLoginsDesc.Text = "desc";
            this.rbLoginsDesc.UseVisualStyleBackColor = true;
            this.rbLoginsDesc.CheckedChanged += new System.EventHandler(this.SortLoginRegister);
            // 
            // rbLoginsAsc
            // 
            this.rbLoginsAsc.AutoSize = true;
            this.rbLoginsAsc.Location = new System.Drawing.Point(7, 31);
            this.rbLoginsAsc.Name = "rbLoginsAsc";
            this.rbLoginsAsc.Size = new System.Drawing.Size(61, 25);
            this.rbLoginsAsc.TabIndex = 0;
            this.rbLoginsAsc.TabStop = true;
            this.rbLoginsAsc.Text = "asc";
            this.rbLoginsAsc.UseVisualStyleBackColor = true;
            this.rbLoginsAsc.CheckedChanged += new System.EventHandler(this.SortLoginRegister);
            // 
            // lblLoginsCount
            // 
            this.lblLoginsCount.AutoSize = true;
            this.lblLoginsCount.BackColor = System.Drawing.Color.White;
            this.lblLoginsCount.CausesValidation = false;
            this.lblLoginsCount.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblLoginsCount.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblLoginsCount.Location = new System.Drawing.Point(41, 92);
            this.lblLoginsCount.Name = "lblLoginsCount";
            this.lblLoginsCount.Size = new System.Drawing.Size(140, 25);
            this.lblLoginsCount.TabIndex = 16;
            this.lblLoginsCount.Text = "Logins found";
            // 
            // txtSearchLogin
            // 
            this.txtSearchLogin.Location = new System.Drawing.Point(41, 47);
            this.txtSearchLogin.Name = "txtSearchLogin";
            this.txtSearchLogin.Size = new System.Drawing.Size(251, 31);
            this.txtSearchLogin.TabIndex = 15;
            this.txtSearchLogin.TextChanged += new System.EventHandler(this.txtSearchLogin_TextChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.White;
            this.label16.CausesValidation = false;
            this.label16.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.label16.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label16.Location = new System.Drawing.Point(41, 19);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(176, 25);
            this.label16.TabIndex = 14;
            this.label16.Text = "Search username";
            // 
            // dgvLoginRegister
            // 
            this.dgvLoginRegister.AllowUserToAddRows = false;
            this.dgvLoginRegister.AllowUserToDeleteRows = false;
            this.dgvLoginRegister.AllowUserToResizeColumns = false;
            this.dgvLoginRegister.AllowUserToResizeRows = false;
            this.dgvLoginRegister.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoginRegister.Location = new System.Drawing.Point(46, 126);
            this.dgvLoginRegister.Name = "dgvLoginRegister";
            this.dgvLoginRegister.RowHeadersWidth = 62;
            this.dgvLoginRegister.RowTemplate.Height = 28;
            this.dgvLoginRegister.Size = new System.Drawing.Size(1033, 419);
            this.dgvLoginRegister.TabIndex = 13;
            // 
            // epRequired
            // 
            this.epRequired.ContainerControl = this;
            // 
            // epUniqueUserName
            // 
            this.epUniqueUserName.ContainerControl = this;
            // 
            // frmManageUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1528, 691);
            this.Controls.Add(TabControl1);
            this.Name = "frmManageUsers";
            this.Text = "frmManageUsers";
            this.Load += new System.EventHandler(this.frmManageUsers_Load);
            this.Controls.SetChildIndex(TabControl1, 0);
            TabControl1.ResumeLayout(false);
            this.tpShowUsers.ResumeLayout(false);
            this.tpShowUsers.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllUsers)).EndInit();
            this.tpAddNewUser.ResumeLayout(false);
            this.tpAddNewUser.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tpUpdateUser.ResumeLayout(false);
            this.tpUpdateUser.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.tpLoginRegister.ResumeLayout(false);
            this.tpLoginRegister.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoginRegister)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epRequired)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epUniqueUserName)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tpShowUsers;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbDesc;
        private System.Windows.Forms.RadioButton rbAsc;
        private System.Windows.Forms.Label lblUsersCount;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvAllUsers;
        private System.Windows.Forms.TabPage tpAddNewUser;
        private System.Windows.Forms.Label lblPercentage;
        private System.Windows.Forms.ProgressBar pbAddProfile;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.TextBox txtAddPassword;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtAddEmail;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtAddPhone;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtAddName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAddUserName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabPage tpUpdateUser;
        private System.Windows.Forms.ComboBox cmbUserNames;
        private System.Windows.Forms.TabPage tpLoginRegister;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbLoginsDesc;
        private System.Windows.Forms.RadioButton rbLoginsAsc;
        private System.Windows.Forms.Label lblLoginsCount;
        private System.Windows.Forms.TextBox txtSearchLogin;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView dgvLoginRegister;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rbFullAccessYes;
        private System.Windows.Forms.CheckBox chkCurrency;
        private System.Windows.Forms.CheckBox chkClientsTransactions;
        private System.Windows.Forms.CheckBox chkManageUsers;
        private System.Windows.Forms.CheckBox chkManageClients;
        private System.Windows.Forms.RadioButton rbFullAccessNo;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox chkCurrencytpUpdate;
        private System.Windows.Forms.CheckBox chkClientsTransactionstpUpdate;
        private System.Windows.Forms.CheckBox chkManageUserstpUpdate;
        private System.Windows.Forms.CheckBox chkManageClientstpUpdate;
        private System.Windows.Forms.RadioButton rbFullAccessNotpUpdate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton rbFullAccessYestpUpdate;
        private System.Windows.Forms.Button btnUpdateUser;
        private System.Windows.Forms.TextBox txtUpdatePassword;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtUpdateEmail;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtUpdatePhone;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtUpdateName;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ErrorProvider epRequired;
        private System.Windows.Forms.ErrorProvider epUniqueUserName;
    }
}