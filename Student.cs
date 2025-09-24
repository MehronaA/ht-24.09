using System;

namespace lesson23;



public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public Gender Gender { get; set; }
    public Status Status { get; set; }
    public DateTime DateOfStart { get; set; }
    public DateTime DateOfEnd { get; set; }
    

}


public enum Gender
{
    Male = 1,
    Female
}

public enum Status
{
    Active = 1,
    InActive
}
