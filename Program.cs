enum MenuOption
{
    Attack,
    MagicAttack,
    Heal,
    ExitGame,
    Unknown
}

class Game
{
    Menu _menu = new Menu();
    Boss _boss = new Boss("Big deal", 200, 25);
    Hero _hero = new Hero("Meepo", 125, 30);

    static MenuOption GetMenuOption(string input)
    {
        return input?.ToLower().Trim() switch
        {
            "1" or "attack" => MenuOption.Attack,
            "2" or "magic attack" => MenuOption.MagicAttack,
            "3" or "heal" => MenuOption.Heal,
            "0" or "exit" or "exit game" => MenuOption.ExitGame,
            _ => MenuOption.Unknown
        };
    }


    public void Start()
    {
        while (_hero.HP > 0 && _boss.HP > 0)
        {
            _menu.MainMenu();
            string userInput = Console.ReadLine();

            MenuOption choice = GetMenuOption(userInput);

            switch(choice)
            {
                case MenuOption.Attack:
                    _boss.TakeDamage(_hero.Damage);
                    break;

                case MenuOption.MagicAttack:
                    _boss.TakeDamage(_hero.Damage * 2);
                    break;

                case MenuOption.Heal:
                    _hero.Heal();
                    break;

                case MenuOption.ExitGame:
                    Console.WriteLine("Exit....");
                    return;

                case MenuOption.Unknown:
                default:
                    Console.WriteLine("Unknown command");
                    continue;
            }

            if (_boss.HP > 0 && choice != MenuOption.Unknown)
                _hero.TakeDamage(_boss.Damage);
        }

        Console.WriteLine("\n--- Critical damage! Game over! ---");
        if (_hero.HP <= 0)
        {
            _hero.Die();
            Console.WriteLine("You lose... Try again!");
        }
        else if (_boss.HP <= 0)
        {
            _boss.Die();
            Console.WriteLine("Victory! You win!");
        }
    }

}


class Hero: Character
{
    public Hero(string name, int hp, int damage) : base(name, hp, damage)
    {
    }

    public void Heal()
    {
        HP += _heal;

        Console.WriteLine($"{_name} heal +{_heal}! HP: {HP}");
    }
}

class Boss: Character
{
    public Boss(string name, int hp, int damage) : base(name, hp, damage)
    {
    }
}

class Menu
{
    public void MainMenu()
    {
        Console.WriteLine("1 - Attack");
        Console.WriteLine("2 - Magic attack");
        Console.WriteLine("3 - Heal");
        Console.WriteLine("0 - Exit game");
    }


}

abstract class Character
{
    protected string _name;
    protected int _hp;
    protected int _damage;
    protected int _heal = 30;

    public string Name => _name;
    public int Damage => _damage;

    public int HP
    {
        get => _hp;
        set => _hp = value < 0 ? 0 : value; 
    }

    public Character(string name, int hp, int damage)
    {
        _name = name;
        _hp = hp;
        _damage = damage;
    }

    public void TakeDamage(int value)
    {
        if (value < 0) value = 0;

        HP -= value;
        Console.WriteLine($"{_name} take {value} damage! Remained HP: {HP}");
    }

    public void Die()
    {
        Console.WriteLine($"{_name} has fallen!");
        return;
    }
}

class Program
{
    static void Main()
    {   
        Game game = new Game();
        game.Start();
    }
}