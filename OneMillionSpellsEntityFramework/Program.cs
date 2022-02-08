// See https://aka.ms/new-console-template for more information


using Microsoft.EntityFrameworkCore;
using OneMillionSpellsEntityFramework;
using OneMillionSpellsEntityFramework.Models;

var context = new AppDbContext();

while(true)
{
    Console.WriteLine("Retrieve spells!");

    var spellSelector = Console.ReadLine();

    var spells = context.Spells.FromSqlRaw(spellSelector).ToList();

    for (int i = 0; i < spells.Count; i++)
    {
        Console.WriteLine($" ({i+1}) {spells[i]}");
    }

    Console.WriteLine("Select spell to cast!");

    var selectedSpell = Console.ReadLine();
}