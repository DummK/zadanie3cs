namespace zadanie3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            int number = random.Next(2);

            Console.WriteLine(Convert.ToBoolean(number) ? "reszka" : "orzeł");
        }
    }
}
