using OneMillionSpells.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneMillionSpells.Models
{
    public class SpellBook : ISpellBook
    {
        IEnumerable<ISpell> Spells { get; set; }
    }
}
