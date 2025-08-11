using MauiPeopleApp.Models;

namespace MauiPeopleApp.Services;

public class PersonService
{
    public async Task<List<Person>> GetPeopleAsync()
    {
        // Simulate async operation
        await Task.Delay(500);
        
        // Return mock data
        return new List<Person>
        {
            new Person
            {
                Id = 1,
                First_Name = "John",
                Last_Name = "Doe",
                Email = "john.doe@example.com",
                Avatar = "https://via.placeholder.com/150/512BD4/FFFFFF?text=JD"
            },
            new Person
            {
                Id = 2,
                First_Name = "Jane",
                Last_Name = "Smith",
                Email = "jane.smith@example.com",
                Avatar = "https://via.placeholder.com/150/512BD4/FFFFFF?text=JS"
            },
            new Person
            {
                Id = 3,
                First_Name = "Mike",
                Last_Name = "Johnson",
                Email = "mike.johnson@example.com",
                Avatar = "https://via.placeholder.com/150/512BD4/FFFFFF?text=MJ"
            },
            new Person
            {
                Id = 4,
                First_Name = "Sarah",
                Last_Name = "Williams",
                Email = "sarah.williams@example.com",
                Avatar = "https://via.placeholder.com/150/512BD4/FFFFFF?text=SW"
            },
            new Person
            {
                Id = 5,
                First_Name = "David",
                Last_Name = "Brown",
                Email = "david.brown@example.com",
                Avatar = "https://via.placeholder.com/150/512BD4/FFFFFF?text=DB"
            }
        };
    }
}