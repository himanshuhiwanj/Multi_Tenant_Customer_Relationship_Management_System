namespace CRMClient;

partial class LoginForm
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
        this.pnlLoginContainer = new System.Windows.Forms.Panel();
        this.pnlLoginInput = new System.Windows.Forms.Panel();
        this.lblRegister = new System.Windows.Forms.LinkLabel();
        this.btnLogin = new System.Windows.Forms.Button();
        this.linePassword = new System.Windows.Forms.Panel();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this.lineEmail = new System.Windows.Forms.Panel();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.lblSubTitle = new System.Windows.Forms.Label();
        this.lblLoginTitle = new System.Windows.Forms.Label();
        this.tableLayoutPanel1.SuspendLayout();
        this.pnlLoginContainer.SuspendLayout();
        this.pnlLoginInput.SuspendLayout();
        this.SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        this.tableLayoutPanel1.ColumnCount = 2;
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
        this.tableLayoutPanel1.Controls.Add(this.pnlBanner, 0, 0);
        this.tableLayoutPanel1.Controls.Add(this.pnlLoginContainer, 1, 0);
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
        // pnlLoginContainer
        // 
        this.pnlLoginContainer.BackColor = System.Drawing.Color.White;
        this.pnlLoginContainer.Controls.Add(this.pnlLoginInput);
        this.pnlLoginContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlLoginContainer.Location = new System.Drawing.Point(480, 0);
        this.pnlLoginContainer.Margin = new System.Windows.Forms.Padding(0);
        this.pnlLoginContainer.Name = "pnlLoginContainer";
        this.pnlLoginContainer.Size = new System.Drawing.Size(720, 800);
        this.pnlLoginContainer.TabIndex = 1;
        // 
        // pnlLoginInput
        // 
        this.pnlLoginInput.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.pnlLoginInput.Controls.Add(this.lblRegister);
        this.pnlLoginInput.Controls.Add(this.btnLogin);
        this.pnlLoginInput.Controls.Add(this.linePassword);
        this.pnlLoginInput.Controls.Add(this.txtPassword);
        this.pnlLoginInput.Controls.Add(this.lblPassword);
        this.pnlLoginInput.Controls.Add(this.lineEmail);
        this.pnlLoginInput.Controls.Add(this.txtEmail);
        this.pnlLoginInput.Controls.Add(this.lblEmail);
        this.pnlLoginInput.Controls.Add(this.lblSubTitle);
        this.pnlLoginInput.Controls.Add(this.lblLoginTitle);
        this.pnlLoginInput.Location = new System.Drawing.Point(110, 125);
        this.pnlLoginInput.Name = "pnlLoginInput";
        this.pnlLoginInput.Size = new System.Drawing.Size(500, 550);
        this.pnlLoginInput.TabIndex = 0;
        // 
        // lblRegister
        // 
        this.lblRegister.AutoSize = true;
        this.lblRegister.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblRegister.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
        this.lblRegister.Location = new System.Drawing.Point(60, 470);
        this.lblRegister.Name = "lblRegister";
        this.lblRegister.Size = new System.Drawing.Size(189, 17);
        this.lblRegister.TabIndex = 10;
        this.lblRegister.TabStop = true;
        this.lblRegister.Text = "Don\'t have an account? Sign Up";
        this.lblRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblRegister_LinkClicked);
        // 
        // btnLogin
        // 
        this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
        this.btnLogin.FlatAppearance.BorderSize = 0;
        this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnLogin.ForeColor = System.Drawing.Color.White;
        this.btnLogin.Location = new System.Drawing.Point(60, 400);
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.Size = new System.Drawing.Size(380, 50);
        this.btnLogin.TabIndex = 9;
        this.btnLogin.Text = "Log in";
        this.btnLogin.UseVisualStyleBackColor = false;
        this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
        // 
        // linePassword
        // 
        this.linePassword.BackColor = System.Drawing.Color.Gray;
        this.linePassword.Location = new System.Drawing.Point(60, 350);
        this.linePassword.Name = "linePassword";
        this.linePassword.Size = new System.Drawing.Size(380, 1);
        this.linePassword.TabIndex = 8;
        // 
        // txtPassword
        // 
        this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPassword.Location = new System.Drawing.Point(60, 325);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '●';
        this.txtPassword.Size = new System.Drawing.Size(380, 22);
        this.txtPassword.TabIndex = 7;
        this.txtPassword.ForeColor = System.Drawing.Color.Black;
        // 
        // lblPassword
        // 
        this.lblPassword.AutoSize = true;
        this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblPassword.ForeColor = System.Drawing.Color.Gray;
        this.lblPassword.Location = new System.Drawing.Point(60, 305);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(63, 17);
        this.lblPassword.TabIndex = 6;
        this.lblPassword.Text = "Password";
        // 
        // lineEmail
        // 
        this.lineEmail.BackColor = System.Drawing.Color.Gray;
        this.lineEmail.Location = new System.Drawing.Point(60, 250);
        this.lineEmail.Name = "lineEmail";
        this.lineEmail.Size = new System.Drawing.Size(380, 1);
        this.lineEmail.TabIndex = 5;
        // 
        // txtEmail
        // 
        this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtEmail.Location = new System.Drawing.Point(60, 225);
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Size = new System.Drawing.Size(380, 22);
        this.txtEmail.TabIndex = 4;
        this.txtEmail.ForeColor = System.Drawing.Color.Black;
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblEmail.ForeColor = System.Drawing.Color.Gray;
        this.lblEmail.Location = new System.Drawing.Point(60, 205);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(91, 17);
        this.lblEmail.TabIndex = 3;
        this.lblEmail.Text = "Email Address";
        // 
        // lblSubTitle
        // 
        this.lblSubTitle.AutoSize = true;
        this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSubTitle.ForeColor = System.Drawing.Color.Gray;
        this.lblSubTitle.Location = new System.Drawing.Point(60, 130);
        this.lblSubTitle.Name = "lblSubTitle";
        this.lblSubTitle.Size = new System.Drawing.Size(225, 20);
        this.lblSubTitle.TabIndex = 2;
        this.lblSubTitle.Text = "Please fill in your credentials to login.";
        // 
        // lblLoginTitle
        // 
        this.lblLoginTitle.AutoSize = true;
        this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
        this.lblLoginTitle.Location = new System.Drawing.Point(50, 60);
        this.lblLoginTitle.Name = "lblLoginTitle";
        this.lblLoginTitle.Size = new System.Drawing.Size(170, 65);
        this.lblLoginTitle.TabIndex = 1;
        this.lblLoginTitle.Text = "Log in";
        // 
        // LoginForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1200, 800);
        this.Controls.Add(this.tableLayoutPanel1);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.Name = "LoginForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "CRM SaaS - Login";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.tableLayoutPanel1.ResumeLayout(false);
        this.pnlLoginContainer.ResumeLayout(false);
        this.pnlLoginInput.ResumeLayout(false);
        this.pnlLoginInput.PerformLayout();
        this.ResumeLayout(false);

    }

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.Panel pnlBanner;
    private System.Windows.Forms.Panel pnlLoginContainer;
    private System.Windows.Forms.Panel pnlLoginInput;
    private System.Windows.Forms.Label lblLoginTitle;
    private System.Windows.Forms.Label lblSubTitle;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Panel lineEmail;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Panel linePassword;
    private System.Windows.Forms.Button btnLogin;
    private System.Windows.Forms.LinkLabel lblRegister;
}
