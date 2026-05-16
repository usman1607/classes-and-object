namespace ClassesAndObject
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Score { get; set; }
        public string Subject { get; set; }
 
        public Student(string name, int age, double score, string subject)
        {
            Name = name;
            Age = age;
            Score = score;
            Subject = subject;
        }
 
        public Student()
        {
            
        }
         
 
        public string Introduction()
        {
            return $"Hello, my name is {Name}, I am {Age} years old and I scored {Score} in {Subject}.";
        }

        public void AddScore(double marks)
        {
            Score += marks;
        }
    }
}