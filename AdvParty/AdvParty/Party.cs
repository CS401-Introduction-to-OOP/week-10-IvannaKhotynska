using System.Collections;

namespace AdvParty;

public class Party: IEnumerable<Character>
{
    private List<Character> _characters = new List<Character>();

    public IEnumerator<Character> GetEnumerator()
    {
        return _characters.GetEnumerator();
    }
    
    IEnumerator IEnumerable.GetEnumerator()
    {
        return _characters.GetEnumerator();
    }

    public void Add(Character character)
    {
        _characters.Add(character);
    }

    public void PrintAllCharacters()
    {
        foreach (var character in _characters)
        {
            Console.WriteLine($"{character.Name} | Role: {character.Role}, Health: {character.Health}, Gold: {character.Gold}, Level: {character.Level}, State: {character.State}");
    }
}
    
    public IEnumerable<Character> GetActiveCharacters()
    {
        foreach (var character in _characters)
        {
            if (character.State == "Active")
                yield return character;
        }
    }
    
    public IEnumerable<Character> GetInjuredCharacters()
    {
        foreach (var character in _characters)
        {
            if (character.Health <= 50)
                yield return character;
        }
    }
}