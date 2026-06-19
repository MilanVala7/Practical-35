namespace Practical_35.ConsoleUI.Menus;

/// <summary>
/// Drives the console UI. Renders the menu, reads user input, and delegates to <see cref="IStudentService"/>.
/// </summary>
public class MainMenu(IStudentService studentService)
{
    /// <summary>Starts the main menu loop and runs until the user chooses to exit.</summary>
    public void Run()
    {
        while (true)
        {
            TryClear();
            Console.WriteLine("=== Student Management System ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. View Student by ID");
            Console.WriteLine("4. Update Grade");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect an option: ");

            var input = Console.ReadLine()?.Trim();

            switch (input)
            {
                case "1": AddStudent(); break;
                case "2": ShowAll(); break;
                case "3": ViewById(); break;
                case "4": UpdateGrade(); break;
                case "5": DeleteStudent(); break;
                case "0": Console.WriteLine("Goodbye!"); return;
                default: ShowError("Invalid option. Press any key to try again."); break;
            }

            Console.WriteLine("\nPress any key to continue...");
            try { Console.ReadKey(); } catch (InvalidOperationException) { }
        }
    }

    private void AddStudent()
    {
        TryClear();
        Console.WriteLine("=== Add Student ===");

        var name = Prompt("Name: ");
        var email = Prompt("Email: ");

        if (!TryReadDate("Enrollment Date (yyyy-MM-dd): ", out var enrollmentDate)) return;
        if (!TryReadGrade("Grade (A/B/C/D/F): ", out var grade)) return;

        try
        {
            studentService.Add(new CreateStudentDto
            {
                Name = name,
                Email = email,
                EnrollmentDate = enrollmentDate,
                Grade = grade
            });
            Console.WriteLine("\nStudent added successfully.");
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void ShowAll()
    {
        TryClear();
        Console.WriteLine("=== All Students ===\n");

        var students = studentService.GetAll();
        if (students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        foreach (var s in students)
            PrintStudent(s);
    }

    private void ViewById()
    {
        TryClear();
        Console.WriteLine("=== View Student ===");

        if (!TryReadInt("Student ID: ", out var id)) return;

        var student = studentService.GetById(id);
        if (student is null)
            ShowError($"No student found with ID {id}.");
        else
            PrintStudent(student);
    }

    private void UpdateGrade()
    {
        TryClear();
        Console.WriteLine("=== Update Grade ===");

        if (!TryReadInt("Student ID: ", out var id)) return;
        if (!TryReadGrade("New Grade (A/B/C/D/F): ", out var grade)) return;

        try
        {
            studentService.UpdateGrade(new UpdateGradeDto { Id = id, Grade = grade });
            Console.WriteLine("\nGrade updated successfully.");
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void DeleteStudent()
    {
        TryClear();
        Console.WriteLine("=== Delete Student ===");

        if (!TryReadInt("Student ID: ", out var id)) return;

        try
        {
            studentService.Delete(id);
            Console.WriteLine("\nStudent deleted successfully.");
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private static void PrintStudent(StudentDto s)
    {
        Console.WriteLine($"ID: {s.Id} | Name: {s.Name} | Email: {s.Email} | Enrolled: {s.EnrollmentDate:yyyy-MM-dd} | Grade: {s.Grade}");
    }

    private static void TryClear() { try { Console.Clear(); } catch (IOException) { } }

    private static string Prompt(string label)
    {
        Console.Write(label);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static bool TryReadInt(string label, out int value)
    {
        Console.Write(label);
        if (int.TryParse(Console.ReadLine(), out value)) return true;
        ShowError("Invalid number entered.");
        return false;
    }

    private static bool TryReadDate(string label, out DateTime value)
    {
        Console.Write(label);
        if (DateTime.TryParse(Console.ReadLine(), out value)) return true;
        ShowError("Invalid date. Use format yyyy-MM-dd.");
        return false;
    }

    private static bool TryReadGrade(string label, out Grade value)
    {
        Console.Write(label);
        if (Enum.TryParse<Grade>(Console.ReadLine()?.Trim(), ignoreCase: true, out value)) return true;
        ShowError("Invalid grade. Must be A, B, C, D, or F.");
        return false;
    }

    private static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n{message}");
        Console.ResetColor();
    }
}
