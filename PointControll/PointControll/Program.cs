namespace PointControll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta enda punkti summa: ");

            string input = Console.ReadLine();
            int number = int.Parse(input);

            if(number >= 50)
            {
                Console.WriteLine("Tulemus: Arvestatud");
            }
            else
            {
                Console.WriteLine("Tulemus: Harjuta veel");
            }
        }


    }
}
