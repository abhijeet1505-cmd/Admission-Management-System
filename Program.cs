using System;

class AdmissionStudent
{
    private int studentId;
    private string studentName;
    private double percentage;
    private string selectedCourse;
    private double totalFee;
    private double scholarship;
    private double finalFee;

    public AdmissionStudent(int id, string name, double marks, string course, double fee)
    {
        studentId = id;
        studentName = name;
        percentage = marks;
        selectedCourse = course;
        totalFee = fee;
    }

    public void CalculateScholarship()
    {
        if (percentage >= 90)
        {
            scholarship = 100;
        }
        else if (percentage >= 80)
        {
            scholarship = 50;
        }
        else if (percentage >= 70)
        {
            scholarship = 25;
        }
        else
        {
            scholarship = 0;
        }

        finalFee = totalFee - (totalFee * scholarship / 100);
    }

    public void DisplayInformation()
    {
        Console.WriteLine("\n=================================");
        Console.WriteLine("      ADMISSION DETAILS");
        Console.WriteLine("=================================");
        Console.WriteLine("Student ID        : " + studentId);
        Console.WriteLine("Student Name      : " + studentName);
        Console.WriteLine("Course Selected   : " + selectedCourse);
        Console.WriteLine("Percentage        : " + percentage + "%");
        Console.WriteLine("Course Fee        : " + totalFee);
        Console.WriteLine("Scholarship       : " + scholarship + "%");
        Console.WriteLine("Final Payable Fee : " + finalFee);
        Console.WriteLine("=================================");
    }
}

class AdmissionPortal
{
    static void Main(string[] args)
    {
        Console.Write("Enter Student ID : ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Student Name : ");
        string name = Console.ReadLine();

        Console.Write("Enter Percentage : ");
        double marks = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nChoose Your Course");
        Console.WriteLine("1. Computer Science Engineering (Fee: 500000)");
        Console.WriteLine("2. Data Science (Fee: 450000)");
        Console.WriteLine("3. Artificial Intelligence (Fee: 400000)");
        Console.Write("Enter Choice : ");

        int choice = Convert.ToInt32(Console.ReadLine());

        string courseName;
        double courseFee;

        switch (choice)
        {
            case 1:
                courseName = "Computer Science Engineering";
                courseFee = 500000;
                break;

            case 2:
                courseName = "Data Science";
                courseFee = 450000;
                break;

            case 3:
                courseName = "Artificial Intelligence";
                courseFee = 400000;
                break;

            default:
                Console.WriteLine("Invalid Course Selection!");
                return;
        }

        AdmissionStudent studentRecord = new AdmissionStudent(id, name, marks, courseName, courseFee);

        studentRecord.CalculateScholarship();
        studentRecord.DisplayInformation();
    }
}