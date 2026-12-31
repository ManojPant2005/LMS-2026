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