namespace MyMvcApp.Models
{
    public static class StudentRepostitory
    {
        public static List<Student> Students { get; set; } = new List<Student>
        {
            new Student
            {
                Id = 1,
                StudentName = "Shah",
                Email = "shah@gmail.com",
                Address = "Ahmedabad"
            },
            new Student
            {
                Id = 2,
                StudentName = "Patel",
                Email = "Patel@gmail.com",
                Address = "Mumbai"
            }
        };
    }
}
