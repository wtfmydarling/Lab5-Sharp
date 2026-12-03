using System.Reflection;

public sealed class MenuTUI
{
    private Menu _menuBackend;

    public bool Infinite = true;

    public MenuTUI(params Action[] items)
    {
        _menuBackend = new Menu(items);
    }

    public void AddAction(Action action)
    {
        _menuBackend.AddAction(action);
    }

    public void ShowActions()
    {
        int i = 1;
        foreach (var item in _menuBackend.Items)
        {
            Console.WriteLine($"{i} - {item.Title}");
            i++;
        }
        Console.WriteLine("\n0 - Exit");
    }

    public void Run()
    {
        do
        {
            // Console.Clear();
            Console.WriteLine("Actions:");
            ShowActions();

            Console.Write("Please, select task: ");
            int input;
            while (!int.TryParse(Console.ReadLine(), out input))
            {
                Console.WriteLine("Incorrect input! Please try again!");
            }
            if (input == 0)
            {
                break;
            }
            if (!_menuBackend.ExecAction(input - 1))
            {
                Console.WriteLine("There is no task with this number!");
            }

            if (Infinite)
            {                
                Console.Write("Do you want to try again? (y/n): ");
                char decision;
                while (!char.TryParse(Console.ReadLine(), out decision) || !(decision == 'y' || decision == 'n'))
                {
                    Console.WriteLine("Incorrect input! Please try again!");
                }
                if (decision == 'n')
                {
                    break;
                }
            }
        } while (Infinite);
        Console.Clear();
    }
}