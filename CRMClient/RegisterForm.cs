using CRMClient.Services;

namespace CRMClient;

public partial class RegisterForm : Form
{
    public RegisterForm()
    {
        InitializeComponent();
        txtName.Text = "";
        txtEmail.Text = "";
        txtPassword.Text = "";
        txtTenantId.Text = "";
        cmbRole.SelectedIndex = 1; // Default to Employee
    }

    private async void btnRegister_Click(object sender, EventArgs e)
    {
        string name = txtName.Text;
        string email = txtEmail.Text;
        string password = txtPassword.Text;
        string role = cmbRole.SelectedItem?.ToString() ?? "Employee";

        if (!int.TryParse(txtTenantId.Text, out int tenantId))
        {
            MessageBox.Show("Please enter a valid Tenant ID.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Please fill in all fields.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnRegister.Enabled = false;
        var success = await ApiService.RegisterAsync(name, email, password, tenantId, role);
        btnRegister.Enabled = true;

        if (success)
        {
            MessageBox.Show("Registration successful! You can now login.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
        else
        {
            MessageBox.Show("Registration failed. Please check your details.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void lblLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        this.Close(); // Since RegisterForm is typically shown as Dialog or and LoginForm is already under it/shuts down.
                      // Wait, in LoginForm.cs:
                      // var registerForm = new RegisterForm();
                      // registerForm.ShowDialog();
                      // So closing RegisterForm will return control to LoginForm.
    }
}
