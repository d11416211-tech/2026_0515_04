namespace _2026_0515_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IName p1 = new Person();
            Console.WriteLine(p1.GetData());
            Console.WriteLine(p1.GetData());
        }
    }
}
