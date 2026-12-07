namespace HW11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Задача 4 ---");
            Task4();

            Console.WriteLine("--- Задача 5 ---");
            Task5();

            Console.WriteLine("--- Задача 6 ---");
            Task6();

            Console.WriteLine("--- Задача 7 ---");
            Task7();
        }

        static void Task4()
        {
            GameTimer timer = new GameTimer(3);
            timer.TimeUp += () => Console.WriteLine("Время вышло!");

            timer.Tick();
            timer.Tick();
            timer.Tick();
        }

        static void Task5()
        {
            Weapon weapon = new Weapon();

            weapon.DamageModifier = dmg => dmg * 2;
            Console.WriteLine(weapon.Attack(10)); // 20

            weapon.DamageModifier = dmg => dmg + 5;
            Console.WriteLine(weapon.Attack(10)); // 15
        }

        static void Task6()
        {
            Monster goblin = new Monster("Гоблин", 30);

            goblin.Died += name => Console.WriteLine($"[Лог] Монстр {name} убит");
            goblin.Died += name => Console.WriteLine($"[Опыт] +50 за {name}");

            goblin.TakeDamage(15);
            goblin.TakeDamage(20);
        }

        static List<int> Filter(List<int> numbers, Predicate<int> condition)
        {
            List<int> result = new List<int>();
            foreach (int n in numbers)
            {
                if (condition(n))
                {
                    result.Add(n);
                }
            }
            return result;
        }

        static void Task7()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            List<int> even = Filter(numbers, x => x % 2 == 0);
            Console.WriteLine("Чётные: " + string.Join(", ", even));

            List<int> greaterThanFive = Filter(numbers, x => x > 5);
            Console.WriteLine("Больше 5: " + string.Join(", ", greaterThanFive));
        }
    }

    public class GameTimer
    {
        private int seconds;

        public event Action? TimeUp;

        public GameTimer(int seconds)
        {
            this.seconds = seconds;
        }

        public void Tick()
        {
            seconds--;
            if (seconds == 0)
            {
                TimeUp?.Invoke();
            }
        }
    }

    public class Weapon
    {
        public Func<int, int>? DamageModifier;

        public int Attack(int baseDamage)
        {
            if (DamageModifier != null)
            {
                return DamageModifier(baseDamage);
            }
            return baseDamage;
        }
    }

    public class Monster
    {
        public string Name;
        public int HP;

        public event Action<string>? Died;

        public Monster(string name, int hp)
        {
            Name = name;
            HP = hp;
        }

        public void TakeDamage(int damage)
        {
            if (HP == 0) return;

            HP -= damage;
            if (HP < 0) HP = 0;

            if (HP == 0)
            {
                Died?.Invoke(Name);
            }
        }
    }
}