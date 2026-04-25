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
    Console.WriteLine("3. Update application status");
    Console.WriteLine("4. Search applications");
    Console.WriteLine("5. View follow-ups due");
    Console.WriteLine("6. Exit");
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

        Console.Write("Enter follow-up date (MM/DD/YYYY) or leave blank: ");
        string? followUpDateInput = Console.ReadLine();

        DateTime? followUpDate = ParseDate(followUpDateInput);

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
                FollowUpDate = followUpDate,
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
        Console.Write("Enter the application ID to update: ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int applicationId))
        {
            JobApplication? application = applications.Find(application => application.Id == applicationId);

            if (application is null)
            {
                Console.WriteLine("Application not found.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Current application:");
                PrintApplication(application);

                Console.WriteLine();
                Console.WriteLine("Choose a new status:");
                Console.WriteLine("1. Interested");
                Console.WriteLine("2. Applied");
                Console.WriteLine("3. Interview");
                Console.WriteLine("4. Offer");
                Console.WriteLine("5. Rejected");
                Console.WriteLine("6. Archived");
                Console.Write("Status choice: ");

                string? statusChoice = Console.ReadLine();
                string newStatus = GetStatusFromChoice(statusChoice);

                application.Status = newStatus;
                SaveApplications(applications);

                Console.WriteLine($"Status updated to {newStatus} and saved.");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid number.");
        }
    }
    else if (choice == "4")
    {
        Console.Write("Enter search keyword: ");
        string? keyword = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(keyword))
        {
            Console.WriteLine("Search keyword cannot be empty.");
        }
        else
        {
            List<JobApplication> results = applications
                .Where(application =>
                    application.Company.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    application.JobTitle.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    application.Location.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    application.Status.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrWhiteSpace(application.PayRange) &&
                     application.PayRange.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(application.Notes) &&
                     application.Notes.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            Console.WriteLine();
            Console.WriteLine("Search Results:");

            if (results.Count == 0)
            {
                Console.WriteLine("No matching applications found.");
            }
            else
            {
                foreach (JobApplication application in results)
                {
                    PrintApplication(application);
                }
            }
        }
    }
    else if (choice == "5")
    {
        List<JobApplication> dueApplications = applications
            .Where(application =>
                application.FollowUpDate.HasValue &&
                application.FollowUpDate.Value.Date <= DateTime.Today &&
                application.Status != "Rejected" &&
                application.Status != "Archived")
            .OrderBy(application => application.FollowUpDate)
            .ToList();

        Console.WriteLine();
        Console.WriteLine("Follow-ups Due:");

        if (dueApplications.Count == 0)
        {
            Console.WriteLine("No follow-ups are due right now.");
        }
        else
        {
            foreach (JobApplication application in dueApplications)
            {
                PrintApplication(application);
            }
        }
    }
    else if (choice == "6")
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

static DateTime? ParseDate(string? input)
{
    if (string.IsNullOrWhiteSpace(input))
    {
        return null;
    }

    if (DateTime.TryParse(input, out DateTime date))
    {
        return date;
    }

    Console.WriteLine("Invalid date. No follow-up date was saved.");
    return null;
}

static string GetStatusFromChoice(string? choice)
{
    if (choice == "1")
    {
        return "Interested";
    }

    if (choice == "2")
    {
        return "Applied";
    }

    if (choice == "3")
    {
        return "Interview";
    }

    if (choice == "4")
    {
        return "Offer";
    }

    if (choice == "5")
    {
        return "Rejected";
    }

    if (choice == "6")
    {
        return "Archived";
    }

    return "Interested";
}

static void PrintApplication(JobApplication application)
{
    Console.WriteLine($"{application.Id}. [{application.Status}] {application.JobTitle} at {application.Company}");
    Console.WriteLine($"   Location: {application.Location}");

    if (!string.IsNullOrWhiteSpace(application.PayRange))
    {
        Console.WriteLine($"   Pay: {application.PayRange}");
    }

    if (application.FollowUpDate.HasValue)
    {
        Console.WriteLine($"   Follow up: {application.FollowUpDate.Value.ToShortDateString()}");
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

    public DateTime? FollowUpDate { get; set; }

    public string? Notes { get; set; }

    public string Status { get; set; } = "Interested";

    public DateTime DateAdded { get; set; } = DateTime.Now;
}