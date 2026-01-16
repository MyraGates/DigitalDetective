using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalDetective
{
    class MysteryGenerator
    {
        // Builds a mystery
        Random rand = new Random();

        string[] names = { "Alex", "Sarah", "John", "Emma" };
        string[] motives = { "Money", "Revenge", "Jealousy", "Anger" };
        string[] locations = { "Kitchen", "Office", "Garden", "Garage" };

        public CaseFile GenerateCase()
        {
            // Keep generating until we get a case with only ONE possible solution
            while (true)
            {
                CaseFile caseFile = new CaseFile();

                // Create 4 suspects with random properties
                for (int i = 0; i < 4; i++)
                {
                    Suspect s = new Suspect();
                    s.Name = names[i];
                    s.HasAlibi = rand.Next(2) == 0; // true or false
                    s.Motive = motives[rand.Next(motives.Length)];
                    s.Location = locations[rand.Next(locations.Length)];

                    caseFile.Suspects.Add(s);
                }

                // Pick a random killer
                Suspect killer = caseFile.Suspects[rand.Next(caseFile.Suspects.Count)];
                caseFile.SolutionSuspect = killer;

                // Create clues based on the killer

                // Clue 1: Killer location
                caseFile.Clues.Add(new Clue
                {
                    Text = $"The killer was in the {killer.Location}.",
                    IsConsistent = s => s.Location == killer.Location
                });

                // Clue 2: Killer does not have an alibi
                caseFile.Clues.Add(new Clue
                {
                    Text = "The killer did NOT have an alibi.",
                    IsConsistent = s => s.HasAlibi == false
                });

                // Clue 3: Killer motive
                caseFile.Clues.Add(new Clue
                {
                    Text = $"The killer had a motive related to {killer.Motive}.",
                    IsConsistent = s => s.Motive == killer.Motive
                });

                // Pick someone who is NOT the killer
                Suspect innocent = caseFile.Suspects.First(s => s != killer);

                // Clue 4: Someone has an alibi
                caseFile.Clues.Add(new Clue
                {
                    Text = $"{innocent.Name} has an alibi.",
                    IsConsistent = s => s.Name != innocent.Name || s.HasAlibi == true
                });

                // Clue 5: Someone is innocent
                caseFile.Clues.Add(new Clue
                {
                    Text = $"{innocent.Name} is innocent.",
                    IsConsistent = s => s.Name != innocent.Name
                });

                // Now we test all suspects and see how many fit ALL clues
                List<Suspect> possibleSolutions = caseFile.Suspects
                    .Where(s => caseFile.Clues.All(c => c.IsConsistent(s)))
                    .ToList();

                // If only one suspect fits, we accept this case
                if (possibleSolutions.Count == 1)
                {
                    return caseFile;
                }

                // Otherwise, loop again and generate a new case
            }
        }
    }
}
