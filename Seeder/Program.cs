
using OneMillionSpellsEntityFramework;
using OneMillionSpellsEntityFramework.Models;

var context = new AppDbContext();

int[] spellRanges = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
int[] spellCosts = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
int[] spellStrengths = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

foreach(var range in spellRanges)
{
    foreach(var cost in spellCosts)
    {
        foreach(var strength in spellStrengths)
        {
            Spell spell = new Spell(strength, cost, range, "Flesh putrifier");
            context.Spells.Add(spell);
        }
    }
}

context.SaveChanges();