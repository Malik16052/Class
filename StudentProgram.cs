namespace Using_Class;

internal class Pragram
{
    public static void Main(string[] arr)
    {

        Student person = new("Malik", "Atluxanov", 19, 95);
        Student person2 = new("Aydin", "Kerimli", 20, 87);
        Student person3 = new("Omer", "Babayev", 19, 67);

        Student[] student = [person, person2, person3];

    //foreach (Student student2 in student)
    //{
    //    Console.WriteLine($"{student2.Name} {student2.Surname} {student2.Age} {student2.Grade}");
    //}

    restart:
        Console.WriteLine("1. Create new Student\r\n2. ⁠Delete Student\r\n3. ⁠Print All Students\r\n4. ⁠Print fav Students (Grade-i 91 dən çox olan)\r\n0. Exit");

        string number = Console.ReadLine();

        Console.Clear();
        switch(number){
            case "1":

                student = NewMethod(student);

                break;

            case "2":

                PrintAllStudent(student);

                Console.WriteLine("enter the index:");
                int index = int.Parse(Console.ReadLine());

                if (index > student.Length)
                {
                    Console.WriteLine("Student not found");
                }

                for (int i = index - 1; i < student.Length; i++)
                {
                    student[i] = student[i + 1];
                }

                Array.Resize(ref student, student.Length - 1);
                Console.WriteLine("Student successfuly removed");
                break;

            case "3":

                PrintAllStudent(student);

                break;

            case "4":

                foreach (Student student2 in student)
                {
                    if(student2.Grade >= 91)
                    {
                        Console.WriteLine($"Fav telebeler: {student2.Name} {student2.Surname} {student2.Age}yas {student2.Grade}bal");
                    }
                }
                break;

            case "0":
                Console.WriteLine("SON");
                break;
            default:
                break;
        }
        goto restart;


    }

    private static void PrintAllStudent(Student[] student)
    {
        for (int i = 0; i < student.Length; i++)
        {

            Console.WriteLine($"{student[i].Name} {student[i].Surname} {student[i].Age} {student[i].Grade}");
        }
    }

    private static Student[] NewMethod(Student[] student)
    {
        Console.WriteLine("Enter the name: ");
        string name = Console.ReadLine();



    enterSurname:
        Console.WriteLine("Enter the surname: ");
        string surname = Console.ReadLine();

        if (surname.Length < 3)
        {
            Console.WriteLine("Duzgun daxil edin");
            goto enterSurname;
        }


    enterAge:
        Console.WriteLine("Enter age: ");
        int age;
        bool isAge = int.TryParse(Console.ReadLine(), out age);
        if (!isAge)
        {
            Console.WriteLine("age tipini duzgun verin");
        }
        if (age < 0)
        {
            Console.WriteLine("duzgun daxil edin");
            goto enterAge;
        }

    enterGrade:

        Console.WriteLine("Enter grade: ");
        int grade;
        bool isGrade = int.TryParse(Console.ReadLine(), out grade);
        if (!isGrade)
            Console.WriteLine("Grade deyerini duzgun tipde verin");

        if (grade < 0 || grade > 100)
        {
            Console.WriteLine("Duzgun daxil edin:");
            goto enterGrade;
        }

        Student newArray = new(name, surname, age, grade);
        Array.Resize(ref student, student.Length + 1);
        student[^1] = newArray;


        Console.WriteLine("New Student successfuly added");
        return student;
    }
}

