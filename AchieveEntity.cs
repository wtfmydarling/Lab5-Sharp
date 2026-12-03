public class AchieveEntity
{
    public int ClubId { get; set; }
    public int NationalGolds { get; set; }
    public int NationalSilvers { get; set; }
    public int NationalBronze { get; set; }
    public int LeagueCupsWins { get; set; }
    public int LeagueCupsLoses { get; set; }
    public int ChampLeagueWins { get; set; }
    public int ChampLeagueLoses { get; set; }
    public int EuropeLeagueWins { get; set; }
    public int EuropeLeagueLoses { get; set; }
    public int CupHoldersWins { get; set; }
    public int CupHoldersLoses { get; set; }
    public int ConferenceLeagueWins { get; set; }
    public int ConferenceLeagueLoses { get; set; }

    public AchieveEntity(int clubId,
                         int nationalGolds   = 0,
                         int nationalSilvers = 0,
                         int nationalBronze  = 0,
                         int leagueCupsW     = 0,
                         int leagueCupsL     = 0,
                         int champLeagueW    = 0,
                         int champLeagueL    = 0,
                         int euroLeagueW     = 0,
                         int euroLeagueL     = 0,
                         int cupHoldersW     = 0,
                         int cupHoldersL     = 0,
                         int confLeagueW     = 0,
                         int confLeagueL     = 0)
    {
        ClubId                = clubId;
        NationalGolds         = nationalGolds;
        NationalSilvers       = nationalSilvers;
        NationalBronze        = nationalBronze;
        LeagueCupsWins        = leagueCupsW;
        LeagueCupsLoses       = leagueCupsL;
        ChampLeagueWins       = champLeagueW;
        ChampLeagueLoses      = champLeagueL;
        EuropeLeagueWins      = euroLeagueW;
        EuropeLeagueLoses     = euroLeagueL;
        CupHoldersWins        = cupHoldersW;
        CupHoldersLoses       = cupHoldersL;
        ConferenceLeagueWins  = confLeagueW;
        ConferenceLeagueLoses = confLeagueL;
    }

    public override string ToString()
    {
        return  $"{{ \"ClubID\": {ClubId}, \"З\": {NationalGolds}, \"С\": {NationalSilvers}, \"Б\": {NationalBronze}, " +
                $"\"К\": {LeagueCupsWins}, \"ФК\": {LeagueCupsLoses}, " +
                $"\"ЛЧ\": {ChampLeagueWins}, \"ФЛЧ\": {ChampLeagueLoses}, " +
                $"\"ЛЕ\": {EuropeLeagueWins}, \"ФЛЕ\": {EuropeLeagueLoses}, " +
                $"\"КОК\": {CupHoldersWins}, \"ФКОК\": {CupHoldersLoses}, " +
                $"\"ЛК\": {ConferenceLeagueWins}, \"ФЛК\": {ConferenceLeagueLoses} }}";
    }
}