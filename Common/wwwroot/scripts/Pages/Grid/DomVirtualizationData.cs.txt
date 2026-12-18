using System.Collections.Generic;

namespace BlazorDemos.Pages.Grid
{
    public sealed class DomVirtualizationEmployee
    {
        public int EmployeeID { get; set; }
        public string Employees { get; set; } = string.Empty;
        public string Mail { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Trustworthiness { get; set; } = string.Empty;
        public int Rating { get; set; }
        public int Software { get; set; }
        public decimal CurrentSalary { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }

    public static class DomVirtualizationData
    {
        private const int RecordCount = 100000;

        private static readonly string[] FirstNames =
        {
            "Aarav", "Aditi", "Akash", "Ananya", "Arjun", "Celine", "Daniel", "Fatima",
            "Grace", "Ibrahim", "Isha", "James", "Kavin", "Liam", "Maya", "Meera",
            "Naveen", "Olivia", "Pranav", "Rhea", "Riya", "Sanjay", "Sneha", "Zara"
        };

        private static readonly string[] LastNames =
        {
            "Agarwal", "Baskaran", "Chandra", "Fernandez", "Gupta", "Iyer", "Joseph", "Khan",
            "Kumar", "Mehta", "Menon", "Nair", "Patel", "Rao", "Reddy", "Shah",
            "Sharma", "Singh", "Thomas", "Varma", "Williams", "Wright", "Yadav", "Zachariah"
        };

        private static readonly string[] Designations =
        {
            "Account Manager", "Business Analyst", "Data Analyst", "HR Specialist",
            "Operations Lead", "Project Manager", "Sales Representative", "Software Engineer",
            "Support Specialist", "UX Designer"
        };

        private static readonly string[] Locations =
        {
            "London, UK", "Seattle, USA", "Stockholm, Sweden", "Paris, France",
            "Toronto, Canada", "Buenos Aires, Argentina", "Vienna, Austria",
            "Berlin, Germany", "Mexico City, Mexico", "Singapore", "Sydney, Australia",
            "Bengaluru, India"
        };

        private static readonly string[] Addresses =
        {
            "18 King Street", "42 Market Avenue", "75 Riverside Walk", "9 Garden Lane",
            "126 Harbor Road", "31 Central Square", "54 Oak Street", "208 Park Avenue",
            "63 Station Road", "14 Bridge Street", "87 Lakeview Drive", "5 Commerce Street"
        };

        public static IReadOnlyList<DomVirtualizationEmployee> GetAllRecords()
        {
            var records = new List<DomVirtualizationEmployee>(RecordCount);

            for (int index = 0; index < RecordCount; index++)
            {
                int firstNameIndex = index % FirstNames.Length;
                int lastNameIndex = (index / FirstNames.Length) % LastNames.Length;
                int locationIndex = index % Locations.Length;
                int employeeId = 1000 + index;
                string firstName = FirstNames[firstNameIndex];
                string lastName = LastNames[lastNameIndex];

                records.Add(new DomVirtualizationEmployee
                {
                    EmployeeID = employeeId,
                    Employees = $"{firstName} {lastName}",
                    Mail = $"{char.ToLowerInvariant(firstName[0])}{firstName.Substring(1)}.{employeeId}@example.com",
                    Designation = Designations[(index * 7) % Designations.Length],
                    Status = index % 8 == 0 ? "Inactive" : "Active",
                    Trustworthiness = index % 5 == 0 ? "Needs Review" : index % 3 == 0 ? "Sufficient" : "High",
                    Rating = 2 + (index % 4),
                    Software = 20 + ((index * 37) % 81),
                    CurrentSalary = 45000 + ((index * 7919) % 145000),
                    Location = Locations[locationIndex],
                    Address = $"{Addresses[locationIndex]}, {Locations[locationIndex]}"
                });
            }

            return records;
        }
    }
}
