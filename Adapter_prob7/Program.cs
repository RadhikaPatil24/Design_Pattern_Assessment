using Adapter_prob7;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Choose school format:");
        Console.WriteLine("1. School A (marks)");
        Console.WriteLine("2. School B (score)");

        int choice = Convert.ToInt32(Console.ReadLine());

        IMarksService marksService = null;

        switch (choice)
        {
            case 1:
                Console.Write("Enter marks: ");
                int marks = Convert.ToInt32(Console.ReadLine());
                marksService = new SchoolAMarks(marks);
                break;

            case 2:
                Console.Write("Enter score: ");
                int score = Convert.ToInt32(Console.ReadLine());
                SchoolBData schoolBData = new SchoolBData(score);
                marksService = new SchoolBMarksAdapter(schoolBData);
                break;

            default:
                Console.WriteLine("Invalid choice!");
                return;
        }

        // Common call
        marksService.DisplayMarks();
    }
}
