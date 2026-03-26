using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CoD_Application
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Character henry = new Character();
            henry.Name = "Генрі";
            
            

            this.DataContext = henry;
        }

        public void RollButton_Click(object sender, EventArgs e)
        {
            int currentDicePool = int.Parse(DicePoolInput.Text);
            int currentThreshold = 10;

            if (EightAgainRadio.IsChecked == true)
            {
                currentThreshold = 8;
            }
            else if (NineAgainRadio.IsChecked == true)
            {
                currentThreshold = 9;
            }

            DiceRoller roller = new DiceRoller();

            DiceRoller.RollResult result = roller.RollDice(currentDicePool, currentThreshold);

            string allDiceString = string.Join(", ", result.AllRolls);

            ResultText.Text = $"Кидок Генрі!\nУспіхів: {result.Successes}\nУсі кубики: [{allDiceString}]";
        }
    
        public class DiceRoller
        {
            Random rnd  = new Random();

            public RollResult RollDice(int dicePool, int againThreshhold)
            {
                RollResult finalResult = new RollResult();

                for (int i = 0; i < dicePool; i++)
                {
                    int roll = rnd.Next(1, 11);
                    finalResult.AllRolls.Add(roll);

                    if (roll >= 8)
                    {
                        finalResult.Successes += 1;
                    }

                    while (roll >= againThreshhold)
                    {
                        roll = rnd.Next(1, 11);
                        finalResult.AllRolls.Add(roll);

                        if (roll >= 8)
                        {
                            finalResult.Successes += 1;
                        }
                    }
                }

                return finalResult;
            }

            public class RollResult
            {
                public List<int> AllRolls { get; set; } = new List<int>();

                public int Successes { get; set; } = 0;

            }


        }

        public class Character
        {
            public string Name { get; set; }

            // Змінюємо Dictionary на звичайний List
            public List<Skill> Skills { get; set; }

            public Character()
            {
                // Тепер це просто список навичок. 
                // Тобі не треба писати ключ і значення, просто створюєш навичку!
                Skills = new List<Skill>
        {
            new Skill { Name = "Investigation", Level = 4 },
            new Skill { Name = "Athletics",     Level = 2 },
            new Skill { Name = "Academics",     Level = 3 },
            new Skill { Name = "Computer",      Level = 1 },
            new Skill { Name = "Crafts",        Level = 2 },
            new Skill { Name = "Medicine",      Level = 0 }
            // Додавай сюди хоч усі 24 навички, інтерфейс підлаштується сам!
        };
            }
        }

        public class Skill : INotifyPropertyChanged
        {
            public string Name { get; set; }

            private int _level;
            public int Level
            {
                get => _level;
                set
                {
                    if (_level != value)
                    {
                        _level = value;
                        OnPropertyChanged();
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;
            protected void OnPropertyChanged([CallerMemberName] string name = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}