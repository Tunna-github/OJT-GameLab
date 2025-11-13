using UnityEngine;
using Newtonsoft.Json;
using System.Collections.Generic;

public class RNGAdventurerID : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<string> firstNameList = new List<string>();
    private List<string> lastNameList = new List<string>();

    private List<AdventurerInformation> adventurerList = new List<AdventurerInformation>();

    void Awake()
    {
        Debug.Log("Testing");
        ReadJson();

    }

    private void Start() {
        //for (int i = 0; i < 10; i++) {

        //    string firstName = GenerateFirstName();
        //    string lastName = GenerateLastName();
        //    int age = GenerateAge();
        //    string rank = GenerateRank();
        //    System.DateTime dateOfBirth = GenerateDateOfBirth(age);
        //    string dateOfBirthStr = dateOfBirth.ToString("yyyy-MM-dd");
        //    string dateOfRegistration = GenerateDateOfRegistration(dateOfBirth);
        //    Debug.Log($"Generated Adventurer Name: {firstName} {lastName} | Age: {age} | Rank: {rank} | Date Of Birth: {dateOfBirthStr} | Data Of Registration: {dateOfRegistration}");
        //}
        for (int i = 0; i < 10; i++) 
        {
            CreateAdventurer();
        }

        foreach (AdventurerInformation adventurer in adventurerList) 
        {
            Debug.Log(adventurer.ToString());
        }

    }

    private void ReadJson()
    {
        TextAsset jsonFileFirst = Resources.Load<TextAsset>("Data/Adventurer First Name");
        var dataFirst = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(jsonFileFirst.text);
        firstNameList = dataFirst["firstNames"];

        TextAsset jsonFileLast = Resources.Load<TextAsset>("Data/Adventurer Last Name");
        var dataLast = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(jsonFileLast.text);
        lastNameList = dataLast["lastNames"];

    }

    private void CreateAdventurer()
    {
        AdventurerInformation adventurer = RNGAdventurer();
        adventurerList.Add(adventurer);
    }

    private AdventurerInformation RNGAdventurer()
    {
        string firstName = GenerateFirstName();
        string lastName = GenerateLastName();
        int age = GenerateAge();
        string rank = GenerateRank();

        System.DateTime dateOfBirth = GenerateDateOfBirth(age);
        string dateOfBirthStr = dateOfBirth.ToString("yyyy-MM-dd");

        string dateOfRegistration = GenerateDateOfRegistration(dateOfBirth);
        AdventurerInformation adventurer = new AdventurerInformation(
            firstName,
            lastName,
            age,
            rank,
            dateOfBirthStr,
            dateOfRegistration
        );

        return adventurer;
    }

    private string GenerateFirstName()
    {
        int randomIndex = Random.Range(0, firstNameList.Count);
        return firstNameList[randomIndex];
    }

    private string GenerateLastName()
    {
        int randomIndex = Random.Range(0, lastNameList.Count);
        return lastNameList[randomIndex];
    }

    private int GenerateAge()
    {
        int randomAge = Random.Range(18, 41);
        return randomAge;
    }

    private string GenerateRank()
    {
        int randomNumber = Random.Range(1, 101);
        switch (randomNumber) {
            case int n when (n >= 90):
                return "S";
            case int n when (n >= 70):
                return "A";
            case int n when (n >= 50):
                return "B";
            case int n when (n >= 25):
                return "C";
            case int n when (n >= 1):
                return "D";
            default:
                return "D";
        }
    }

    private System.DateTime GenerateDateOfBirth(int age)
    {
        System.DateTime currentDate = new System.DateTime(1900, 12, 01);
        int currentYear = currentDate.Year;
        int currentMonth = currentDate.Month;
        int currentDay = currentDate.Day;

        System.DateTime youngestPossibleDate = currentDate.AddYears(-age);
        System.DateTime oldestPossibleDate = currentDate.AddYears(-(age + 1)).AddDays(1);

        //Debug.Log("Current Date: " + currentDate.ToString("yyyy-MM-dd"));
        //Debug.Log("Youngest Possible Date: " + youngestPossibleDate.ToString("yyyy-MM-dd"));
        //Debug.Log("Oldest Possible Date: " + oldestPossibleDate.ToString("yyyy-MM-dd"));

        System.DateTime dateOfBirth = RandomDate(oldestPossibleDate, youngestPossibleDate);

        //Debug.Log("Generating random date of birth for age " + age);
        //Debug.Log("Date Of Birth:" + dateOfBirth.ToString("yyyy-MM-dd"));

        return dateOfBirth;
    }

    private string GenerateDateOfRegistration(System.DateTime dateOfBirth)
    {
        System.DateTime startDate = dateOfBirth.AddYears(16);
        System.DateTime endDate = new System.DateTime(1900, 12, 01);

        System.DateTime dateOfRegistration = RandomDate(startDate, endDate);

        return dateOfRegistration.ToString("yyyy-MM-dd");
    }

    private System.DateTime RandomDate(System.DateTime start, System.DateTime end)
    {
        int range = (end - start).Days;
        return start.AddDays(Random.Range(0, range+1));
    }
}
