namespace SportsBook;
public static class InputValidator
{
    static string InvalidInputMessage = "You entered invalid input";

    public static T GetTypedInput<T>(string prompt)
    {
        while (true)
        {    
            Console.WriteLine("\n");
            Console.Write(prompt);
            string? rawInput = Console.ReadLine();
            if (string.IsNullOrEmpty(rawInput))
            {
                Console.WriteLine(InvalidInputMessage);
                continue;
            }

            try
            {
                object? result = Convert.ChangeType(rawInput, typeof(T));
                if (result != null)
                    return (T)result;
                else
                    Console.WriteLine(InvalidInputMessage);
            } 
            catch (Exception)
            {
                Console.WriteLine(InvalidInputMessage);
            }
        }
    }
}