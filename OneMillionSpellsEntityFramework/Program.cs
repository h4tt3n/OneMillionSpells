// See https://aka.ms/new-console-template for more information


using Microsoft.EntityFrameworkCore;
using OneMillionSpellsEntityFramework;
using OneMillionSpellsEntityFramework.Models;

var context = new AppDbContext();

while(true)
{
    Console.WriteLine("Retrieve spells!");

    var spellSelector = Console.ReadLine();

    var spells = context.Spells
    .FromSqlRaw(spellSelector)
    .ToList();

    foreach (var spell in spells)
    {
        Console.WriteLine(spell.ToString());
    }
}