// Suppose we have a list of employees salaries and want to find employee earning more then 40000 RS

List<int> salaries = new()
{
    25000, 35000, 45000, 55000, 65000
};
List<int> result = new();
foreach (var salary in salaries)
{
    if (salary > 40000)
    {
        result.Add(salary);
    }
}

foreach(int salary in result)
{
    Console.WriteLine(salary);
}

// We can achieve the same result using LINQ in a more concise way

List<int> salariesNew = new()
{
    25000,
    35000,
    45000,
    55000,
    65000
};

var resultNew = salariesNew.Where(salary => salary > 40000);

foreach (int salary in resultNew)
{
    Console.WriteLine(salary);
}