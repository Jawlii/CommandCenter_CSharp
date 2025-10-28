using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part1_CoreEngine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName = "Guest";
            bool isOperational = true;
            int commandsProcessed = 0;

            Console.WriteLine("Welcome to the Command Center!");
            Console.WriteLine("Type 'help' to see available commands.");

            while (isOperational)
            {
                Console.Write("\n> ");
                string input = Console.ReadLine()?.Trim().ToLower();
                commandsProcessed++;

                switch (input)
                {
                    case "help":
                        ShowHelp();
                        break;

                    case "set_name":
                        userName = SetUserName();
                        break;

                    case "status":
                        ShowStatus(userName, isOperational, commandsProcessed);
                        break;

                    case "exit":
                        Console.WriteLine("Goodbye, Commander!");
                        isOperational = false;
                        break;

                    default:
                        Console.WriteLine("Invalid command. Type 'help' for a list of commands.");
                        break;
                }
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine("\nAvailable Commands:");
            Console.WriteLine(" help       - Show this help menu");
            Console.WriteLine(" set_name   - Change your username");
            Console.WriteLine(" status     - Show system status");
            Console.WriteLine(" exit       - Exit the program");
        }

        static string SetUserName()
        {
            Console.Write("Enter new username: ");
            string newName = Console.ReadLine();
            Console.WriteLine($"Username updated to: {newName}");
            return newName;
        }

        static void ShowStatus(string userName, bool isOperational, int commandsProcessed)
        {
            Console.WriteLine("\n--- SYSTEM STATUS ---");
            Console.WriteLine($"User: {userName}");
            Console.WriteLine($"Operational: {isOperational}");
            Console.WriteLine($"Commands Processed: {commandsProcessed}");
        }
    }
    }

