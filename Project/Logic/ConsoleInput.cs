public abstract class ConsoleInput
{
    public static string ReadString(string message)
    {
        Console.Write($"{message}: ");
        return Console.ReadLine() ?? "";
    }

    public static int ReadInt(string message, int min = int.MinValue, int max = int.MaxValue)
    {   
        while (true)
        {
            string input = ReadString(message);

            if (int.TryParse(input, out int result) && result >= min && result <= max)
            {
                return result;
            }

            OperationResult failure = OperationResult.FailureResult($"Invalid number. Please enter a value between {min} and {max}.\n");
            Console.WriteLine(failure.FailureMessage);
        }
    }
}