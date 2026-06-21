using Mini_ORM_styleFakeDatabaseMapper.Models;

namespace Mini_ORM_styleFakeDatabaseMapper
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintInsert();
        }
        static void PrintInsert()
        {
            Employee emp = new Employee { Id = 1, FirstName = "Larry", LastName = "Brooke" };

            string insertStatement = FakeRepository<Employee>.GenerateInsert(emp);

            Console.WriteLine(insertStatement);

        }
    }
}
