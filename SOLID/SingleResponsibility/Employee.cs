public class Employee
{
    public string Name { get; set; }
    public int Id { get; set; }
    public string Position { get; set; }

    public Employee(string name, int id, string position)
    {
        Name = name;
        Id = id;
        Position = position;
    }

    public int CalculateSalary()
    {
        // Logic to calculate salary based on position and other factors
        // This is just a placeholder implementation
        return 50000;
    }
// This voilates the Single Responsibility Principle because the Employee class is responsible for both employee data and database operations. To adhere to the principle, we should separate the database operations into a different class, such as EmployeeRepository.
    // public void SaveToDatabase()
    // {
    //     // Logic to save employee data to the database
    //     // This is just a placeholder implementation
    // }
}

public class EmployeeRepository
{
    public void SaveToDatabase(Employee employee)
    {
        // Logic to save employee data to the database
        // This is just a placeholder implementation
    }
}