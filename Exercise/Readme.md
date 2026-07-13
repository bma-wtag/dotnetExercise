## Employee API – Interview Exercise  

You will implement methods in EmployeeService and expose them via API endpoints.
Unit tests are provided but are deliberately loose — they allow both junior and senior candidates to pass, while revealing differences in design maturity.

---

### Question 1 – Department Salary Statistics

Endpoint: `GET /api/employees/department-metrics`  
Requirements:

- Return average, minimum, and maximum salary per department.
- Return the second‑highest average salary across departments.
- Handle edge cases (empty list, single department). 

---

### Question 2 – Total Salary for Manager and Reports

Endpoint: `GET /api/employees/{name}/total-salary` 
Requirements:

- Given a manager, compute salary and all direct and indirect team members.
- Handle edge cases (null manager, no team members).

---

### Question 3 – Highest Hierarchy Manager

Endpoint: `GET /api/employees/highest-hierarchy`  
Requirements:

- For each manager, calculate the total number of direct and indirect reports.

- Return the manager with the largest hierarchy.

- Handle edge cases (no employees, ties).

---

### Question 4 – Top Department Head (Debugging Exercise)

Endpoint: `GET /api/employees/top-department-head`  
Requirements:

- Review the method and identify logical issues.
- Suggest corrections to make it robust.
---