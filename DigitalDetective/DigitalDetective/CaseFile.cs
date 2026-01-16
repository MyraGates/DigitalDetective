using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalDetective
{
    class CaseFile
    {
        public List<Suspect> Suspects { get; set; } = new List<Suspect>();
        public List<Clue> Clues { get; set; } = new List<Clue>();

        // The real killer
        public Suspect SolutionSuspect { get; set; }
    }
    
}
