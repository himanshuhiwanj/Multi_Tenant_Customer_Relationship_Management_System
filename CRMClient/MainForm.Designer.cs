namespace CRMClient;

partial class MainForm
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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        this.pnlSidebar = new System.Windows.Forms.Panel();
        this.btnLogout = new System.Windows.Forms.Button();
        this.btnTenantsNav = new System.Windows.Forms.Button();
        this.btnCustomersNav = new System.Windows.Forms.Button();
        this.pnlLogo = new System.Windows.Forms.Panel();
        this.lblLogo = new System.Windows.Forms.Label();
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblStatus = new System.Windows.Forms.Label();
        this.tabControl = new System.Windows.Forms.TabControl();
        this.tabPageCustomers = new System.Windows.Forms.TabPage();
        this.pnlCustomerActions = new System.Windows.Forms.Panel();
        this.btnAddCustomer = new System.Windows.Forms.Button();
        this.btnEditCustomer = new System.Windows.Forms.Button();
        this.btnDeleteCustomer = new System.Windows.Forms.Button();
        this.btnRefreshCustomers = new System.Windows.Forms.Button();
        this.dgvCustomers = new System.Windows.Forms.DataGridView();
        this.tabPageTenants = new System.Windows.Forms.TabPage();
        this.pnlTenantActions = new System.Windows.Forms.Panel();
        this.btnAddTenant = new System.Windows.Forms.Button();
        this.btnRefreshTenants = new System.Windows.Forms.Button();
        this.dgvTenants = new System.Windows.Forms.DataGridView();
        this.pnlSidebar.SuspendLayout();
        this.pnlLogo.SuspendLayout();
        this.pnlHeader.SuspendLayout();
        this.tabControl.SuspendLayout();
        this.tabPageCustomers.SuspendLayout();
        this.pnlCustomerActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
        this.tabPageTenants.SuspendLayout();
        this.pnlTenantActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvTenants)).BeginInit();
        this.SuspendLayout();
        // 
        // pnlSidebar
        // 
        this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
        this.pnlSidebar.Controls.Add(this.btnLogout);
        this.pnlSidebar.Controls.Add(this.btnTenantsNav);
        this.pnlSidebar.Controls.Add(this.btnCustomersNav);
        this.pnlSidebar.Controls.Add(this.pnlLogo);
        this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
        this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
        this.pnlSidebar.Name = "pnlSidebar";
        this.pnlSidebar.Size = new System.Drawing.Size(200, 600);
        this.pnlSidebar.TabIndex = 0;
        // 
        // btnLogout
        // 
        this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.btnLogout.FlatAppearance.BorderSize = 0;
        this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnLogout.ForeColor = System.Drawing.Color.White;
        this.btnLogout.Location = new System.Drawing.Point(0, 550);
        this.btnLogout.Name = "btnLogout";
        this.btnLogout.Size = new System.Drawing.Size(200, 50);
        this.btnLogout.TabIndex = 3;
        this.btnLogout.Text = "Logout";
        this.btnLogout.UseVisualStyleBackColor = true;
        this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
        // 
        // btnTenantsNav
        // 
        this.btnTenantsNav.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnTenantsNav.FlatAppearance.BorderSize = 0;
        this.btnTenantsNav.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTenantsNav.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnTenantsNav.ForeColor = System.Drawing.Color.White;
        this.btnTenantsNav.Location = new System.Drawing.Point(0, 130);
        this.btnTenantsNav.Name = "btnTenantsNav";
        this.btnTenantsNav.Size = new System.Drawing.Size(200, 50);
        this.btnTenantsNav.TabIndex = 2;
        this.btnTenantsNav.Text = "Tenants";
        this.btnTenantsNav.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnTenantsNav.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.btnTenantsNav.UseVisualStyleBackColor = true;
        this.btnTenantsNav.Click += new System.EventHandler((s, e) => { tabControl.SelectedTab = tabPageTenants; });
        // 
        // btnCustomersNav
        // 
        this.btnCustomersNav.Dock = System.Windows.Forms.DockStyle.Top;
        this.btnCustomersNav.FlatAppearance.BorderSize = 0;
        this.btnCustomersNav.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCustomersNav.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnCustomersNav.ForeColor = System.Drawing.Color.White;
        this.btnCustomersNav.Location = new System.Drawing.Point(0, 80);
        this.btnCustomersNav.Name = "btnCustomersNav";
        this.btnCustomersNav.Size = new System.Drawing.Size(200, 50);
        this.btnCustomersNav.TabIndex = 1;
        this.btnCustomersNav.Text = "Customers";
        this.btnCustomersNav.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnCustomersNav.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.btnCustomersNav.UseVisualStyleBackColor = true;
        this.btnCustomersNav.Click += new System.EventHandler((s, e) => { tabControl.SelectedTab = tabPageCustomers; });
        // 
        // pnlLogo
        // 
        this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
        this.pnlLogo.Controls.Add(this.lblLogo);
        this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlLogo.Location = new System.Drawing.Point(0, 0);
        this.pnlLogo.Name = "pnlLogo";
        this.pnlLogo.Size = new System.Drawing.Size(200, 80);
        this.pnlLogo.TabIndex = 0;
        // 
        // lblLogo
        // 
        this.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblLogo.ForeColor = System.Drawing.Color.White;
        this.lblLogo.Location = new System.Drawing.Point(0, 0);
        this.lblLogo.Name = "lblLogo";
        this.lblLogo.Size = new System.Drawing.Size(200, 80);
        this.lblLogo.TabIndex = 0;
        this.lblLogo.Text = "CRM SaaS";
        this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pnlHeader
        // 
        this.pnlHeader.BackColor = System.Drawing.Color.White;
        this.pnlHeader.Controls.Add(this.lblStatus);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(200, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(800, 60);
        this.pnlHeader.TabIndex = 1;
        // 
        // lblStatus
        // 
        this.lblStatus.Dock = System.Windows.Forms.DockStyle.Right;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblStatus.Location = new System.Drawing.Point(400, 0);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
        this.lblStatus.Size = new System.Drawing.Size(400, 60);
        this.lblStatus.TabIndex = 0;
        this.lblStatus.Text = "Status Info";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // tabControl
        // 
        this.tabControl.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
        this.tabControl.Controls.Add(this.tabPageCustomers);
        this.tabControl.Controls.Add(this.tabPageTenants);
        this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabControl.ItemSize = new System.Drawing.Size(0, 1);
        this.tabControl.Location = new System.Drawing.Point(200, 60);
        this.tabControl.Name = "tabControl";
        this.tabControl.SelectedIndex = 0;
        this.tabControl.Size = new System.Drawing.Size(800, 540);
        this.tabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
        this.tabControl.TabIndex = 2;
        // 
        // tabPageCustomers
        // 
        this.tabPageCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
        this.tabPageCustomers.Controls.Add(this.dgvCustomers);
        this.tabPageCustomers.Controls.Add(this.pnlCustomerActions);
        this.tabPageCustomers.Location = new System.Drawing.Point(4, 5);
        this.tabPageCustomers.Name = "tabPageCustomers";
        this.tabPageCustomers.Padding = new System.Windows.Forms.Padding(20);
        this.tabPageCustomers.Size = new System.Drawing.Size(792, 531);
        this.tabPageCustomers.TabIndex = 0;
        this.tabPageCustomers.Text = "Customers";
        // 
        // pnlCustomerActions
        // 
        this.pnlCustomerActions.Controls.Add(this.btnAddCustomer);
        this.pnlCustomerActions.Controls.Add(this.btnEditCustomer);
        this.pnlCustomerActions.Controls.Add(this.btnDeleteCustomer);
        this.pnlCustomerActions.Controls.Add(this.btnRefreshCustomers);
        this.pnlCustomerActions.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlCustomerActions.Location = new System.Drawing.Point(20, 20);
        this.pnlCustomerActions.Name = "pnlCustomerActions";
        this.pnlCustomerActions.Size = new System.Drawing.Size(752, 50);
        this.pnlCustomerActions.TabIndex = 0;
        // 
        // btnAddCustomer
        // 
        this.btnAddCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
        this.btnAddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnAddCustomer.ForeColor = System.Drawing.Color.White;
        this.btnAddCustomer.Location = new System.Drawing.Point(0, 0);
        this.btnAddCustomer.Name = "btnAddCustomer";
        this.btnAddCustomer.Size = new System.Drawing.Size(120, 35);
        this.btnAddCustomer.TabIndex = 0;
        this.btnAddCustomer.Text = "+ Add Customer";
        this.btnAddCustomer.UseVisualStyleBackColor = false;
        this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);
        // 
        // btnRefreshCustomers
        // 
        this.btnRefreshCustomers.Click += new System.EventHandler(this.btnRefreshCustomers_Click);
        // 
        // btnEditCustomer
        // 
        this.btnEditCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
        this.btnEditCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEditCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnEditCustomer.ForeColor = System.Drawing.Color.White;
        this.btnEditCustomer.Location = new System.Drawing.Point(130, 0);
        this.btnEditCustomer.Name = "btnEditCustomer";
        this.btnEditCustomer.Size = new System.Drawing.Size(100, 35);
        this.btnEditCustomer.TabIndex = 2;
        this.btnEditCustomer.Text = "Edit";
        this.btnEditCustomer.UseVisualStyleBackColor = false;
        this.btnEditCustomer.Click += new System.EventHandler(this.btnEditCustomer_Click);
        // 
        // btnDeleteCustomer
        // 
        this.btnDeleteCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
        this.btnDeleteCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDeleteCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnDeleteCustomer.ForeColor = System.Drawing.Color.White;
        this.btnDeleteCustomer.Location = new System.Drawing.Point(240, 0);
        this.btnDeleteCustomer.Name = "btnDeleteCustomer";
        this.btnDeleteCustomer.Size = new System.Drawing.Size(100, 35);
        this.btnDeleteCustomer.TabIndex = 3;
        this.btnDeleteCustomer.Text = "Delete";
        this.btnDeleteCustomer.UseVisualStyleBackColor = false;
        this.btnDeleteCustomer.Click += new System.EventHandler(this.btnDeleteCustomer_Click);
        // 
        // btnRefreshCustomers
        // 
        this.btnRefreshCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRefreshCustomers.Location = new System.Drawing.Point(350, 0);
        this.btnRefreshCustomers.Name = "btnRefreshCustomers";
        this.btnRefreshCustomers.Size = new System.Drawing.Size(80, 35);
        this.btnRefreshCustomers.TabIndex = 1;
        this.btnRefreshCustomers.Text = "Refresh";
        this.btnRefreshCustomers.UseVisualStyleBackColor = true;
        this.btnRefreshCustomers.Click += new System.EventHandler(this.btnRefreshCustomers_Click);
        // 
        // dgvCustomers
        // 
        this.dgvCustomers.AllowUserToAddRows = false;
        this.dgvCustomers.AllowUserToDeleteRows = false;
        this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvCustomers.BackgroundColor = System.Drawing.Color.White;
        this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this.dgvCustomers.DefaultCellStyle = dataGridViewCellStyle1;
        this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvCustomers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
        this.dgvCustomers.Location = new System.Drawing.Point(20, 70);
        this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvCustomers.Name = "dgvCustomers";
        this.dgvCustomers.ReadOnly = true;
        this.dgvCustomers.RowHeadersVisible = false;
        this.dgvCustomers.Size = new System.Drawing.Size(752, 441);
        this.dgvCustomers.TabIndex = 1;
        // 
        // tabPageTenants
        // 
        this.tabPageTenants.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
        this.tabPageTenants.Controls.Add(this.dgvTenants);
        this.tabPageTenants.Controls.Add(this.pnlTenantActions);
        this.tabPageTenants.Location = new System.Drawing.Point(4, 5);
        this.tabPageTenants.Name = "tabPageTenants";
        this.tabPageTenants.Padding = new System.Windows.Forms.Padding(20);
        this.tabPageTenants.Size = new System.Drawing.Size(792, 531);
        this.tabPageTenants.TabIndex = 1;
        this.tabPageTenants.Text = "Tenants";
        // 
        // pnlTenantActions
        // 
        this.pnlTenantActions.Controls.Add(this.btnAddTenant);
        this.pnlTenantActions.Controls.Add(this.btnRefreshTenants);
        this.pnlTenantActions.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTenantActions.Location = new System.Drawing.Point(20, 20);
        this.pnlTenantActions.Name = "pnlTenantActions";
        this.pnlTenantActions.Size = new System.Drawing.Size(752, 50);
        this.pnlTenantActions.TabIndex = 0;
        // 
        // btnAddTenant
        // 
        this.btnAddTenant.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
        this.btnAddTenant.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddTenant.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnAddTenant.ForeColor = System.Drawing.Color.White;
        this.btnAddTenant.Location = new System.Drawing.Point(0, 0);
        this.btnAddTenant.Name = "btnAddTenant";
        this.btnAddTenant.Size = new System.Drawing.Size(120, 35);
        this.btnAddTenant.TabIndex = 0;
        this.btnAddTenant.Text = "+ Add Tenant";
        this.btnAddTenant.UseVisualStyleBackColor = false;
        this.btnAddTenant.Click += new System.EventHandler(this.btnAddTenant_Click);
        // 
        // btnRefreshTenants
        // 
        this.btnRefreshTenants.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRefreshTenants.Location = new System.Drawing.Point(130, 0);
        this.btnRefreshTenants.Name = "btnRefreshTenants";
        this.btnRefreshTenants.Size = new System.Drawing.Size(80, 35);
        this.btnRefreshTenants.TabIndex = 1;
        this.btnRefreshTenants.Text = "Refresh";
        this.btnRefreshTenants.UseVisualStyleBackColor = true;
        this.btnRefreshTenants.Click += new System.EventHandler(this.btnRefreshTenants_Click);
        // 
        // dgvTenants
        // 
        this.dgvTenants.AllowUserToAddRows = false;
        this.dgvTenants.AllowUserToDeleteRows = false;
        this.dgvTenants.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvTenants.BackgroundColor = System.Drawing.Color.White;
        this.dgvTenants.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvTenants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this.dgvTenants.DefaultCellStyle = dataGridViewCellStyle2;
        this.dgvTenants.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvTenants.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
        this.dgvTenants.Location = new System.Drawing.Point(20, 70);
        this.dgvTenants.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvTenants.Name = "dgvTenants";
        this.dgvTenants.ReadOnly = true;
        this.dgvTenants.RowHeadersVisible = false;
        this.dgvTenants.Size = new System.Drawing.Size(752, 441);
        this.dgvTenants.TabIndex = 1;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
        this.ClientSize = new System.Drawing.Size(1200, 800);
        this.Controls.Add(this.tabControl);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.pnlSidebar);
        this.MinimumSize = new System.Drawing.Size(800, 500);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "CRM Dashboard";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.pnlSidebar.ResumeLayout(false);
        this.pnlLogo.ResumeLayout(false);
        this.pnlHeader.ResumeLayout(false);
        this.tabControl.ResumeLayout(false);
        this.tabPageCustomers.ResumeLayout(false);
        this.pnlCustomerActions.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
        this.tabPageTenants.ResumeLayout(false);
        this.pnlTenantActions.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvTenants)).EndInit();
        this.ResumeLayout(false);

    }

    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Panel pnlLogo;
    private System.Windows.Forms.Label lblLogo;
    private System.Windows.Forms.Button btnCustomersNav;
    private System.Windows.Forms.Button btnTenantsNav;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.TabControl tabControl;
    private System.Windows.Forms.TabPage tabPageCustomers;
    private System.Windows.Forms.TabPage tabPageTenants;
    private System.Windows.Forms.DataGridView dgvCustomers;
    private System.Windows.Forms.DataGridView dgvTenants;
    private System.Windows.Forms.Panel pnlCustomerActions;
    private System.Windows.Forms.Panel pnlTenantActions;
    private System.Windows.Forms.Button btnAddCustomer;
    private System.Windows.Forms.Button btnEditCustomer;
    private System.Windows.Forms.Button btnDeleteCustomer;
    private System.Windows.Forms.Button btnRefreshCustomers;
    private System.Windows.Forms.Button btnAddTenant;
    private System.Windows.Forms.Button btnRefreshTenants;
}
