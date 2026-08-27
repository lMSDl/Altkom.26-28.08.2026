namespace Models.Relations
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; }

        public Registration? Registration { get; set; }
        public Owner? Owner { get; set; }
        public ICollection<Driver> Drivers { get; set; }
    }
}
