
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using MauiPeopleApp.Models;

namespace MauiPeopleApp.Services;

public class PersonService
{
    private readonly HttpClient _httpClient;

    public PersonService()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("https://reqres.in/") };
    }

    public async Task<List<Person>> GetPeopleAsync()
    {
        try
        {
            var resp = await _httpClient.GetFromJsonAsync<ApiResponse>("api/users?api_key=reqres-free-v1");
            return resp?.Data ?? new List<Person>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("GetPeopleAsync error: " + ex);
            throw;
        }
    }

    private class ApiResponse
    {
        [JsonPropertyName("data")]
        public List<Person> Data { get; set; }
    }
}