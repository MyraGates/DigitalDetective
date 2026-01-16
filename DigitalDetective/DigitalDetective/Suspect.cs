using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace DigitalDetective
{
    class Suspect
    {
        public string Name { get; set; }
        public bool HasAlibi { get; set; }
        public string Motive { get; set; }
        public string Location { get; set; }
    }

    // Represents one clue
    class Clue
    {
        // The text the player reads
        public string Text { get; set; }

        // A function that checks if a suspect fits this clue
        public Func<Suspect, bool> IsConsistent { get; set; }
    }
}
