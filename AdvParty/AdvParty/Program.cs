using AdvParty;
public class Program
{

    public static void Main()
    {
        Party myParty = new Party();
        EventLog myEventLog = new EventLog();
        myParty.Add(new Character
            { Name = "Kron", Role = "Warrior", Level = 8, Health = 90, Gold = 50, State = "Active" });
        myParty.Add(new Character
            { Name = "Navy", Role = "Wizard", Level = 5, Health = 100, Gold = 750, State = "Active" });
        myParty.Add(new Character
            { Name = "Lilibet", Role = "Warrior", Level = 7, Health = 50, Gold = 100, State = "Passive" });

        myEventLog.Add(new Event { Code = "45Qei", Describtion = "Fight between warriors", Type = "Fight" });
        myEventLog.Add(new Event { Code = "78*fg", Describtion = "Healing stage", Type = "Healing" });

        Console.WriteLine("\nList of all characters:");
        myParty.PrintAllCharacters();

        Console.WriteLine("\nList of all events:");
        myEventLog.PrintAllEvents();

        Console.WriteLine("\nOnly active characters:");
        foreach (var character in myParty.GetActiveCharacters())
        {
            Console.WriteLine($"Is active {character.Name}");
        }

        Console.WriteLine("\nOnly injured characters:");
        foreach (var character in myParty.GetInjuredCharacters())
        {
            Console.WriteLine($"{character.Name} has low {character.Health} health");
        }
        
        var noobCharacters = myParty.Where(character => character.Level <= 5);
        Console.WriteLine($"\nThe least experienced characters:");
        foreach (var noob in noobCharacters)
        {
            Console.WriteLine($"{noob.Name} - {noob.Level}");
        }

        var sortedHP = myParty.OrderBy(character => character.Health);
        Console.WriteLine($"\nCharacters sorted by HP");
        foreach (var character in sortedHP)
        {
            Console.WriteLine($"{character.Name} - health:{character.Health} ");
        }
        
        var allGolgOnArms= myParty.Select(character => character.Gold);
        Console.WriteLine($"\nCharacters' gold");
        foreach (var gold in allGolgOnArms)
        {
            Console.WriteLine($" Character gold: {gold} ");
        }

        var amountOfCharacters = myParty.Count(character => character.Gold >= 0);
        Console.WriteLine($"\nTotal amount of gold in game - {amountOfCharacters}");
        
        var characterWithHigherLevel = myParty.Max(character => character.Level);
        Console.WriteLine($"\nThe most experienced character has level - {characterWithHigherLevel}");
        
        var averageHP = myParty.Average(character => character.Health);
        Console.WriteLine($"\nAverage HP - {averageHP}");
        
        var groupedType = myEventLog.GroupBy(myEvent => myEvent.Type);
        Console.WriteLine($"\nGrouped events by type");
        foreach (var group in groupedType)
        {
            Console.WriteLine($"Type: {group.Key}");
            foreach (var myEvent in group)
            {
                Console.WriteLine($"{myEvent.Describtion}");
            }
        }



        




    }
}