namespace Practice.Service;

public partial class Order
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
}
//Migration - Code first

//scaffolding-databse first
//ef scaffolding - what is this?
// EF Core scaffolding is a process that generates entity classes and a DbContext based on an existing database. This allows developers to work with the database using EF Core without manually creating the entity classes and DbContext.
