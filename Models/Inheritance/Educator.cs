namespace Models.Inheritance
{
    public class Educator : Employee
    {
        public float Salary { get; set; } = 0.0f;
        public string Specialization { get; set; } = string.Empty;
    }
}
