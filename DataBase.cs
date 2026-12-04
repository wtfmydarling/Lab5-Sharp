using Aspose.Cells;

public class DataBase
{
    public List<CountryEntity> Countries { get; set; }
    public List<ClubEntity> Clubs { get; set; }
    public List<AchieveEntity> ClubAchievements { get; set; }

    public string FilePath { get; }

    public DataBase(string file)
    {
        FilePath = Path.GetFullPath(file);

        Workbook workbook = new(FilePath);

        Cells countryCells = workbook.Worksheets[0].Cells;
        Cells clubsCells   = workbook.Worksheets[1].Cells;
        Cells achieveCells = workbook.Worksheets[2].Cells;

        Countries        = new();
        Clubs            = new();
        ClubAchievements = new();

        // row 0 holds headers, data starts at row 1
        for (int row = 1; row <= countryCells.MaxDataRow; row++)
        {
            Countries.Add(new(
                countryCells[row, 0].IntValue,
                countryCells[row, 1].StringValue
            ));
        }

        for (int row = 1; row <= clubsCells.MaxDataRow; row++)
        {
            Clubs.Add(new(
                clubsCells[row, 0].IntValue,
                clubsCells[row, 1].StringValue,
                clubsCells[row, 2].IntValue
            ));
        }

        for (int row = 1; row <= achieveCells.MaxDataRow; row++)
        {
            ClubAchievements.Add(new(
                achieveCells[row, 0].IntValue,
                ToInt(achieveCells[row,  1].Value),
                ToInt(achieveCells[row,  2].Value),
                ToInt(achieveCells[row,  3].Value),
                ToInt(achieveCells[row,  4].Value),
                ToInt(achieveCells[row,  5].Value),
                ToInt(achieveCells[row,  6].Value),
                ToInt(achieveCells[row,  7].Value),
                ToInt(achieveCells[row,  8].Value),
                ToInt(achieveCells[row,  9].Value),
                ToInt(achieveCells[row, 10].Value),
                ToInt(achieveCells[row, 11].Value),
                ToInt(achieveCells[row, 12].Value),
                ToInt(achieveCells[row, 13].Value)
            ));
        }
    }

    public void Save()
    {
        Workbook workbook = new(FilePath);

        Cells countryCells = workbook.Worksheets[0].Cells;
        Cells clubsCells   = workbook.Worksheets[1].Cells;
        Cells achieveCells = workbook.Worksheets[2].Cells;

        int oldCountryRows = countryCells.MaxDataRow;
        int oldClubsRows   = clubsCells.MaxDataRow;
        int oldAchieveRows = achieveCells.MaxDataRow;

        for (int i = 0; i < Countries.Count; i++)
        {
            countryCells[i + 1, 0].Value = Countries[i].Id;
            countryCells[i + 1, 1].Value = Countries[i].Name;
        }
        for (int i = 0; i < Clubs.Count; i++)
        {
            clubsCells[i + 1, 0].Value = Clubs[i].Id;
            clubsCells[i + 1, 1].Value = Clubs[i].Name;
            clubsCells[i + 1, 2].Value = Clubs[i].CountryId;
        }
        for (int i = 0; i < ClubAchievements.Count; i++)
        {
            achieveCells[i + 1,  0].Value = ClubAchievements[i].ClubId;
            achieveCells[i + 1,  1].Value = ClubAchievements[i].NationalGolds;
            achieveCells[i + 1,  2].Value = ClubAchievements[i].NationalSilvers;
            achieveCells[i + 1,  3].Value = ClubAchievements[i].NationalBronze;
            achieveCells[i + 1,  4].Value = ClubAchievements[i].LeagueCupsWins;
            achieveCells[i + 1,  5].Value = ClubAchievements[i].LeagueCupsLoses;
            achieveCells[i + 1,  6].Value = ClubAchievements[i].ChampLeagueWins;
            achieveCells[i + 1,  7].Value = ClubAchievements[i].ChampLeagueLoses;
            achieveCells[i + 1,  8].Value = ClubAchievements[i].EuropeLeagueWins;
            achieveCells[i + 1,  9].Value = ClubAchievements[i].EuropeLeagueLoses;
            achieveCells[i + 1, 10].Value = ClubAchievements[i].CupHoldersWins;
            achieveCells[i + 1, 11].Value = ClubAchievements[i].CupHoldersLoses;
            achieveCells[i + 1, 12].Value = ClubAchievements[i].ConferenceLeagueWins;
            achieveCells[i + 1, 13].Value = ClubAchievements[i].ConferenceLeagueLoses;
        }

        // drop leftover rows when data was deleted
        if (Countries.Count < oldCountryRows)
        {
            countryCells.DeleteRows(Countries.Count + 1, oldCountryRows - Countries.Count);
        }
        if (Clubs.Count < oldClubsRows)
        {
            clubsCells.DeleteRows(Clubs.Count + 1, oldClubsRows - Clubs.Count);
        }
        if (ClubAchievements.Count < oldAchieveRows)
        {
            achieveCells.DeleteRows(ClubAchievements.Count + 1, oldAchieveRows - ClubAchievements.Count);
        }

        workbook.Save(FilePath, SaveFormat.Excel97To2003);
    }

    private static int ToInt(object? value)
    {
        // empty cells in the file mean zero, plain Convert.ToInt32 would throw on ""
        string text = value?.ToString() ?? string.Empty;
        return string.IsNullOrWhiteSpace(text) ? 0 : Convert.ToInt32(text);
    }
}