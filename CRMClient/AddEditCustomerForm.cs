using CRMClient.Models;

namespace CRMClient;

public partial class AddEditCustomerForm : Form
{
    public CreateCustomerRequest? CustomerRequest { get; private set; }

    public AddEditCustomerForm(string title = "Add Customer", Customer? existing = null)
    {
        InitializeComponent();
        this.Text = title;
        if (existing != null)
        {
            txtName.Text = existing.Name;
            txtEmail.Text = existing.Email;
            txtPhone.Text = existing.Phone;
            txtAddress.Text = existing.Address;
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            MessageBox.Show("Name and Email are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CustomerRequest = new CreateCustomerRequest(
            txtName.Text,
            txtEmail.Text,
            txtPhone.Text,
            txtAddress.Text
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
