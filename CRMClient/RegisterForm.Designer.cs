namespace CRMClient;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        this.pnlBanner = new System.Windows.Forms.Panel();
        this.pnlRegisterContainer = new System.Windows.Forms.Panel();
        this.pnlRegisterInput = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSubTitle = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lineName = new System.Windows.Forms.Panel();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lineEmail = new System.Windows.Forms.Panel();
        this.lblPassword = new System.Windows.Forms.Label();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.linePassword = new System.Windows.Forms.Panel();
        this.lblTenantId = new System.Windows.Forms.Label();
        this.txtTenantId = new System.Windows.Forms.TextBox();
        this.lineTenantId = new System.Windows.Forms.Panel();
        this.lblRole = new System.Windows.Forms.Label();
        this.cmbRole = new System.Windows.Forms.ComboBox();
        this.btnRegister = new System.Windows.Forms.Button();
        this.lblLogin = new System.Windows.Forms.LinkLabel();
        this.tableLayoutPanel1.SuspendLayout();
        this.pnlRegisterContainer.SuspendLayout();
        this.pnlRegisterInput.SuspendLayout();
        this.SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        this.tableLayoutPanel1.ColumnCount = 2;
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
        this.tableLayoutPanel1.Controls.Add(this.pnlBanner, 0, 0);
        this.tableLayoutPanel1.Controls.Add(this.pnlRegisterContainer, 1, 0);
        this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
        this.tableLayoutPanel1.Name = "tableLayoutPanel1";
        this.tableLayoutPanel1.RowCount = 1;
        this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutPanel1.Size = new System.Drawing.Size(1200, 800);
        this.tableLayoutPanel1.TabIndex = 0;
        // 
        // pnlBanner
        // 
        this.pnlBanner.BackgroundImage = System.Drawing.Image.FromFile(System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Resources", "banner.png"));
        this.pnlBanner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        this.pnlBanner.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlBanner.Location = new System.Drawing.Point(0, 0);
        this.pnlBanner.Margin = new System.Windows.Forms.Padding(0);
        this.pnlBanner.Name = "pnlBanner";
        this.pnlBanner.Size = new System.Drawing.Size(480, 800);
        this.pnlBanner.TabIndex = 0;
        // 
        // pnlRegisterContainer
        // 
        this.pnlRegisterContainer.BackColor = System.Drawing.Color.White;
        this.pnlRegisterContainer.Controls.Add(this.pnlRegisterInput);
        this.pnlRegisterContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlRegisterContainer.Location = new System.Drawing.Point(480, 0);
        this.pnlRegisterContainer.Margin = new System.Windows.Forms.Padding(0);
        this.pnlRegisterContainer.Name = "pnlRegisterContainer";
        this.pnlRegisterContainer.Size = new System.Drawing.Size(720, 800);
        this.pnlRegisterContainer.TabIndex = 1;
        // 
        // pnlRegisterInput
        // 
        this.pnlRegisterInput.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.pnlRegisterInput.Controls.Add(this.lblTitle);
        this.pnlRegisterInput.Controls.Add(this.lblSubTitle);
        this.pnlRegisterInput.Controls.Add(this.lblName);
        this.pnlRegisterInput.Controls.Add(this.txtName);
        this.pnlRegisterInput.Controls.Add(this.lineName);
        this.pnlRegisterInput.Controls.Add(this.lblEmail);
        this.pnlRegisterInput.Controls.Add(this.txtEmail);
        this.pnlRegisterInput.Controls.Add(this.lineEmail);
        this.pnlRegisterInput.Controls.Add(this.lblPassword);
        this.pnlRegisterInput.Controls.Add(this.txtPassword);
        this.pnlRegisterInput.Controls.Add(this.linePassword);
        this.pnlRegisterInput.Controls.Add(this.lblTenantId);
        this.pnlRegisterInput.Controls.Add(this.txtTenantId);
        this.pnlRegisterInput.Controls.Add(this.lineTenantId);
        this.pnlRegisterInput.Controls.Add(this.lblRole);
        this.pnlRegisterInput.Controls.Add(this.cmbRole);
        this.pnlRegisterInput.Controls.Add(this.btnRegister);
        this.pnlRegisterInput.Controls.Add(this.lblLogin);
        this.pnlRegisterInput.Location = new System.Drawing.Point(110, 50);
        this.pnlRegisterInput.Name = "pnlRegisterInput";
        this.pnlRegisterInput.Size = new System.Drawing.Size(500, 700);
        this.pnlRegisterInput.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
        this.lblTitle.Location = new System.Drawing.Point(50, 40);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(185, 59);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Sign Up";
        // 
        // lblSubTitle
        // 
        this.lblSubTitle.AutoSize = true;
        this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSubTitle.ForeColor = System.Drawing.Color.Gray;
        this.lblSubTitle.Location = new System.Drawing.Point(60, 100);
        this.lblSubTitle.Name = "lblSubTitle";
        this.lblSubTitle.Size = new System.Drawing.Size(188, 20);
        this.lblSubTitle.TabIndex = 1;
        this.lblSubTitle.Text = "Create your CRM account.";
        // 
        // lblName
        // 
        this.lblName.AutoSize = true;
        this.lblName.ForeColor = System.Drawing.Color.Gray;
        this.lblName.Location = new System.Drawing.Point(60, 150);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(39, 15);
        this.lblName.TabIndex = 2;
        this.lblName.Text = "Name";
        // 
        // txtName
        // 
        this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtName.Location = new System.Drawing.Point(60, 170);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(380, 22);
        this.txtName.TabIndex = 3;
        // 
        // lineName
        // 
        this.lineName.BackColor = System.Drawing.Color.Gray;
        this.lineName.Location = new System.Drawing.Point(60, 195);
        this.lineName.Name = "lineName";
        this.lineName.Size = new System.Drawing.Size(380, 1);
        this.lineName.TabIndex = 4;
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.ForeColor = System.Drawing.Color.Gray;
        this.lblEmail.Location = new System.Drawing.Point(60, 220);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(36, 15);
        this.lblEmail.TabIndex = 5;
        this.lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtEmail.Location = new System.Drawing.Point(60, 240);
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Size = new System.Drawing.Size(380, 22);
        this.txtEmail.TabIndex = 6;
        // 
        // lineEmail
        // 
        this.lineEmail.BackColor = System.Drawing.Color.Gray;
        this.lineEmail.Location = new System.Drawing.Point(60, 265);
        this.lineEmail.Name = "lineEmail";
        this.lineEmail.Size = new System.Drawing.Size(380, 1);
        this.lineEmail.TabIndex = 7;
        // 
        // lblPassword
        // 
        this.lblPassword.AutoSize = true;
        this.lblPassword.ForeColor = System.Drawing.Color.Gray;
        this.lblPassword.Location = new System.Drawing.Point(60, 290);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(57, 15);
        this.lblPassword.TabIndex = 8;
        this.lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPassword.Location = new System.Drawing.Point(60, 310);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '●';
        this.txtPassword.Size = new System.Drawing.Size(380, 22);
        this.txtPassword.TabIndex = 9;
        // 
        // linePassword
        // 
        this.linePassword.BackColor = System.Drawing.Color.Gray;
        this.linePassword.Location = new System.Drawing.Point(60, 335);
        this.linePassword.Name = "linePassword";
        this.linePassword.Size = new System.Drawing.Size(380, 1);
        this.linePassword.TabIndex = 10;
        // 
        // lblTenantId
        // 
        this.lblTenantId.AutoSize = true;
        this.lblTenantId.ForeColor = System.Drawing.Color.Gray;
        this.lblTenantId.Location = new System.Drawing.Point(60, 360);
        this.lblTenantId.Name = "lblTenantId";
        this.lblTenantId.Size = new System.Drawing.Size(56, 15);
        this.lblTenantId.TabIndex = 11;
        this.lblTenantId.Text = "Tenant ID";
        // 
        // txtTenantId
        // 
        this.txtTenantId.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtTenantId.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtTenantId.Location = new System.Drawing.Point(60, 380);
        this.txtTenantId.Name = "txtTenantId";
        this.txtTenantId.Size = new System.Drawing.Size(380, 22);
        this.txtTenantId.TabIndex = 12;
        // 
        // lineTenantId
        // 
        this.lineTenantId.BackColor = System.Drawing.Color.Gray;
        this.lineTenantId.Location = new System.Drawing.Point(60, 405);
        this.lineTenantId.Name = "lineTenantId";
        this.lineTenantId.Size = new System.Drawing.Size(380, 1);
        this.lineTenantId.TabIndex = 13;
        // 
        // lblRole
        // 
        this.lblRole.AutoSize = true;
        this.lblRole.ForeColor = System.Drawing.Color.Gray;
        this.lblRole.Location = new System.Drawing.Point(60, 430);
        this.lblRole.Name = "lblRole";
        this.lblRole.Size = new System.Drawing.Size(30, 15);
        this.lblRole.TabIndex = 14;
        this.lblRole.Text = "Role";
        // 
        // cmbRole
        // 
        this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbRole.FormattingEnabled = true;
        this.cmbRole.Items.AddRange(new object[] {
        "Admin",
        "Employee"});
        this.cmbRole.Location = new System.Drawing.Point(60, 450);
        this.cmbRole.Name = "cmbRole";
        this.cmbRole.Size = new System.Drawing.Size(380, 29);
        this.cmbRole.TabIndex = 15;
        // 
        // btnRegister
        // 
        this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
        this.btnRegister.FlatAppearance.BorderSize = 0;
        this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnRegister.ForeColor = System.Drawing.Color.White;
        this.btnRegister.Location = new System.Drawing.Point(60, 520);
        this.btnRegister.Name = "btnRegister";
        this.btnRegister.Size = new System.Drawing.Size(380, 50);
        this.btnRegister.TabIndex = 16;
        this.btnRegister.Text = "Sign Up";
        this.btnRegister.UseVisualStyleBackColor = false;
        this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
        // 
        // lblLogin
        // 
        this.lblLogin.AutoSize = true;
        this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
        this.lblLogin.Location = new System.Drawing.Point(60, 580);
        this.lblLogin.Name = "lblLogin";
        this.lblLogin.Size = new System.Drawing.Size(189, 17);
        this.lblLogin.TabIndex = 17;
        this.lblLogin.TabStop = true;
        this.lblLogin.Text = "Already have an account? Log In";
        this.lblLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblLogin_LinkClicked);
        // 
        // RegisterForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1200, 800);
        this.Controls.Add(this.tableLayoutPanel1);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.Name = "RegisterForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "CRM SaaS - Register";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.tableLayoutPanel1.ResumeLayout(false);
        this.pnlRegisterContainer.ResumeLayout(false);
        this.pnlRegisterInput.ResumeLayout(false);
        this.pnlRegisterInput.PerformLayout();
        this.ResumeLayout(false);

    }

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.Panel pnlBanner;
    private System.Windows.Forms.Panel pnlRegisterContainer;
    private System.Windows.Forms.Panel pnlRegisterInput;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubTitle;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Panel lineName;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Panel lineEmail;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Panel linePassword;
    private System.Windows.Forms.Label lblTenantId;
    private System.Windows.Forms.TextBox txtTenantId;
    private System.Windows.Forms.Panel lineTenantId;
    private System.Windows.Forms.Label lblRole;
    private System.Windows.Forms.ComboBox cmbRole;
    private System.Windows.Forms.Button btnRegister;
    private System.Windows.Forms.LinkLabel lblLogin;
}
