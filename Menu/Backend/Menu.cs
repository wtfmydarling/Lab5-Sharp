public sealed class Menu
{
    public List<MenuItem> Items { get; }

    public Menu(params Action[] items)
    {
        Items = new List<MenuItem>(Array.ConvertAll(items, MenuItem.FromAction));
    }

    public void AddAction(Action callback)
    {
        Items.Add(new MenuItem(callback));
    }

    public bool ExecAction(int _index)
    {
        if (_index > Items.Count || _index < 0)
        {
            return false;
        }
        Items[_index].Callback();
        return true;
    }
}