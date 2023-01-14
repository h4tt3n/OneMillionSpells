using Microsoft.EntityFrameworkCore;
using OneMillionSpellsEntityFramework;
using OneMillionSpellsEntityFramework.Models;

int[] spellRanges = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
int[] spellCosts = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
int[] spellStrengths = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

//
//await AppDbContext.Instance.Spells.FromSqlRaw("TRUNCATE TABLE Spells").ToListAsync();

foreach (var range in spellRanges)
{
    foreach (var cost in spellCosts)
    {
        foreach (var strength in spellStrengths)
        {
            Spell spell = new Spell(strength, cost, range, "Flesh putrifier");
            //context.Spells.Add(spell);
            await AppDbContext.Instance.Spells.AddAsync(spell);
        }
    }
}

//context.SaveChanges();
await AppDbContext.Instance.SaveChangesAsync();