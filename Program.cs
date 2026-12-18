//code: 
int attendance=78;
if(attendance>=75){
    Console.WriteLine("Eligible for exam");
}
else{
    Console.WriteLine("Attendance shortage");
}
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //code: 
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Attempt {i}");
            }

            //code: 
            int b = 10;
            while (b > 0)
            {
                Console.WriteLine($"Your battery percentage is {b}");
                b--;
            }

            //code:
            string[] squads = { "Quantum compilers", "Stark stack", "Binary Marvels", "Vibranium Core" };
            foreach (var squad in squads)
            {
                Console.WriteLine(squad);
            }


            // code:
            Console.WriteLine("Enter your name ");
            string? namee = Console.ReadLine();

            Console.WriteLine("Enter your birth year");
            int.TryParse(Console.ReadLine(), out int birthyear);

            Console.WriteLine($"Hi {namee}, You are roughly {2026 - birthyear} years old");


            //code: 
            int attempt = 3;
        start:
            Console.WriteLine("Enter your name");
            string name = Console.ReadLine();

            if (string.IsNullOrEmpty(name))
            {
                attempt--;
                if (attempt == 0)
                {
                    goto finishattempt;
                }
                else
                {
                    Console.WriteLine($"Remaining attempts are {attempt}");
                }
                goto start;
            }
        year:
            Console.WriteLine("Enter your birth year");
            int.TryParse(Console.ReadLine(), out int birthyear);

            if (birthyear < 1900)
            {
                goto year;
            }
            Console.WriteLine($"Hi {name}, You are roughly {DateTime.Now.Year - birthyear} years old");

         finishattempt:
            Console.WriteLine("Your attempts are over");
        }
    }
}
