using Exercise.Model;
using Exercise.Service;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Build hierarchy
var frank = new Employee { Department = "IT", Salary = 10000, Name = "Frank" };
var alice = new Employee { Department = "IT", Salary = 5000, Name = "Alice" };
var johnny = new Employee { Department = "IT", Salary = 3000, Name = "Johnny" };
var bob   = new Employee { Department = "IT", Salary = 7000, Name = "Bob" };
var carol = new Employee { Department = "HR", Salary = 4000, Name = "Carol" };
var dan   = new Employee { Department = "HR", Salary = 7000, Name = "Dan" };
var eve   = new Employee { Department = "HR", Salary = 5000, Name = "Eve" };

// Assign team members
alice.TeamMembers.Add(bob);       // Alice manages Bob
alice.TeamMembers.Add(johnny);    // Alice also manages Johnny
carol.TeamMembers.Add(dan);       // Carol manages Dan
carol.TeamMembers.Add(eve);       // Carol also manages Eve
frank.TeamMembers.Add(alice);     // Frank manages Alice 

var employees = new List<Employee> { alice, bob, carol, dan, eve, frank, johnny };
var service = new EmployeeService(employees);

// Question 1
app.MapGet("/api/employees/department-metrics", () =>
{
    return service.CalculateDepartmentSalaryMetrics();
});

// Question 2
app.MapGet("/api/employees/{name}/total-salary", (string name) =>
{
    var manager = employees.FirstOrDefault(e => e.Name == name);
    if (manager == null) return Results.NotFound();
    return Results.Ok(service.GetTotalSalary(manager));
});

// Question 3
app.MapGet("/api/employees/highest-hierarchy", () =>
{
    return Results.Ok(service.GetHighestHierarchyManagerName());
});

// Question 4
app.MapGet("/api/employees/top-department-head", () =>
{
    return Results.Ok(service.GetTopDepartmentHead());
});

app.Run();