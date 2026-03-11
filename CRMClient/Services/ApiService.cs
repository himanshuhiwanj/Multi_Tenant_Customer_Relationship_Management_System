using System.Net.Http.Headers;
using System.Text;
using CRMClient.Models;
using Newtonsoft.Json;

namespace CRMClient.Services;

public static class ApiService
{
    private static readonly HttpClient _httpClient = new HttpClient();
    private static string _baseUrl = "http://localhost:5274/api";
    public static string? Token { get; private set; }
    public static string? CurrentUserName { get; private set; }
    public static string? CurrentUserRole { get; private set; }

    static ApiService()
    {
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public static async Task<bool> LoginAsync(string email, string password)
    {
        var loginRequest = new LoginRequest(email, password);
        var content = new StringContent(JsonConvert.SerializeObject(loginRequest), Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"{_baseUrl}/auth/login", content);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadAsStringAsync();
            var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(result);
            if (loginResponse != null)
            {
                Token = loginResponse.Token;
                CurrentUserName = loginResponse.Name;
                CurrentUserRole = loginResponse.Role;
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                return true;
            }
        }
        return false;
    }

    public static async Task<bool> RegisterAsync(string name, string email, string password, int tenantId, string role)
    {
        var registerRequest = new RegisterRequest(name, email, password, tenantId, role);
        var content = new StringContent(JsonConvert.SerializeObject(registerRequest), Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"{_baseUrl}/auth/register", content);
        return response.IsSuccessStatusCode;
    }

    public static async Task<List<Customer>> GetCustomersAsync()
    {
        var response = await _httpClient.GetAsync($"{_baseUrl}/customers");
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Customer>>(content) ?? new List<Customer>();
        }
        return new List<Customer>();
    }

    public static async Task<bool> CreateCustomerAsync(CreateCustomerRequest request)
    {
        var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{_baseUrl}/customers", content);
        return response.IsSuccessStatusCode;
    }

    public static async Task<bool> UpdateCustomerAsync(int id, UpdateCustomerRequest request)
    {
        var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"{_baseUrl}/customers/{id}", content);
        return response.IsSuccessStatusCode;
    }

    public static async Task<bool> DeleteCustomerAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"{_baseUrl}/customers/{id}");
        return response.IsSuccessStatusCode;
    }
    
    public static async Task<List<Tenant>> GetTenantsAsync()
    {
        var response = await _httpClient.GetAsync($"{_baseUrl}/tenants");
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Tenant>>(content) ?? new List<Tenant>();
        }
        return new List<Tenant>();
    }

    public static async Task<bool> CreateTenantAsync(CreateTenantRequest request)
    {
        var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{_baseUrl}/tenants", content);
        return response.IsSuccessStatusCode;
    }

    public static void Logout()
    {
        Token = null;
        CurrentUserName = null;
        CurrentUserRole = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
}
