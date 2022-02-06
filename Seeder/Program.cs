
using OneMillionSpellsEntityFramework;
using OneMillionSpellsEntityFramework.Models;

var context = new AppDbContext();

for (int i = 0; i < 100; i++)
{
    Spell spell = new Spell(100, 200, 50, "Flesh putrifier");
    context.Spells.Add(spell);
}

context.SaveChanges();