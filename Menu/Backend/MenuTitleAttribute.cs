[AttributeUsage(AttributeTargets.Method)]
public sealed class MenuTitleAttribute : Attribute
{
    private string _title;
    public string Title
    {
        get
        {
            return _title;
        }
    }

    public MenuTitleAttribute(string title)
    {
        _title = title;
    }
}