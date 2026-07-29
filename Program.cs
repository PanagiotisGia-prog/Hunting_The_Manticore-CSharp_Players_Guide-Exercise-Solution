using Spectre.Console;

namespace HuntingTheManticore
{
    internal class Program
    {
        /*
        These global variables track the Manticore's and city's health,
        as well as the cannon's damage and attack type.
        */
        static readonly int manticoreHealth = 10;
        static readonly int cityHealth = 15;

        static int cityCurrentHealth = cityHealth;
        static int manticoreCurrentHealth = manticoreHealth;

        static readonly string[] cannonAttackTypes = ["Normal", "Electric", "Fire", "Flaming-Thunder"];
        static int cannonShoot = 0;
        static int damage = 1;
        static string type = cannonAttackTypes[0];

        public static void Main(string[] _)
        {
            Random random = new Random();
            int airshipDistance = random.Next(0, 101); // The airship distance is chosen randomly from 0 to 100.

            BattleInit(airshipDistance: airshipDistance);
            
            // We check whether the city or the Manticore has reached zero health and display the appropriate ending message.
            if (manticoreCurrentHealth <= 0)
            {
                var victoryMsg = new Table()
                .AddColumn("[#00FFAF]True/Good Ending: The Manticore has been destroyed! The city of Consolas has been saved![/]");
                victoryMsg.Border(TableBorder.Double);
                AnsiConsole.Write(victoryMsg);
            }
            else
            {
                var defeatMsg = new Table()
                .AddColumn("[#FF875F]BAD Ending: The city of Consolas has been destroyed! The Uncoded One has won![/]");
                defeatMsg.Border(TableBorder.Double);
                AnsiConsole.Write(defeatMsg);
            }
        }

        /// <summary>
        /// Initializes the battle loop and displays the opening game information.
        /// </summary>
        /// <param name="airshipDistance">The randomly chosen distance of the airship.</param>
        static void BattleInit(int airshipDistance)
        {
            int round = 1;

            AnsiConsole.MarkupLine("[#00FFFF]Welcome General! The troops and the cannon are ready for the upcoming battle![/]");

            string cityGeneral = AnsiConsole.Ask<string>("[#00FFFF]Enter your name in order for the troops to know how to call you![/]");

            Console.Clear();

            var header = new Table()
            .AddColumn("[#008080]The Manticore has been stationed somewhere secretly from the city of Consolas. You need to destroy it![/]")
            .AddRow($"[#008080]General {cityGeneral} we await your orders![/]");
            header.Border(TableBorder.Rounded);
            header.BorderColor(Color.DarkSeaGreen);
            AnsiConsole.Write(header);

            while (cityCurrentHealth > 0) // This loop keeps the game running until the city's health reaches zero.
            {
                var table = new Table()
                .AddColumn("[#AF00D7]STATUS[/]")
                .AddColumn($"[#8700AF]Round: {round}[/]")
                .AddRow("[#00D7AF]City:[/]", $"[#00FF00]{cityCurrentHealth}/{cityHealth}[/]")
                .AddRow("[#D70000]Manticore:[/]", $"[#FF8700]{manticoreCurrentHealth}/{manticoreHealth}[/]");
                table.Border(TableBorder.Heavy);
                table.BorderColor(Color.Gold1);
                AnsiConsole.Write(table);

                CannonAttack(currentRound: round);
                
                var orders = new Table()
                .AddColumn($"[#FF00D7]The cannon is expected to deal {damage} damage with {type} blast this round![/]");
                orders.Border(TableBorder.Rounded);
                AnsiConsole.Write(orders);

                string? canonRange = AnsiConsole.Ask<string>("[#008080]Enter your desired cannon range:[/]");

                AnsiConsole.Status()
                    .Start("Reviewing orders...", ctx =>
                        {
                            Thread.Sleep(1500);
                        });

                try
                {
                    cannonShoot = Convert.ToInt32(canonRange);
                }
                catch(FormatException)
                {
                    var invalidOrders = new Table()
                    .AddColumn("[#008080]Unclear instructions sir! You need to enter a whole number! Press any button to restart your action![/]");
                    invalidOrders.Border(TableBorder.Rounded);
                    AnsiConsole.Write(invalidOrders);
                    Console.ReadKey(true);
                    Console.Clear();
                    continue;
                }


                if (cannonShoot > 100 || cannonShoot < 0)
                {
                    var invalidOrders = new Table()
                    .AddColumn("[#008080]General please select from the ranges of 0 to 100 only! Press any button to restart your action![/]");
                    invalidOrders.Border(TableBorder.Rounded);
                    AnsiConsole.Write(invalidOrders);
                    Console.ReadKey(true);
                    Console.Clear();
                    continue;
                }
                else
                {
                    BattleReport(airship: airshipDistance);
                }

                if (manticoreCurrentHealth <= 0) // If the Manticore's health reaches zero first, the loop ends.
                    return;

                cityCurrentHealth -= 1;
                round++;
            }
        }

        /// <summary>
        /// Calculates the cannon damage and updates the attack type for the current round.
        /// </summary>
        /// <param name="currentRound">The current round number.</param>
        /// <returns>The damage dealt by the cannon this round.</returns>
        static int CannonAttack(int currentRound)
        {
            if (currentRound % 3 == 0 && currentRound % 5 == 0)
            {
                damage = 10;
                type = cannonAttackTypes[3];
            }
            else if (currentRound % 3 == 0)
            {
                damage = 3;
                type = cannonAttackTypes[1];
            }
            else if (currentRound % 5 == 0)
            {
                damage = 3;
                type = cannonAttackTypes[2];
            }
            else
            {
                damage = 1;
                type = cannonAttackTypes[0];
            }

            return damage;
        }

        /// <summary>
        /// Compares the cannon's chosen range with the airship's distance and determines whether the attack hit, fell short, or overshot.
        /// </summary>
        /// <param name="airship">The hidden distance of the airship.</param>
        static void BattleReport(int airship)
        {
            if (cannonShoot > airship)
                AnsiConsole.MarkupLine("[#FF0000]The attack OVERSHOT the target![/]");
            else if (cannonShoot < airship)
                AnsiConsole.MarkupLine("[#5F87FF]The attack FELL SHORT of the target![/]");
            else
            {
                AnsiConsole.MarkupLine("[#87FF00]The attack was a DIRECT HIT![/]");
                manticoreCurrentHealth -= damage;
            }
        }
    }
}