using OneMillionSpells.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneMillionSpellsEntityFramework.Models
{
    public class Spell : ISpell
    {
        public int SpellId { get; set; }
        public int Strength { get; set; }
        public int Cost { get; set; }
        public int Range { get; set; }
        public string Name { get; set; }

        public Spell(int strength, int cost, int range, string name)
        {
            Strength = strength;
            Cost = cost;
            Range = range;
            Name = name;
        }

        public override string ToString()
        {
            return $"{Name}, strength: {Strength}, Range: {Range}, Cost: {Cost}";
        }
    }
}
