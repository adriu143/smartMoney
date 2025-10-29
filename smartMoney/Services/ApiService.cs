using smartMoney.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace smartMoney.Services
{
   public class ApiService
    {
        private readonly HttpClient _http;
        public ApiService()
        {
            _http = new HttpClient { BaseAddress = new Uri("https://localhost:7163/api") };


        }

        private void AddAuth()
        {
            var token = Preferences.Get("jwt_token", null);
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<(bool ok, string token, string nombre)> LoginAsync(string email, string password)
        {
            var resp = await _http.PostAsJsonAsync("api/auth/login", new { Email = email, Password = password });
            if (!resp.IsSuccessStatusCode) return (false, null, null);
            var obj = await resp.Content.ReadFromJsonAsync<JsonElement>();
            var token = obj.GetProperty("token").GetString();
            var nombre = obj.TryGetProperty("nombre", out var n) ? n.GetString() : null;
            return (true, token, nombre);
        }

        public async Task<bool> RegisterAsync(string email, string password, string nombre)
        {
            var resp = await _http.PostAsJsonAsync("api/auth/register", new { Email = email, Password = password, Nombre = nombre });
            return resp.IsSuccessStatusCode;
        }

        public async Task<List<Transaction>> GetTransactionsAsync()
        {
            AddAuth();
            return await _http.GetFromJsonAsync<List<Transaction>>("api/transactions");
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction tx)
        {
            AddAuth();
            var resp = await _http.PostAsJsonAsync("api/transactions", tx);
            return await resp.Content.ReadFromJsonAsync<Transaction>();
        }

        public async Task<bool> DeleteTransactionAsync(int id)
        {
            AddAuth();
            var resp = await _http.DeleteAsync($"api/transactions/{id}");
            return resp.IsSuccessStatusCode;
        }

        public async Task<Presupuesto> GetCurrentPresupuestoAsync()
        {
            AddAuth();
            return await _http.GetFromJsonAsync<Presupuesto>("api/presupuesto/current");
        }

        public async Task<Presupuesto> SetPresupuestoAsync(Presupuesto presupuesto)
        {
            AddAuth();
            var resp = await _http.PostAsJsonAsync("api/presupuesto", presupuesto);
            return await resp.Content.ReadFromJsonAsync<Presupuesto>();
        }
    }
}

