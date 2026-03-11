using CRMClient.Services;

namespace CRMClient;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        txtEmail.Text = "";
        txtPassword.Text = "";
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text;
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Please enter email and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnLogin.Enabled = false;
        var success = await ApiService.LoginAsync(email, password);
        btnLogin.Enabled = true;

        if (success)
        {
            var mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }
        else
        {
            MessageBox.Show("Invalid email or password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void lblRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        var registerForm = new RegisterForm();
        registerForm.ShowDialog();
    }
}
