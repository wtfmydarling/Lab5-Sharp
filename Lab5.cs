using System.Reflection;

/// Lab5: console UI over the CoreDB controller.
/// Created from the excel file, builds its own controller and database.
public sealed class Lab5 : ILab
{
    private CoreDB _core;

    public Lab5()
    {
        _core = new CoreDB("LR5-var5.xls");
    }

    public Action[] AllActions()
    {
        return [ShowCountries,
                ShowClubs,
                ShowAchievements,
                AddCountry,
                AddClub,
                RemoveCountry,
                RemoveClub,
                RemoveAchievement,
                EditAchievements,
                Query1,
                Query2,
                Query3,
                Query4,
                Save];
    }

    // ================= View =================

    [MenuTitle("Show countries")]
    public void ShowCountries()
    {
        foreach (var item in _core.Countries)
        {
            Console.WriteLine(item);
        }
    }

    [MenuTitle("Show clubs")]
    public void ShowClubs()
    {
        foreach (var item in _core.Clubs)
        {
            Console.WriteLine(item);
        }
    }

    [MenuTitle("Show achievements")]
    public void ShowAchievements()
    {
        foreach (var item in _core.Achievements)
        {
            Console.WriteLine(item);
        }
    }

    // ================= Add =================

    [MenuTitle("Add country")]
    public void AddCountry()
    {
        Console.Write("Enter country name: ");
        string name = Console.ReadLine()?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name can't be empty!");
            return;
        }

        _core.AddCountry(name);
        Console.WriteLine($"Country '{name}' added!");
    }

    [MenuTitle("Add club")]
    public void AddClub()
    {
        Console.Write("Enter club name: ");
        string name = Console.ReadLine()?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name can't be empty!");
            return;
        }

        Console.Write("Enter country ID: ");
        int countryId;
        while (!int.TryParse(Console.ReadLine(), out countryId))
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }

        try
        {
            _core.AddClub(name, countryId);
            Console.WriteLine($"Club '{name}' added!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [MenuTitle("Edit achievements (by club ID)")]
    public void EditAchievements()
    {
        int id = ReadId("club");
        var current = _core.Achievements.FirstOrDefault(a => a.ClubId == id);
        if (current == null)
        {
            Console.WriteLine($"No club with ID {id}!");
            return;
        }

        AchieveEntity achieve = new(id);

        Console.WriteLine($"Club achievements by club ID: \n{current}");
        Console.WriteLine("Enter new achievements:");

        int result;

        Console.Write("З: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.NationalGolds = result;

        Console.Write("C: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.NationalSilvers = result;

        Console.Write("Б: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.NationalBronze = result;

        Console.Write("K: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.LeagueCupsWins = result;

        Console.Write("ФK: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.LeagueCupsLoses = result;

        Console.Write("ЛЧ: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.ChampLeagueWins = result;

        Console.Write("ФЛЧ: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.ChampLeagueLoses = result;

        Console.Write("ЛE: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.EuropeLeagueWins = result;

        Console.Write("ФЛE: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.EuropeLeagueLoses = result;

        Console.Write("КОК: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.CupHoldersWins = result;

        Console.Write("ФКОК: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.CupHoldersLoses = result;

        Console.Write("ЛК: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.ConferenceLeagueWins = result;

        Console.Write("ФЛК: ");
        while (!int.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        achieve.ConferenceLeagueLoses = result;

        try
        {
            _core.EditAchievements(id, achieve);
            Console.WriteLine($"Club Achievements with ID {id} Edited!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // ================= Remove =================

    [MenuTitle("Remove country (by ID)")]
    public void RemoveCountry()
    {
        int id = ReadId("country");
        try
        {
            _core.RemoveCountry(id);
            Console.WriteLine($"Country with ID {id} and its clubs removed!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [MenuTitle("Remove club (by ID)")]
    public void RemoveClub()
    {
        int id = ReadId("club");
        try
        {
            _core.RemoveClub(id);
            Console.WriteLine($"Club with ID {id} and its achievements removed!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [MenuTitle("Remove achievements (by club ID)")]
    public void RemoveAchievement()
    {
        int id = ReadId("club");
        try
        {
            _core.RemoveAchievement(id);
            Console.WriteLine($"Achievements of club with ID {id} removed!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // ================= Queries =================

    [MenuTitle("Query 1: champion > cup wins (1 table)")]
    public void Query1()
    {
        Console.WriteLine("Clubs with more championship wins (З) than national cup wins (К):");
        foreach (var item in _core.Query1())
        {
            Console.WriteLine($"  {item}");
        }
    }

    [MenuTitle("Query 2: clubs of England (2 tables)")]
    public void Query2()
    {
        Console.WriteLine($"Clubs representing England: {_core.Query2()}");
    }

    [MenuTitle("Query 3: European cup kings (3 tables)")]
    public void Query3()
    {
        Console.WriteLine("Top-10 clubs by total European cup wins (ЛЧ+ЛЕ+КОК+ЛК):");
        foreach (var item in _core.Query3())
        {
            Console.WriteLine($"  {item}");
        }
    }

    [MenuTitle("Query 4: best champion without cup (3 tables)")]
    public void Query4()
    {
        Console.WriteLine($"Country ID of the best champion without cup wins: {_core.Query4()}");
    }

    // ================= Save =================

    [MenuTitle("Save changes to excel")]
    public void Save()
    {
        _core.Save();
        Console.WriteLine("Changes saved to file!");
    }

    // ================= Helper =================

    private int ReadId(string what)
    {
        Console.Write($"Enter {what} ID: ");
        int id;
        while (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }
        return id;
    }
}