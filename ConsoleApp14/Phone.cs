namespace ConsoleApp14
{
    public class Phone
    {
        public string Name { get; set; }
        public string Producer { get; set; }
        public double Price { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public Phone(string name, string producer, double price, DateOnly releaseDate)
        {
            Name = name;
            Producer = producer;
            Price = price;
            ReleaseDate = releaseDate;
        }
        public override string ToString()
        {
            return $"{Name} by {Producer}, {Price}, released {ReleaseDate:yyyy-MM-dd}";
        }
    }
}