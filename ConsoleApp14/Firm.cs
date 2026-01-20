namespace ConsoleApp14
{
    public class Firm
    {
        public string Name { get; set; }
        public DateOnly FoundationDate { get; set; }
        public string BusinessProfile { get; set; }
        public string DirectorFullName { get; set; }
        public int EmployeesCount { get; set; }
        public string Address { get; set; }
        public Firm(string name, DateOnly foundationDate, string businessProfile, string directorFullName, int employeesCount, string address)
        {
            Name = name;
            FoundationDate = foundationDate;
            BusinessProfile = businessProfile;
            DirectorFullName = directorFullName;
            EmployeesCount = employeesCount;
            Address = address;
        }
        public override string ToString()
        {
            return $"{Name}, {BusinessProfile}, {EmployeesCount} employees, {Address}, Director: {DirectorFullName}, Founded: {FoundationDate}";
        }
    }
}