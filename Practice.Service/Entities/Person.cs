using System.ComponentModel.DataAnnotations;

namespace Practice.Service;

/// <summary>
/// What is entity framework
/// Entity Framework (EF) is an open-source object-relational mapper (ORM) framework for ADO.NET. It enables developers to work with a database using .NET objects, eliminating the need for most of the data-access code that typically needs to be written.
/// </summary>
public class Person
{
    public int Id { get; set; }
    [Required]
    [MaxLength(200, ErrorMessage = "Name cannot exceed 200 characters.")]
    public string Name { get; set; }
    public int Age { get; set; }
    public List<Order> Orders{get;set;}
}

public class PersonDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

}
//Migration - Code first

//scaffolding-databse first
//ef scaffolding - what is this?
// EF Core scaffolding is a process that generates entity classes and a DbContext based on an existing database. This allows developers to work with the database using EF Core without manually creating the entity classes and DbContext.
