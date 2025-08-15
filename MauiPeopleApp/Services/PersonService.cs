using MauiPeopleApp.Models;
using System.Net.Http.Json;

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
        var response = await _httpClient.GetFromJsonAsync<ApiResponse>("users");
        return response?.Data ?? new List<Person>();
    }

    private class ApiResponse
    {
        public List<Person> Data { get; set; }
    }
}