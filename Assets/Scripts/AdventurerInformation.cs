using UnityEngine;

public class AdventurerInformation
{
    private string firstName;
    private string lastName;
    private int age;
    private string rank;
    private string dateOfBirth;
    private string dateOfRegistration;

    public AdventurerInformation() { }

    public AdventurerInformation(string firstName, string lastName, int age, string rank, string dateOfBirth, string dateOfRegistration)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.age = age;
        this.rank = rank;
        this.dateOfBirth = dateOfBirth;
        this.dateOfRegistration = dateOfRegistration;
    }

    public string FirstName { get { return firstName; } }
    public string LastName { get { return lastName; } }
    public int Age { get { return age; } }
    public string Rank { get { return rank; } }
    public string DateOfBirth { get { return dateOfBirth; } }
    public string DateOfRegistration { get { return dateOfRegistration; } }
    
    public override string ToString()
    {
        return $"Name: {firstName} {lastName} | Age: {age}, Rank: {rank} | Date Of Birth: {dateOfBirth} | Registration Date: {dateOfRegistration}";
    }
}
