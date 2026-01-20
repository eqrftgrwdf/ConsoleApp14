namespace ConsoleApp14
{
    public static class Realization
    {
        public static void Task1()
        {
            Firm[] firms =
            {
                new Firm("White Food LTD", DateOnly.Parse("2020-01-10"), "Food", "John White", 150, "London"),
                new Firm("Black Marketing", DateOnly.Parse("2019-05-20"), "Marketing", "Anna Black", 80, "Berlin"),
                new Firm("IT Solutions", DateOnly.Parse("2022-03-01"), "IT", "Mark Brown", 250, "London"),
                new Firm("Food & IT Group", DateOnly.Parse("2023-09-15"), "IT", "James White", 120, "Paris"),
                new Firm("Marketing Pro", DateOnly.Parse("2018-11-30"), "Marketing", "Kate Green", 310, "London")
            };

            Console.WriteLine("All firms:");
            foreach (var firm in firms) Console.WriteLine(firm);

            Console.WriteLine("\nName contains Food:");
            foreach (var firm in firms.Where(f => f.Name.Contains("Food"))) Console.WriteLine(firm);
            
            Console.WriteLine("\nMarketing firms:");
            foreach (var firm in firms.Where(f => f.BusinessProfile == "Marketing")) Console.WriteLine(firm);

            Console.WriteLine("\nMarketing or IT:");
            foreach (var firm in firms.Where(f =>f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT")) Console.WriteLine(firm);

            Console.WriteLine("\nEmployees > 100:");
            foreach (var firm in firms.Where(f => f.EmployeesCount > 100)) Console.WriteLine(firm);

            Console.WriteLine("\nEmployees 100–300:");
            foreach (var firm in firms.Where(f => f.EmployeesCount >= 100 && f.EmployeesCount <= 300)) Console.WriteLine(firm);

            Console.WriteLine("\nLocated in London:");
            foreach (var firm in firms.Where(f => f.Address.Contains("London"))) Console.WriteLine(firm);

            Console.WriteLine("\nDirector surname White:");
            foreach (var firm in firms.Where(f => f.DirectorFullName.Contains("White"))) Console.WriteLine(firm);

            Console.WriteLine("\nFounded more than 2 years ago:");
            foreach (var firm in firms.Where(f => f.FoundationDate < DateOnly.FromDateTime(DateTime.Now.AddYears(-2)))) Console.WriteLine(firm);

            Console.WriteLine("\nFounded exactly 123 days ago:");
            foreach (var firm in firms.Where(f => DateOnly.FromDateTime(DateTime.Now).DayNumber - f.FoundationDate.DayNumber == 123)) Console.WriteLine(firm);

            Console.WriteLine("\nDirector Black and name contains White:");
            foreach (var firm in firms.Where(f => f.DirectorFullName.Contains("Black") && f.Name.Contains("White"))) Console.WriteLine(firm);
        }
        public static void Task2()
        {
            Phone[] phones = new[]
            {
                new Phone("Galaxy S21", "Samsung", 799.34, DateOnly.Parse("2021-01-29")),
                new Phone("iPhone 12", "Apple", 699.74, DateOnly.Parse("2020-10-23")),
                new Phone("Pixel 5", "Google", 499.12, DateOnly.Parse("2020-10-15")),
                new Phone("Moto G Power", "Motorola", 199.72, DateOnly.Parse("2021-01-14")),
                new Phone("Nokia 3310", "Nokia", 59.11, DateOnly.Parse("2000-09-01")),
                new Phone("Galaxy A52", "Samsung", 349.19, DateOnly.Parse("2021-03-17")),
                new Phone("iPhone 14", "Apple", 999.02, DateOnly.Parse("2022-09-16"))
            };

            int totalCount = phones.Count();
            Console.WriteLine($"\nCount phones: {totalCount}");

            int countOver100 = phones.Count(p => p.Price > 100);
            Console.WriteLine($"\nPhones with price > 100: {countOver100}");

            int count400to700 = phones.Count(p => p.Price >= 400 && p.Price <= 700);
            Console.WriteLine($"\nPhones with price from 400 to 700: {count400to700}");

            string targetProducer = "Samsung";
            int countByProducer = phones.Count(p => p.Producer == targetProducer);
            Console.WriteLine($"\nPhones from {targetProducer}: {countByProducer}");

            Console.WriteLine();

            Phone minPricePhone = phones.MinBy(p => p.Price)!;
            Console.WriteLine($"\nMin price phone: {minPricePhone}");

            Phone maxPricePhone = phones.MaxBy(p => p.Price)!;
            Console.WriteLine($"\nMax price phone: {maxPricePhone}");

            Console.WriteLine();

            Phone oldestPhone = phones.MinBy(p => p.ReleaseDate)!;
            Console.WriteLine($"\nOldest phone: {oldestPhone}");

            Phone newestPhone = phones.MaxBy(p => p.ReleaseDate)!;
            Console.WriteLine($"\nNewest phone: {newestPhone}");

            double avgPrice = phones.Average(p => p.Price);
            Console.WriteLine($"\nAverage price: {avgPrice}");
        }
    }
}