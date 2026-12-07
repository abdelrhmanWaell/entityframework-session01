using EFCoreAssignment01.Contexts;

namespace EFCoreAssignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using BookStoreDbContext dbContext = new BookStoreDbContext();
        }
    }
}
