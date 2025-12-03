using System;
using System.Collections.Generic;
using System.Linq;

namespace CW_COMP1551
{
    // ============================================================
    // BASE CLASS: PERSON
    // Represents a general individual stored in the system.
    // Shared attributes and behaviours are centralised here to
    // avoid duplication in Teacher, Student, and AdminStaff.
    // ============================================================
    public abstract class Person
    {
        // Common attributes stored for every person
        public int PersonId { get; set; }
        public string FullName { get; set; }
        public int Telephone { get; set; }
        public string Email { get; set; }

        // Role is read-only for safety (set only by subclasses)
        public string Role { get; protected set; }

        // Constructor initialising shared fields
        protected Person(int personId, string fullName, int telephone, string email, string role)
        {
            PersonId = personId;
            FullName = fullName;
            Telephone = telephone;
            Email = email;
            Role = role;
        }

        // Returns one-line summary of the object
        public virtual string GetInfo()
        {
            return $"{PersonId} - {FullName} ({Role}) | Tel: {Telephone} | Email: {Email}";
        }

        // Displays full formatted information
        public virtual void DisplayInfo()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"ID       : {PersonId}");
            Console.WriteLine($"Name     : {FullName}");
            Console.WriteLine($"Role     : {Role}");
            Console.WriteLine($"Telephone: {Telephone}");
            Console.WriteLine($"Email    : {Email}");
        }

        // Allows user to edit the object's common data with validation
        public virtual void EditInfo()
        {
            Console.WriteLine($"Editing common details for {Role} (ID: {PersonId})");

            // Edit name
            Console.Write($"Full name ({FullName}): ");
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                FullName = input.Trim();

            // Edit telephone
            Console.Write($"Telephone ({Telephone}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                if (int.TryParse(input, out int newTel))
                    Telephone = newTel;
                else
                    Console.WriteLine("Invalid telephone. Keeping old value.");
            }

            // Edit email
            Console.Write($"Email ({Email}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                Email = input.Trim();
        }
    }

    // ============================================================
    // SUBCLASS: TEACHER
    // Adds subject information and salary unique to teachers.
    // ============================================================
    public class Teacher : Person
    {
        public decimal Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }

        public Teacher(
            int personId,
            string fullName,
            int telephone,
            string email,
            decimal salary,
            string subject1,
            string subject2)
            : base(personId, fullName, telephone, email, "Teacher")
        {
            Salary = salary;
            Subject1 = subject1;
            Subject2 = subject2;
        }

        // Displays teacher-specific data
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Salary   : {Salary:C}");
            Console.WriteLine($"Subject1 : {Subject1}");
            Console.WriteLine($"Subject2 : {Subject2}");
        }

        // Editing teacher-specific fields
        public override void EditInfo()
        {
            base.EditInfo();

            Console.Write($"Salary ({Salary}): ");
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                if (decimal.TryParse(input, out decimal newSalary))
                    Salary = newSalary;
                else
                    Console.WriteLine("Invalid salary. Keeping old value.");
            }

            Console.Write($"Subject 1 ({Subject1}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                Subject1 = input.Trim();

            Console.Write($"Subject 2 ({Subject2}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                Subject2 = input.Trim();
        }
    }

    // ============================================================
    // SUBCLASS: STUDENT
    // Contains 3 subjects unique to student records.
    // ============================================================
    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }

        public Student(
            int personId,
            string fullName,
            int telephone,
            string email,
            string subject1,
            string subject2,
            string subject3)
            : base(personId, fullName, telephone, email, "Student")
        {
            Subject1 = subject1;
            Subject2 = subject2;
            Subject3 = subject3;
        }

        // Display student info
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Subject1 : {Subject1}");
            Console.WriteLine($"Subject2 : {Subject2}");
            Console.WriteLine($"Subject3 : {Subject3}");
        }

        // Editing student-specific fields
        public override void EditInfo()
        {
            base.EditInfo();

            Console.Write($"Subject 1 ({Subject1}): ");
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                Subject1 = input.Trim();

            Console.Write($"Subject 2 ({Subject2}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                Subject2 = input.Trim();

            Console.Write($"Subject 3 ({Subject3}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                Subject3 = input.Trim();
        }
    }

    // ============================================================
    // SUBCLASS: ADMIN STAFF
    // Adds salary, employment type and weekly hours.
    // ============================================================
    public class AdminStaff : Person
    {
        public decimal Salary { get; set; }
        public string EmploymentType { get; set; }
        public int WeeklyHours { get; set; }

        public AdminStaff(
            int personId,
            string fullName,
            int telephone,
            string email,
            decimal salary,
            string employmentType,
            int weeklyHours)
            : base(personId, fullName, telephone, email, "AdminStaff")
        {
            Salary = salary;
            EmploymentType = employmentType;
            WeeklyHours = weeklyHours;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Salary         : {Salary:C}");
            Console.WriteLine($"EmploymentType : {EmploymentType}");
            Console.WriteLine($"Weekly Hours   : {WeeklyHours}");
        }

        public override void EditInfo()
        {
            base.EditInfo();

            Console.Write($"Salary ({Salary}): ");
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                if (decimal.TryParse(input, out decimal newSalary))
                    Salary = newSalary;
                else
                    Console.WriteLine("Invalid salary. Keeping old value.");
            }

            Console.Write($"Employment Type ({EmploymentType}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                EmploymentType = input.Trim();

            Console.Write($"Weekly Hours ({WeeklyHours}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                if (int.TryParse(input, out int hours))
                    WeeklyHours = hours;
                else
                    Console.WriteLine("Invalid hours. Keeping old value.");
            }
        }
    }

    // ============================================================
    // APPLICATION CONTROLLER
    // Handles menu, input, record management & data validation.
    // Uses List<Person> to store records in memory during runtime.
    // ============================================================
    public class Application
    {
        private readonly List<Person> persons = new List<Person>();

        // Main loop controlling program flow
        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                // Menu interface
                Console.WriteLine();
                Console.WriteLine("===== Desktop Information System =====");
                Console.WriteLine("1. Add New Record");
                Console.WriteLine("2. View All Records");
                Console.WriteLine("3. View Records by Role");
                Console.WriteLine("4. Edit Existing Record");
                Console.WriteLine("5. Delete Record");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option: ");

                int choice = ReadIntInRange(0, 5);
                Console.WriteLine();

                // Menu switch handling selected operation
                switch (choice)
                {
                    case 1: AddNewRecord(); break;
                    case 2: ViewAllRecords(); break;
                    case 3: ViewRecordsByRole(); break;
                    case 4: EditRecord(); break;
                    case 5: DeleteRecord(); break;
                    case 0: exit = true; break;
                }
            }

            Console.WriteLine("Exiting application. Goodbye.");
        }

        // ============================================================
        // ADD NEW RECORD
        // ============================================================
        private void AddNewRecord()
        {
            Console.WriteLine("Add New Record");
            Console.WriteLine("1. Teacher");
            Console.WriteLine("2. Student");
            Console.WriteLine("3. Admin Staff");
            Console.Write("Select role: ");

            int choice = ReadIntInRange(1, 3);

            // Collecting shared information
            int personId = ReadUniquePersonId();
            string fullName = ReadNonEmptyString("Full name: ");
            int telephone = ReadInt("Telephone (digits only): ");
            string email = ReadNonEmptyString("Email: ");

            // Creating subclass objects based on role
            switch (choice)
            {
                case 1:
                    decimal salaryT = ReadDecimal("Salary: ");
                    string t1 = ReadNonEmptyString("Subject 1: ");
                    string t2 = ReadNonEmptyString("Subject 2: ");
                    persons.Add(new Teacher(personId, fullName, telephone, email, salaryT, t1, t2));
                    break;

                case 2:
                    string s1 = ReadNonEmptyString("Subject 1: ");
                    string s2 = ReadNonEmptyString("Subject 2: ");
                    string s3 = ReadNonEmptyString("Subject 3: ");
                    persons.Add(new Student(personId, fullName, telephone, email, s1, s2, s3));
                    break;

                case 3:
                    decimal salaryA = ReadDecimal("Salary: ");
                    string empType = ReadNonEmptyString("Employment type: ");
                    int hours = ReadInt("Weekly hours: ");
                    persons.Add(new AdminStaff(personId, fullName, telephone, email, salaryA, empType, hours));
                    break;
            }

            Console.WriteLine("Record added successfully.");
        }

        // ============================================================
        // VIEW ALL RECORDS
        // ============================================================
        private void ViewAllRecords()
        {
            Console.WriteLine("View All Records");

            if (!persons.Any())
            {
                Console.WriteLine("No records available.");
                return;
            }

            foreach (var p in persons)
                p.DisplayInfo();
        }

        // ============================================================
        // VIEW RECORDS BY ROLE
        // ============================================================
        private void ViewRecordsByRole()
        {
            Console.WriteLine("View Records by Role");
            Console.WriteLine("1. Teacher");
            Console.WriteLine("2. Student");
            Console.WriteLine("3. Admin Staff");
            Console.Write("Select role: ");

            int choice = ReadIntInRange(1, 3);

            string role = choice switch
            {
                1 => "Teacher",
                2 => "Student",
                3 => "AdminStaff",
                _ => ""
            };

            var filtered = persons.Where(p => p.Role == role).ToList();

            if (!filtered.Any())
            {
                Console.WriteLine($"No records for {role}");
                return;
            }

            foreach (var p in filtered)
                p.DisplayInfo();
        }

        // ============================================================
        // EDIT RECORD
        // ============================================================
        private void EditRecord()
        {
            Console.WriteLine("Edit Existing Record");

            if (!persons.Any())
            {
                Console.WriteLine("No records available to edit.");
                return;
            }

            int id = ReadInt("Enter Person ID: ");
            var person = persons.FirstOrDefault(p => p.PersonId == id);

            if (person == null)
            {
                Console.WriteLine("No record found.");
                return;
            }

            person.DisplayInfo();
            Console.WriteLine("Enter new data (blank = keep old).");

            // Polymorphism: correct EditInfo() executes based on actual object type
            person.EditInfo();

            Console.WriteLine("Record updated successfully.");
        }

        // ============================================================
        // DELETE RECORD
        // ============================================================
        private void DeleteRecord()
        {
            Console.WriteLine("Delete Record");

            if (!persons.Any())
            {
                Console.WriteLine("No records to delete.");
                return;
            }

            int id = ReadInt("Enter Person ID: ");
            var person = persons.FirstOrDefault(p => p.PersonId == id);

            if (person == null)
            {
                Console.WriteLine("No record found.");
                return;
            }

            person.DisplayInfo();
            Console.Write("Confirm delete? (Y/N): ");

            string? confirm = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(confirm) &&
                confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                persons.Remove(person);
                Console.WriteLine("Record deleted.");
            }
            else
            {
                Console.WriteLine("Cancelled.");
            }
        }

        // ============================================================
        // HELPER FUNCTIONS: SAFE INPUT + VALIDATION
        // ============================================================

        private int ReadInt(string prompt)
        {
            // Loop until a valid integer is entered
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                    return value;

                Console.WriteLine("Invalid input. Try again.");
            }
        }

        private decimal ReadDecimal(string prompt)
        {
            // Loop until valid decimal is entered
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal value))
                    return value;

                Console.WriteLine("Invalid decimal. Try again.");
            }
        }

        private string ReadNonEmptyString(string prompt)
        {
            // Prevent blank values
            while (true)
            {
                Console.Write(prompt);
                string? s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s))
                    return s.Trim();

                Console.WriteLine("Value cannot be empty.");
            }
        }

        private int ReadIntInRange(int min, int max)
        {
            // Ensures menu selection stays in valid range
            while (true)
            {
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value) &&
                    value >= min && value <= max)
                    return value;

                Console.Write($"Enter a number between {min}-{max}: ");
            }
        }

        private int ReadUniquePersonId()
        {
            // Ensures ID uniqueness across all stored records
            while (true)
            {
                int id = ReadInt("Person ID: ");
                if (!persons.Any(p => p.PersonId == id))
                    return id;

                Console.WriteLine("ID already exists. Enter another.");
            }
        }
    }

    // ============================================================
    // PROGRAM ENTRY POINT
    // ============================================================
    class Program
    {
        static void Main()
        {
            Application app = new Application();
            app.Run();   // Start menu loop
        }
    }
}
