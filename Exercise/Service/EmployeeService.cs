using Exercise.Model;

namespace Exercise.Service
{
    public class EmployeeService
    {
        private readonly List<Employee> _employees;

        public EmployeeService(List<Employee> employees)
        {
            _employees = employees;
        }

        /// <summary>
        /// Question 1: Retrieve salary statistics per department
        /// Requirements:
        /// - Return average, minimum, and maximum salary for each department
        /// - Also return the second-highest average salary across departments
        /// - Handle edge cases (empty list, single department)
        /// </summary>
        /// <returns>Department salary statistics object.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public object CalculateDepartmentSalaryMetrics()
        {
            // TODO
            throw new NotImplementedException();
        }

        /// <summary>
        /// Question 2: Calculate total salary for a manager and all team members
        /// Requirements:
        /// - Given a manager, compute the sum of their salary plus all direct and indirect team members
        /// - Handle edge cases (null manager, no team members)
        /// </summary>
        /// <param name="manager">The manager whose hierarchy to evaluate.</param>
        /// <returns>Total salary as a decimal.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public decimal GetTotalSalary(Employee manager)
        {
            // TODO
            throw new NotImplementedException();
        }

        /// <summary>
        /// Question 3: Determine the manager with the highest hierarchy
        /// Requirements:
        /// - For each manager, calculate the total number of direct and indirect team members
        /// - Return the name of the manager with the largest hierarchy
        /// - Handle edge cases (no employees, ties between managers)
        /// </summary>
        /// <returns>The name of the manager with the largest hierarchy.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string GetHighestHierarchyManagerName()
        {
            // TODO
            throw new NotImplementedException();
        }
    }
}