namespace Exercise.Model;

public record Employee
{
    public required string Department { get; init; }
    public decimal Salary { get; init; }
    public required string Name { get; init; }
    public List<Employee> TeamMembers { get; init; } = new();
}