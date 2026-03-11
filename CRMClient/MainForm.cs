using CRMClient.Services;
using CRMClient.Models;

namespace CRMClient;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        this.Text = $"CRM Dashboard - {ApiService.CurrentUserName} ({ApiService.CurrentUserRole})";
        lblStatus.Text = $"Logged in as: {ApiService.CurrentUserName} | Role: {ApiService.CurrentUserRole}";

        if (ApiService.CurrentUserRole != "Admin")
        {
            tabControl.TabPages.Remove(tabPageTenants);
        }
    }

    private async void MainForm_Load(object sender, EventArgs e)
    {
        await LoadCustomers();
        if (ApiService.CurrentUserRole == "Admin")
        {
            await LoadTenants();
        }
    }

    private async Task LoadCustomers()
    {
        var customers = await ApiService.GetCustomersAsync();
        dgvCustomers.DataSource = customers;
    }

    private async Task LoadTenants()
    {
        var tenants = await ApiService.GetTenantsAsync();
        dgvTenants.DataSource = tenants;
    }

    private async void btnRefreshCustomers_Click(object sender, EventArgs e) => await LoadCustomers();
    private async void btnRefreshTenants_Click(object sender, EventArgs e) => await LoadTenants();

    private async void btnEditCustomer_Click(object sender, EventArgs e)
    {
        if (dgvCustomers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a customer to edit.", "Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var customer = (Customer)dgvCustomers.SelectedRows[0].DataBoundItem;
        var form = new AddEditCustomerForm("Edit Customer", customer);
        if (form.ShowDialog() == DialogResult.OK && form.CustomerRequest != null)
        {
            var updateRequest = new UpdateCustomerRequest(
                form.CustomerRequest.Name,
                form.CustomerRequest.Email,
                form.CustomerRequest.Phone,
                form.CustomerRequest.Address
            );
            bool success = await ApiService.UpdateCustomerAsync(customer.Id, updateRequest);
            if (success)
            {
                await LoadCustomers();
            }
            else
            {
                MessageBox.Show("Failed to update customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private async void btnDeleteCustomer_Click(object sender, EventArgs e)
    {
        if (dgvCustomers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a customer to delete.", "Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var customer = (Customer)dgvCustomers.SelectedRows[0].DataBoundItem;
        var result = MessageBox.Show($"Are you sure you want to delete customer '{customer.Name}'?", "Confirm Delete", 
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            bool success = await ApiService.DeleteCustomerAsync(customer.Id);
            if (success)
            {
                await LoadCustomers();
            }
            else
            {
                MessageBox.Show("Failed to delete customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        ApiService.Logout();
        var loginForm = new LoginForm();
        loginForm.Show();
        this.Close();
    }

    private async void btnAddCustomer_Click(object sender, EventArgs e)
    {
        var form = new AddEditCustomerForm("Add New Customer");
        if (form.ShowDialog() == DialogResult.OK && form.CustomerRequest != null)
        {
            var success = await ApiService.CreateCustomerAsync(form.CustomerRequest);
            if (success) await LoadCustomers();
            else MessageBox.Show("Failed to add customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnAddTenant_Click(object sender, EventArgs e)
    {
        var form = new AddEditTenantForm("Add New Tenant");
        if (form.ShowDialog() == DialogResult.OK && form.TenantRequest != null)
        {
            var success = await ApiService.CreateTenantAsync(form.TenantRequest);
            if (success) await LoadTenants();
            else MessageBox.Show("Failed to add tenant.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
