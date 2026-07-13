using System.Collections.Generic;
using System.Linq;
using Exercise.Model;
using Exercise.Service;
using Xunit;

namespace Exercise.Tests.Service
{
    public class EmployeeServiceTest
    {
        private List<Employee> BuildSampleEmployees()
        {
            var frank = new Employee { Department = "IT", Salary = 10000, Name = "Frank" };
            var alice = new Employee { Department = "IT", Salary = 5000, Name = "Alice" };
            var bob   = new Employee { Department = "IT", Salary = 7000, Name = "Bob" };
            var johnny = new Employee { Department = "IT", Salary = 3000, Name = "Johnny" };
            var carol = new Employee { Department = "HR", Salary = 4000, Name = "Carol" };
            var dan   = new Employee { Department = "HR", Salary = 7000, Name = "Dan" };
            var eve   = new Employee { Department = "HR", Salary = 5000, Name = "Eve" };

            // Build hierarchy
            alice.TeamMembers.Add(bob);
            alice.TeamMembers.Add(johnny);
            carol.TeamMembers.Add(dan);
            carol.TeamMembers.Add(eve);
            frank.TeamMembers.Add(alice);

            return [alice, bob, carol, dan, eve, frank, johnny];
        }

        [Fact]
        public void _01_CalculateDepartmentSalaryMetrics_ReturnsStatistics()
        {
            var employees = BuildSampleEmployees();
            var service = new EmployeeService(employees);

            var result = service.CalculateDepartmentSalaryMetrics();

            Assert.NotNull(result);
        }

        [Fact]
        public void _02_GetTotalSalary_ReturnsSumOfManagerAndReports()
        {
            var employees = BuildSampleEmployees();
            var service = new EmployeeService(employees);

            var frank = employees.First(e => e.Name == "Frank");
            var total = service.GetTotalSalary(frank);

            Assert.True(total > frank.Salary);
        }

        [Fact]
        public void _03_GetHighestHierarchyManagerName_ReturnsManagerWithMostReports()
        {
            var employees = BuildSampleEmployees();
            var service = new EmployeeService(employees);

            var result = service.GetHighestHierarchyManagerName();
            
            Assert.Equal("Frank", result);
        }


        [Fact]
        public void _04_GetTopDepartmentHead_ReturnsEmployee()
        {
            var employees = BuildSampleEmployees();
            var service = new EmployeeService(employees);

            var result = service.GetTopDepartmentHead();

            Assert.NotNull(result);
            Assert.IsType<Employee>(result);
        }
    }
}
