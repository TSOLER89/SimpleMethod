namespace SimpleMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("The Name Game!");


            Console.WriteLine("What is your first name?");
            string firstname = Console.ReadLine();

            Console.WriteLine("What is your last name?");
            string lastname = Console.ReadLine();

            Console.WriteLine("In what city do you born?");
            string city = Console.ReadLine();

            char[] firstnameArray = firstname.ToCharArray();
            Array.Reverse(firstnameArray);

            char [] lastnameArray = lastname.ToCharArray();
            Array.Reverse(lastnameArray);

            char[] cityArray = city.ToCharArray();
            Array.Reverse(cityArray);

            string result = "";

            foreach (char item in firstnameArray)
            {
                result += item;
            }
            result += " ";
            foreach (char item in lastnameArray)
            {
                result += item;
            }
            result += " ";
            foreach (char item in cityArray)
            {
                result += item;
            }
            Console.WriteLine($"Your name backwards is: {result}");
        }


    }
}
