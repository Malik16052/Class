namespace Using_Class;
class Student
{

    public string Name;
    public string Surname;
    public int Age;
    public int Grade;

    public Student(string name, string surname, int age, int grade)
    {
        Name = name;
        if (surname.Length >= 3)
            Surname = surname;
        if (grade > 0 && grade < 100)
            Grade = grade;
        else Console.WriteLine("Grade deyeri duz deyildir");
        if(age < 0)
            Console.WriteLine("age menfidir");
        else
            Age = age;

    }
}
