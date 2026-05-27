using System;
namespace Summative_Console_App;
public class ConsoleApp
{
    public static void Main()
    {
        Console.WriteLine("Hello, What is your name?");   // Prompt the user for their name
        string name = Console.ReadLine();                 // Read the user's input and store it in a variable
        Console.WriteLine($"Nice to meet you, {name}!");  // Greet the user using their name
        Console.WriteLine("Program structure demonstrated:" +
            "\n- 1. Using System : imports functionality" +
            "\n- 2. namespace : organizes code" +
            "\n- 3. class Program : container for code" +
            "\n- 4. Main() : entry point for code" +
            "\n- 5. Comments : explain logic and documentation");
        Console.WriteLine("\nProgram executed successfully!");  // Indicate that the program has finished executing
    }




}