namespace Football.Sim;

public class Play
{
    private Random _random = new Random();
    public (bool, int, bool) Simulate(Team offense, Team defense, int down, int yardsToGo, int yardNumber)
    {
        //var offenseFormation = offense.ChooseOffensiveFormation();
        //var defenseFormation = offense.ChooseDefenseFormation();
        if (down == 3)
        {
            //if (yardsToGo )
            int choice = _random.Pick(new Dictionary<int, double> 
            {
                { 2, 45 }, // Punt
                { 1, 6.25 }, // Go for it
                { 0, 35 } // Field Goal
            });
        }

        int num = _random.Pick(new Dictionary<int, double> 
        { // TODO: Enum
            { 9, 0.01 }, // Turnover by Touchback
            { 8, 0.01 }, // Safety
            { 7, 1.25 }, // Turnover on downs
            { 6, 0.25 }, // Interception
            { 5, 0.25 }, // Fumble
            { 4, 10 }, // Punt 6.25
            { 3, 6.25 }, // Touchdown with two points
            { 2, 45 }, // Touchdown with extra point
            { 1, 6.25 }, // Touchdown with no conversion
            { 0, 35 } // Field Goal
        });

        return (true, 0, true);
    }
}
