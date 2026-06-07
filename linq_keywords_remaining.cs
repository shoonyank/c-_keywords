using System;
using System.Linq;

var students = new[]
{
    new { Id=1, Name="Ayush", DeptId=1 },
    new { Id=2, Name="Rahul", DeptId=2 },
    new { Id=3, Name="Priya", DeptId=1 }
};

var departments = new[]
{
    new { Id=1, DepartmentName="CS" },
    new { Id=2, DepartmentName="IT" }
};

var result =
    from s in students
    let upperName = s.Name.ToUpper()
    join d in departments
    on s.DeptId equals d.Id
    orderby upperName ascending
    select new
    {
        upperName,
        d.DepartmentName
    };

foreach(var item in result)
{
    Console.WriteLine(
        $"{item.upperName} - {item.DepartmentName}");
}