namespace CRMClient;

partial class AddEditTenantForm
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
        this.lblCompanyName = new System.Windows.Forms.Label();
        this.txtCompanyName = new System.Windows.Forms.TextBox();
        this.lblDomain = new System.Windows.Forms.Label();
        this.txtDomain = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblCompanyName
        // 
        this.lblCompanyName.AutoSize = true;
        this.lblCompanyName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblCompanyName.Location = new System.Drawing.Point(20, 20);
        this.lblCompanyName.Name = "lblCompanyName";
        this.lblCompanyName.Size = new System.Drawing.Size(97, 15);
        this.lblCompanyName.TabIndex = 0;
        this.lblCompanyName.Text = "Company Name:";
        // 
        // txtCompanyName
        // 
        this.txtCompanyName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtCompanyName.Location = new System.Drawing.Point(20, 40);
        this.txtCompanyName.Name = "txtCompanyName";
        this.txtCompanyName.Size = new System.Drawing.Size(260, 23);
        this.txtCompanyName.TabIndex = 1;
        // 
        // lblDomain
        // 
        this.lblDomain.AutoSize = true;
        this.lblDomain.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDomain.Location = new System.Drawing.Point(20, 80);
        this.lblDomain.Name = "lblDomain";
        this.lblDomain.Size = new System.Drawing.Size(52, 15);
        this.lblDomain.TabIndex = 2;
        this.lblDomain.Text = "Domain:";
        // 
        // txtDomain
        // 
        this.txtDomain.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtDomain.Location = new System.Drawing.Point(20, 100);
        this.txtDomain.Name = "txtDomain";
        this.txtDomain.Size = new System.Drawing.Size(260, 23);
        this.txtDomain.TabIndex = 3;
        // 
        // btnSave
        // 
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.Location = new System.Drawing.Point(124, 150);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(75, 30);
        this.btnSave.TabIndex = 4;
        this.btnSave.Text = "Save";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnCancel.Location = new System.Drawing.Point(205, 150);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(75, 30);
        this.btnCancel.TabIndex = 5;
        this.btnCancel.Text = "Cancel";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        // 
        // AddEditTenantForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(304, 201);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.txtDomain);
        this.Controls.Add(this.lblDomain);
        this.Controls.Add(this.txtCompanyName);
        this.Controls.Add(this.lblCompanyName);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "AddEditTenantForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Add/Edit Tenant";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblCompanyName;
    private System.Windows.Forms.TextBox txtCompanyName;
    private System.Windows.Forms.Label lblDomain;
    private System.Windows.Forms.TextBox txtDomain;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}
