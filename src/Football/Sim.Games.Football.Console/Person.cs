namespace Football.Sim;

public class Person
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Height { get; set; }
    public int Weight { get; set; }
    public int Salary { get; set; } // Probably need more data
    public DateOnly Birthday { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
