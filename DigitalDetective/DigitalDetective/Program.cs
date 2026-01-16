using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace DigitalDetective
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Create the mystery generator
            MysteryGenerator generator = new MysteryGenerator();

            // Generate a new case
            CaseFile caseFile = generator.GenerateCase();

            // Title
            WriteLine("DIGITAL DETECTIVE\n");

            // Show clues
            WriteLine("CLUES:\n");

            int clueNumber = 1;
            foreach (Clue clue in caseFile.Clues)
            {
                WriteLine($"{clueNumber}. {clue.Text}");
                clueNumber++;
            }

            // Show suspects
            WriteLine("\nSUSPECTS:\n");

            foreach (Suspect suspect in caseFile.Suspects)
            {
                WriteLine($"- {suspect.Name}");
            }

            // Ask the user for their guess
            Write("\nWho is the killer? ");
            string userGuess = ReadLine();

            // Check if the guess is correct
            if (userGuess.Equals(caseFile.SolutionSuspect.Name, StringComparison.OrdinalIgnoreCase))
            {
                WriteLine("\n✅ Correct! You solved the case!");
            }
            else
            {
                WriteLine("\n❌ Wrong!");
                WriteLine($"The killer was: {caseFile.SolutionSuspect.Name}");
            }

            // Show full details after the game
            WriteLine("\n--- CASE DETAILS ---");
            foreach (Suspect s in caseFile.Suspects)
            {
                WriteLine($"{s.Name} | Alibi: {s.HasAlibi} | Motive: {s.Motive} | Location: {s.Location}");
            }

            //pause
            WriteLine("\nPress Enter to exit...");
            ReadLine();

        }
    }
}
