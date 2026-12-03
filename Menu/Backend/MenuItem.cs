using System.Reflection;

public readonly struct MenuItem
{
    public string Title { get; }
    public Action Callback { get; }

    public MenuItem(Action action)
    {
        Callback = action;
        Title = action.Method.GetCustomAttribute<MenuTitleAttribute>()?.Title
            ?? action.Method.Name;
    }

    public static MenuItem FromAction(Action action)
    {
        return new MenuItem(action);
    }

}