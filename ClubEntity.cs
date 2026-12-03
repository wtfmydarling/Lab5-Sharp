public class ClubEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int CountryId { get; set; }

    public ClubEntity(int id, string name, int countryId)
    {
        Id          = id;
        Name        = name;
        CountryId   = countryId;
    }

    public override string ToString()
    {
        return $"{{ \"ID\": {Id}, \"Name\": \"{Name}\", \"CountryID\": {CountryId} }}";
    }
}