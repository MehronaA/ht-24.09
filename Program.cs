using System.Security.Cryptography;
using lesson23;

var students = new List<Student>()
{
    new Student()
    {
        Id = 1,
        FirstName = "Sohib",
        LastName = "Asoev",
        Age = 18,
        Gender = Gender.Male,
        Status = Status.Active,
        DateOfStart = new DateTime(2024, 9, 2),
        DateOfEnd = new DateTime(2028, 6, 30)
    },
    new Student()
    {
        Id = 2,
        FirstName = "Madina",
        LastName = "Rahimova",
        Age = 20,
        Gender = Gender.Female,
        Status = Status.Active,
        DateOfStart = new DateTime(2023, 9, 1),
        DateOfEnd = new DateTime(2027, 6, 30)
    },
    new Student()
    {
        Id = 3,
        FirstName = "Faridun",
        LastName = "Sharipov",
        Age = 22,
        Gender = Gender.Male,
        Status = Status.InActive,
        DateOfStart = new DateTime(2020, 9, 1),
        DateOfEnd = new DateTime(2024, 6, 30)
    },
    new Student()
    {
        Id = 4,
        FirstName = "Laylo",
        LastName = "Davlatova",
        Age = 19,
        Gender = Gender.Female,
        Status = Status.Active,
        DateOfStart = new DateTime(2024, 2, 15),
        DateOfEnd = new DateTime(2028, 2, 15)
    },
    new Student()
    {
        Id = 5,
        FirstName = "Amir",
        LastName = "Karimov",
        Age = 21,
        Gender = Gender.Male,
        Status = Status.InActive,
        DateOfStart = new DateTime(2019, 9, 1),
        DateOfEnd = new DateTime(2023, 6, 30)
    }
};

//Task1
//example1
/*var male = students.Where(st => st.Gender == Gender.Male).ToList();

foreach (var student in male)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//example 2
/*var male2 = (from student in students
             where student.Gender == Gender.Male
             select student).ToList();

foreach (var student in male2)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//Task2
//example1
/*var inActive = students.Where(st => st.Status == Status.InActive).ToList();

foreach (var student in inActive)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//example2
/*var inActive1 = (from student in students

             where student.Status == Status.InActive
             select student).ToList();

foreach (var student in inActive1)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/


//Task3
//example 1
/*var birthYear = students.Where(st => st.Age < 25).ToList();

foreach (var student in birthYear)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/
//example2
/*var birthYear1 = (from student in students
                  where student.Age < 25
                  select student).ToList();
foreach (var student in birthYear1)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//task4
//example1
/*var active = students.Where(st => st.Age > 20 && st.Status == Status.Active).ToList();
foreach (var student in active)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//example 2
/*var active1 = (from student in students
               where student.Age > 20 && student.Status == Status.Active
               select student).ToList();
foreach (var student in active)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//Task5
//example1
/*var age = students.Where(st => (st.DateOfStart.Year - (DateTime.Now.Year - st.Age)) == 16).ToList();

foreach (var student in age)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//example2
/*var age1 = (from student in students
            where student.DateOfStart.Year - (DateTime.Now.Year - student.Age) == 16
            select student).ToList();

foreach (var student in age1)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

// task6
//example1
/*var age = students.Where(st => st.Age - (DateTime.Now.Year - st.DateOfStart.Year) > 18).ToList();

foreach (var student in age)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//example2
/*var age1 = (from student in students
            where student.Age - (DateTime.Now.Year - student.DateOfStart.Year) > 18
            select student).ToList();

foreach (var student in age1)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/


//Task7
//example1
/*var firstLetter = students.Where(st => st.FirstName[0] == 'A' || st.FirstName[0] == 'I').ToList();
foreach (var student in firstLetter)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

/*var firstLetter1 = (from student in students
                    where student.FirstName[0] == 'A' || student.FirstName[0] == 'I'
                    select student).ToList();
foreach (var student in firstLetter1)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//task8
//example1
/*var check = students.Where(st => st.FirstName[0] == st.LastName[0]).ToList();
foreach (var student in check)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//example2
/*var check1 = (from student in students
              where student.FirstName[0] == student.LastName[0]
              select student).ToList();
foreach (var student in check1)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/


//Task9
//example1
/*var adult = students.Where(st => st.DateOfEnd.Year - (DateTime.Now.Year - st.Age) > 18).ToList();
foreach (var student in adult)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//example2
/*var adult1 = (from student in students
              where student.DateOfEnd.Year - (DateTime.Now.Year - student.Age) > 18
              select student).ToList();
foreach (var student in adult1)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//Task10
//example1
/*var male = students.Where(st => st.Gender == Gender.Male && st.Status == Status.Active && DateTime.Now.Year - st.DateOfStart.Year > 2 && st.Age < 16).ToList();
foreach (var student in male)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/

//example2
/*var male1 = (from student in students
             where student.Gender == Gender.Male && student.Status == Status.Active && DateTime.Now.Year - student.DateOfStart.Year > 2 && student.Age < 16
             select student).ToList();

foreach (var student in male1)
{
    Console.WriteLine($"{student.Id}\t{student.FirstName}\t{student.LastName}\t{student.Age}\t{student.Gender}\t{student.DateOfStart}\t{student.DateOfEnd}");
}*/






