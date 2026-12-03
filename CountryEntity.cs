public class CountryEntity
{
    public int Id { get; set; }
    public string Name { get; set; }

    public CountryEntity(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return $"{{ \"ID\": {Id}, \"Name\": \"{Name}\" }}";
    }
}