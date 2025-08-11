using System.Net.Http.Json;
using MauiPeopleApp.Models;

namespace MauiPeopleApp.Services;

public class PersonService
{
    private readonly HttpClient _httpClient;
    
    public PersonService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Person>> GetPeopleAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse>("https://reqres.in/api/users?page=1");
        return response?.Data ?? new List<Person>();
    }

    private sealed class ApiResponse
    {
        public List<Person> Data { get; set; } = new();
    }
}