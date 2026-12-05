
using StudentManagementSystem;

StudentRepository repository = new StudentRepository();

while (true)
{
    Console.Clear();

    Console.WriteLine("==================================");
    Console.WriteLine("     STUDENT MANAGEMENT SYSTEM");
    Console.WriteLine("==================================");

    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View All Students");
    Console.WriteLine("3. Search Student");
    Console.WriteLine("4. Update Student");
    Console.WriteLine("5. Delete Student");
    Console.WriteLine("0. Exit");

    Console.WriteLine("----------------------------------");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":

            Console.WriteLine("\n--- ADD STUDENT ---");

            Student newStudent = new Student();

            Console.Write("Student Number: ");
            newStudent.StudentNumber = Console.ReadLine() ?? "";

            Console.Write("First Name: ");
            newStudent.FirstName = Console.ReadLine() ?? "";

            Console.Write("Last Name: ");
            newStudent.LastName = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            newStudent.Email = Console.ReadLine() ?? "";

            Console.Write("Course: ");
            newStudent.Course = Console.ReadLine() ?? "";

            Console.Write("Year of Study: ");

            if (!int.TryParse(Console.ReadLine(), out int year) ||
                year < 1 || year > 6)
            {
                Console.WriteLine("Invalid year of study.");
                Console.ReadLine();
                break;
            }

            newStudent.YearOfStudy = year;

            try
            {
                repository.AddStudent(newStudent);
                Console.WriteLine("\nStudent added successfully!");
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                Console.WriteLine("Could not add student: " + ex.Message);
            }

            Console.ReadLine();
            break;

        case "2":

            Console.WriteLine("\n--- ALL STUDENTS ---");

            var students = repository.GetStudents();

            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
            }

            foreach (var student in students)
            {
                Console.WriteLine("--------------------------");
                Console.WriteLine("ID: " + student.Id);
                Console.WriteLine("Student Number: " + student.StudentNumber);
                Console.WriteLine("Name: " + student.FirstName + " " + student.LastName);
                Console.WriteLine("Email: " + student.Email);
                Console.WriteLine("Course: " + student.Course);
                Console.WriteLine("Year: " + student.YearOfStudy);
            }

            Console.ReadLine();
            break;

        case "3":

            Console.WriteLine("\n--- SEARCH STUDENT ---");

            Console.Write("Enter student ID: ");

            if (!int.TryParse(Console.ReadLine(), out int searchId))
            {
                Console.WriteLine("Invalid ID.");
                Console.ReadLine();
                break;
            }

            var foundStudent = repository.SearchStudent(searchId);

            if (foundStudent != null)
            {
                Console.WriteLine("Student Found!");
                Console.WriteLine("Name: " + foundStudent.FirstName + " " + foundStudent.LastName);
                Console.WriteLine("Student Number: " + foundStudent.StudentNumber);
                Console.WriteLine("Course: " + foundStudent.Course);
            }
            else
            {
                Console.WriteLine("Student not found.");
            }

            Console.ReadLine();
            break;

        case "4":

            Console.WriteLine("\n--- UPDATE STUDENT ---");

            Console.Write("Enter student ID: ");

            if (!int.TryParse(Console.ReadLine(), out int updateId))
            {
                Console.WriteLine("Invalid ID.");
                Console.ReadLine();
                break;
            }

            var studentToUpdate = repository.SearchStudent(updateId);

            if (studentToUpdate == null)
            {
                Console.WriteLine("Student not found.");
                Console.ReadLine();
                break;
            }

            Console.Write("New Student Number: ");
            studentToUpdate.StudentNumber = Console.ReadLine() ?? "";

            Console.Write("New First Name: ");
            studentToUpdate.FirstName = Console.ReadLine() ?? "";

            Console.Write("New Last Name: ");
            studentToUpdate.LastName = Console.ReadLine() ?? "";

            Console.Write("New Email: ");
            studentToUpdate.Email = Console.ReadLine() ?? "";

            Console.Write("New Course: ");
            studentToUpdate.Course = Console.ReadLine() ?? "";

            Console.Write("New Year of Study: ");

            if (!int.TryParse(Console.ReadLine(), out int newYear) ||
                newYear < 1 || newYear > 6)
            {
                Console.WriteLine("Invalid year.");
                Console.ReadLine();
                break;
            }

            studentToUpdate.YearOfStudy = newYear;

            try
            {
                repository.UpdateStudent(studentToUpdate);
                Console.WriteLine("Student updated successfully!");
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                Console.WriteLine("Could not update student: " + ex.Message);
            }

            Console.ReadLine();
            break;

        case "5":

            Console.WriteLine("\n--- DELETE STUDENT ---");

            Console.Write("Enter student ID: ");

            if (!int.TryParse(Console.ReadLine(), out int deleteId))
            {
                Console.WriteLine("Invalid ID.");
                Console.ReadLine();
                break;
            }

            var studentToDelete = repository.SearchStudent(deleteId);

            if (studentToDelete == null)
            {
                Console.WriteLine("Student not found.");
            }
            else
            {
                Console.Write("Are you sure? (y/n): ");

                if (Console.ReadLine()?.ToLower() == "y")
                {
                    repository.DeleteStudent(deleteId);
                    Console.WriteLine("Student deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Deletion cancelled.");
                }
            }

            Console.ReadLine();
            break;

        case "0":

            Console.WriteLine("Thank you for using the system!");
            return;

        default:

            Console.WriteLine("Invalid option.");
            Console.ReadLine();
            break;
    }
}