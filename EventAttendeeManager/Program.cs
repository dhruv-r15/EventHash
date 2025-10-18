using System;

namespace EventAttendeeManager
{
    class Program
    {
        static void Main(string[] args)
        {
            EventManager eventManager = new EventManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("Event Attendee Manager");
                Console.WriteLine("1. Add Attendee");
                Console.WriteLine("2. Remove Attendee");
                Console.WriteLine("3. Display All Attendees");
                Console.WriteLine("4. Exit");
                Console.Write("Please enter your choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine(); // Empty line for spacing

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter attendee name: ");
                        string addName = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(addName))
                            eventManager.AddAttendee(addName);
                        else
                            Console.WriteLine("Name cannot be empty.");
                        break;

                    case "2":
                        Console.Write("Enter attendee name to remove: ");
                        string removeName = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(removeName))
                            eventManager.RemoveAttendee(removeName);
                        else
                            Console.WriteLine("Name cannot be empty.");
                        break;

                    case "3":
                        eventManager.DisplayAllAttendees();
                        break;

                    case "4":
                        running = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please enter 1-4.");
                        break;
                }

                Console.WriteLine(); // Extra spacing for clarity
            }
        }
    }
}
