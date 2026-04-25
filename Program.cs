using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

const string FileName = "applications.json";

List<JobApplication> applications = LoadApplications();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("JobQuestTracker");
    Console.WriteLine("1. Add job application");
    Console.WriteLine("2. View applications");
    Console.WriteLine("3. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("Enter company name: ");
        string? company = Console.ReadLine();

        Console.Write("Enter job title: ");
        string? jobTitle = Console.ReadLine();

        Console.Write("Enter location or Remote: ");
        string? location = Console.ReadLine();

        Console.Write("Enter pay range or leave blank: ");
        string? payRange = Console.ReadLine();

        Console.Write("Enter notes or leave blank: ");
        string? notes = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(company) || string.IsNullOrWhiteSpace(jobTitle))
        {
            Console.WriteLine("Company and job title are required.");
        }
        else
        {
            JobApplication newApplication = new JobApplication
            {
                Id = applications.Count == 0 ? 1 : applications.Max(application => application.Id) + 1,
                Company = company.Trim(),
                JobTitle = jobTitle.Trim(),
                Location = string.IsNullOrWhiteSpace(location) ? "Unknown" : location.Trim(),
                PayRange = string.IsNullOrWhiteSpace(payRange) ? null : payRange.Trim(),
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
                Status = "Interested",
                DateAdded = DateTime.Now
            };

            applications.Add(newApplication);
            SaveApplications(applications);

            Console.WriteLine("Job application added and saved.");
        }
    }
    else if (choice == "2")
    {
        Console.WriteLine();
        Console.WriteLine("Job Applications:");

        if (applications.Count == 0)
        {
            Console.WriteLine("No job applications yet.");
        }
        else
        {
            foreach (JobApplication application in applications)
            {
                PrintApplication(application);
            }
        }
    }
    else if (choice == "3")
    {
        Console.WriteLine("Goodbye.");
        break;
    }
    else
    {
        Console.WriteLine("Invalid choice. Try again.");
    }
}

static List<JobApplication> LoadApplications()
{
    if (!File.Exists(FileName))
    {
        return new List<JobApplication>();
    }

    string json = File.ReadAllText(FileName);

    if (string.IsNullOrWhiteSpace(json))
    {
        return new List<JobApplication>();
    }

    List<JobApplication>? savedApplications = JsonSerializer.Deserialize<List<JobApplication>>(json);

    return savedApplications ?? new List<JobApplication>();
}

static void SaveApplications(List<JobApplication> applications)
{
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    string json = JsonSerializer.Serialize(applications, options);

    File.WriteAllText(FileName, json);
}

static void PrintApplication(JobApplication application)
{
    Console.WriteLine($"{application.Id}. [{application.Status}] {application.JobTitle} at {application.Company}");
    Console.WriteLine($"   Location: {application.Location}");

    if (!string.IsNullOrWhiteSpace(application.PayRange))
    {
        Console.WriteLine($"   Pay: {application.PayRange}");
    }

    if (!string.IsNullOrWhiteSpace(application.Notes))
    {
        Console.WriteLine($"   Notes: {application.Notes}");
    }

    Console.WriteLine($"   Added: {application.DateAdded}");
}

public class JobApplication
{
    public int Id { get; set; }

    public string Company { get; set; } = "";

    public string JobTitle { get; set; } = "";

    public string Location { get; set; } = "";

    public string? PayRange { get; set; }

    public string? Notes { get; set; }

    public string Status { get; set; } = "Interested";

    public DateTime DateAdded { get; set; } = DateTime.Now;
}