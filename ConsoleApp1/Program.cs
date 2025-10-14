using ConsoleApp1.data;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext dbContext = new AppDbContext();
        }
    }
}
