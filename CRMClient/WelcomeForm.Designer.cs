namespace CRMClient;

partial class WelcomeForm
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
        this.pnlContent = new System.Windows.Forms.Panel();
        this.picSlide = new System.Windows.Forms.PictureBox();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblDescription = new System.Windows.Forms.Label();
        this.btnNext = new System.Windows.Forms.Button();
        this.btnBack = new System.Windows.Forms.Button();
        this.lblDots = new System.Windows.Forms.Label();
        this.pnlContent.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picSlide)).BeginInit();
        this.SuspendLayout();
        // 
        // pnlContent
        // 
        this.pnlContent.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.pnlContent.Controls.Add(this.picSlide);
        this.pnlContent.Controls.Add(this.lblTitle);
        this.pnlContent.Controls.Add(this.lblDescription);
        this.pnlContent.Controls.Add(this.btnNext);
        this.pnlContent.Controls.Add(this.btnBack);
        this.pnlContent.Controls.Add(this.lblDots);
        this.pnlContent.Location = new System.Drawing.Point(100, 25);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Size = new System.Drawing.Size(600, 750);
        this.pnlContent.TabIndex = 6;
        // 
        // picSlide
        // 
        this.picSlide.Location = new System.Drawing.Point(100, 50);
        this.picSlide.Name = "picSlide";
        this.picSlide.Size = new System.Drawing.Size(400, 400);
        this.picSlide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picSlide.TabIndex = 0;
        this.picSlide.TabStop = false;
        // 
        // lblTitle
        // 
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
        this.lblTitle.Location = new System.Drawing.Point(50, 470);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(500, 45);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Slide Title";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblDescription
        // 
        this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDescription.ForeColor = System.Drawing.Color.Gray;
        this.lblDescription.Location = new System.Drawing.Point(100, 520);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Size = new System.Drawing.Size(400, 80);
        this.lblDescription.TabIndex = 2;
        this.lblDescription.Text = "Description content.";
        this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnNext
        // 
        this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
        this.btnNext.FlatAppearance.BorderSize = 0;
        this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnNext.ForeColor = System.Drawing.Color.White;
        this.btnNext.Location = new System.Drawing.Point(450, 680);
        this.btnNext.Name = "btnNext";
        this.btnNext.Size = new System.Drawing.Size(120, 40);
        this.btnNext.TabIndex = 3;
        this.btnNext.Text = "Next →";
        this.btnNext.UseVisualStyleBackColor = false;
        this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
        // 
        // btnBack
        // 
        this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnBack.ForeColor = System.Drawing.Color.Gray;
        this.btnBack.Location = new System.Drawing.Point(30, 680);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(120, 40);
        this.btnBack.TabIndex = 4;
        this.btnBack.Text = "← Back";
        this.btnBack.UseVisualStyleBackColor = true;
        this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
        // 
        // lblDots
        // 
        this.lblDots.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDots.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
        this.lblDots.Location = new System.Drawing.Point(150, 680);
        this.lblDots.Name = "lblDots";
        this.lblDots.Size = new System.Drawing.Size(300, 40);
        this.lblDots.TabIndex = 5;
        this.lblDots.Text = "○ ○ ●";
        this.lblDots.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // WelcomeForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(800, 800);
        this.Controls.Add(this.pnlContent);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.Name = "WelcomeForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Welcome to CRM SaaS";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.pnlContent.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picSlide)).EndInit();
        this.ResumeLayout(false);

    }

    private System.Windows.Forms.Panel pnlContent;
    private System.Windows.Forms.PictureBox picSlide;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblDescription;
    private System.Windows.Forms.Button btnNext;
    private System.Windows.Forms.Button btnBack;
    private System.Windows.Forms.Label lblDots;
}
