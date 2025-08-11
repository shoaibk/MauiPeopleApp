namespace MauiPeopleApp.Models;

public class Person
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string First_Name { get; set; }
    public required string Last_Name { get; set; }
    public required string Avatar { get; set; }

    public string FullName => $"{First_Name} {Last_Name}";
}