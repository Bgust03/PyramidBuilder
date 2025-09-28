namespace PyramidBuilder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int height; // Variabel that saves the users input
            while (!int.TryParse(Console.ReadLine(), out height))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Du måste skriva ett number");
                Console.ResetColor();
            }

            int spaces = 0;
            int stars = 1;

            for (int i = 0; i < height; i++) // First for-loop that's in charge of the height of the pyramid
            {
                for (int l = 0; l < height - 1 - spaces; l++) // Second for-loop that prints out the amount of spaces before the stars
                {
                    Console.Write(" ");
                }
                for (int j = 0; j < stars * 2 - 1; j++)// Third for-loop that prints out all the stars
                {
                    Console.Write("*");
                }

                Console.WriteLine();
                spaces++; 
                stars++;
            }
        
        }        
    }
}
