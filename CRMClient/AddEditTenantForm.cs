using CRMClient.Models;

namespace CRMClient;

public partial class AddEditTenantForm : Form
{
    public CreateTenantRequest? TenantRequest { get; private set; }

    public AddEditTenantForm(string title = "Add Tenant", Tenant? existing = null)
    {
        InitializeComponent();
        this.Text = title;
        if (existing != null)
        {
            txtCompanyName.Text = existing.CompanyName;
            txtDomain.Text = existing.Domain;
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCompanyName.Text) || string.IsNullOrWhiteSpace(txtDomain.Text))
        {
            MessageBox.Show("Company Name and Domain are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        TenantRequest = new CreateTenantRequest(
            txtCompanyName.Text,
            txtDomain.Text
        );
        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }
}
