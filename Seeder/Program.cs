
using Microsoft.EntityFrameworkCore;
using OneMillionSpellsEntityFramework;
using OneMillionSpellsEntityFramework.Models;

//AppDbContext context = new AppDbContext(connectionString: @"Server=msn-e15\mssqlserver01;Database=OneMillionSpells;Trusted_Connection=True;MultipleActiveResultSets=true;");

int[] spellRanges = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
int[] spellCosts = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
int[] spellStrengths = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

//
AppDbContext.Instance.Spells.FromSqlRaw("TRUNCATE TABLE Spells");

foreach (var range in spellRanges)
{
    foreach(var cost in spellCosts)
    {
        foreach(var strength in spellStrengths)
        {
            Spell spell = new Spell(strength, cost, range, "Flesh putrifier");
            //context.Spells.Add(spell);
            AppDbContext.Instance.Spells.Add(spell);
        }
    }
}

//context.SaveChanges();
AppDbContext.Instance.SaveChanges();