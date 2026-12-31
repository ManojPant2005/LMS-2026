using System;

var employees = new List<Employee>
{
    new Employee(1, "Rahul", "IT", 45000),
    new Employee(2, "Amit", "HR", 35000),
    new Employee(3, "Priya", "IT", 60000),
    new Employee(4, "Neha", "Finance", 50000),
    new Employee(5, "Vikas", "HR", 30000),
    new Employee(6, "Sneha", "IT", 75000)
};
//find all employees whose salary is greater than 40000

var highSalaryEmployees = employees.Where(e => e.Salary > 40000).ToList();

foreach (var employee in highSalaryEmployees)
{
    Console.WriteLine($"{employee.Name} - {employee.Salary}");
}

var itEmployees = employees.Where(e => e.Department == "IT").ToList();

foreach (var employee in itEmployees)
{
    Console.WriteLine($"{employee.Name} - {employee.Department}");
}

var emp = employees.Select(e => e.Name).ToList();
foreach (var name in emp)
{
    Console.WriteLine(name);
}

var employeesWithHighSalary = employees.OrderByDescending
(e => e.Salary).ToList();

foreach (var employee in employeesWithHighSalary)
{
    Console.WriteLine($"{employee.Name} - {employee.Salary}");
}

// find the employee with the highest salary
var highestSalaryEmployee = employees.OrderByDescending(e => e.Salary).FirstOrDefault();
if (highestSalaryEmployee != null)
{
    Console.WriteLine($"{highestSalaryEmployee.Name} - {highestSalaryEmployee.Salary}");
}
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public decimal Salary { get; set; }

    public Employee(int id, string name, string department, decimal salary)
    {
        Id = id;
        Name = name;
        Department = department;
        Salary = salary;
    }
}

