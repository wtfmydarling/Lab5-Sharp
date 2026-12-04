/// Holds the database and provides all operations on it.
/// UI never touches the database directly, it only talks to this class.
public class CoreDB
{
    private DataBase _dataBase;

    public CoreDB(string file)
    {
        _dataBase = new DataBase(file);
    }

    // ================= View =================

    public List<CountryEntity> Countries => _dataBase.Countries;

    public List<ClubEntity> Clubs => _dataBase.Clubs;

    public List<AchieveEntity> Achievements => _dataBase.ClubAchievements;

    public string CountryName(int id)
    {
        var name = from c in _dataBase.Countries
                   where c.Id == id
                   select c.Name;

        return name.FirstOrDefault() ?? "Unknown";
    }

    public string ClubName(int id)
    {
        var name = from c in _dataBase.Clubs
                   where c.Id == id
                   select c.Name;

        return name.FirstOrDefault() ?? "Unknown";
    }

    // ================= Add =================

    public void AddCountry(string name)
    {
        int newId = _dataBase.Countries.Count > 0
            ? _dataBase.Countries.Max(c => c.Id) + 1
            : 1;

        _dataBase.Countries.Add(new CountryEntity(newId, name));
    }

    public void AddClub(string name, int countryId)
    {
        bool countryExists = _dataBase.Countries.Any(c => c.Id == countryId);
        if (!countryExists)
        {
            throw new ArgumentException($"No country with ID {countryId}!");
        }

        int newId = _dataBase.Clubs.Count > 0
            ? _dataBase.Clubs.Max(c => c.Id) + 1
            : 1;

        _dataBase.Clubs.Add(new ClubEntity(newId, name, countryId));
        _dataBase.ClubAchievements.Add(new AchieveEntity(newId));
    }

    public void EditAchievements(int clubId, AchieveEntity newAchievements)
    {
        int index = _dataBase.ClubAchievements.FindIndex(a => a.ClubId == clubId);
        if (index < 0)
        {
            throw new ArgumentException($"No club with ID {clubId}!");
        }

        _dataBase.ClubAchievements[index] = newAchievements;
    }

    // ================= Remove =================

    public void RemoveCountry(int id)
    {
        var country = _dataBase.Countries.FirstOrDefault(c => c.Id == id)
            ?? throw new ArgumentException($"No country with ID {id}!");

        // removing a country also removes its clubs and their achievements
        var clubIds = _dataBase.Clubs.Where(c => c.CountryId == id).Select(c => c.Id).ToList();
        _dataBase.Clubs.RemoveAll(c => c.CountryId == id);
        _dataBase.ClubAchievements.RemoveAll(a => clubIds.Contains(a.ClubId));

        _dataBase.Countries.Remove(country);
    }

    public void RemoveClub(int id)
    {
        if (!_dataBase.Clubs.Any(c => c.Id == id))
        {
            throw new ArgumentException($"No club with ID {id}!");
        }

        _dataBase.Clubs.RemoveAll(c => c.Id == id);
        _dataBase.ClubAchievements.RemoveAll(a => a.ClubId == id);
    }

    public void RemoveAchievement(int id)
    {
        if (!_dataBase.ClubAchievements.Any(a => a.ClubId == id))
        {
            throw new ArgumentException($"No achievements for club with ID {id}!");
        }

        _dataBase.ClubAchievements.RemoveAll(a => a.ClubId == id);
    }

    // ================= LINQ queries =================

    /// Clubs with more national championship wins (З) than national cup wins (К).
    /// One table, returns a list.
    public List<string> Query1()
    {
        var result = from a in _dataBase.ClubAchievements
                     where a.NationalGolds > 0 && a.NationalGolds > a.LeagueCupsWins
                     orderby a.NationalGolds - a.LeagueCupsWins descending
                     select $"{ClubName(a.ClubId)} (З:{a.NationalGolds}, К:{a.LeagueCupsWins})";

        return result.ToList();
    }

    /// Total clubs representing England. Two tables, returns a single value.
    public int Query2()
    {
        var result = from club in _dataBase.Clubs
                     join country in _dataBase.Countries on club.CountryId equals country.Id
                     where country.Name == "Англия"
                     select club;

        return result.Count();
    }

    /// Top-10 clubs by total European cup wins (ЛЧ+ЛЕ+КОК+ЛК).
    /// Three tables, returns a list.
    public List<string> Query3()
    {
        var result = from a in _dataBase.ClubAchievements
                     join club in _dataBase.Clubs on a.ClubId equals club.Id
                     join country in _dataBase.Countries on club.CountryId equals country.Id
                     where a.ChampLeagueWins + a.EuropeLeagueWins + a.CupHoldersWins + a.ConferenceLeagueWins > 0
                     orderby a.ChampLeagueWins + a.EuropeLeagueWins + a.CupHoldersWins + a.ConferenceLeagueWins descending
                     select $"{country.Name} — {club.Name} (евро-побед: {a.ChampLeagueWins + a.EuropeLeagueWins + a.CupHoldersWins + a.ConferenceLeagueWins})";

        return result.Take(10).ToList();
    }

    /// Country ID of the club with most championship wins and no cup wins.
    /// Three tables, returns a single value.
    public int Query4()
    {
        var maxGolds = (from a in _dataBase.ClubAchievements
                        where a.NationalGolds > 0 && a.LeagueCupsWins == 0
                        select a.NationalGolds).Max();

        var result = from a in _dataBase.ClubAchievements
                     join club in _dataBase.Clubs on a.ClubId equals club.Id
                     where a.NationalGolds == maxGolds && a.LeagueCupsWins == 0
                     select club.CountryId;

        return result.Max();
    }

    // ================= Save =================

    public void Save()
    {
        _dataBase.Save();
    }
}