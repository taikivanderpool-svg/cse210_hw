public class Stats
{
    private int _mammalSurvived = 0;
    private int _reptileSurvived = 0;
    private int _birdSurvived = 0;
    private int _fishSurvived = 0;
    private int _totalHoursPlayed = 0;
    private bool _gameCompleted = false; 

    //base constructor
    public Stats(){}

    //constructor for when loaading a previous save file
    public Stats(int mammal, int reptile, int bird, int fish, int hours, bool completion)
    {
        _mammalSurvived = mammal;
        _reptileSurvived = reptile;
        _birdSurvived = bird;
        _fishSurvived = fish;
        _totalHoursPlayed = hours;
        _gameCompleted = completion;
    }


    public void ResetStats()
    {
        _mammalSurvived = 0;
        _reptileSurvived = 0;
        _birdSurvived = 0;
        _fishSurvived = 0;
        _totalHoursPlayed = 0;
        _gameCompleted = false;
    }

    //set's _gameComplete to false: in other words, all pets have died and the game is over 
    public void GameComplete()
    {
        _gameCompleted = true;
    }
    //displaying the statistics summary 
    public void Display()
    {
        Console.Clear();
        Console.WriteLine($"""
        Mammal survived to: {_mammalSurvived} hours
        Reptile survived to: {_reptileSurvived} hours
        Bird survived to: {_birdSurvived} hours
        Fish survived to: {_fishSurvived} hours
        You have {_totalHoursPlayed} in world hours in this game
        """);
        if (_gameCompleted == false)
        {
            Console.Write("""
            You still have pets alive that you can care for
            
            Press ENTER to continue
            """);
            Console.ReadLine();
            Console.Clear();
        }
        else
        {
            Console.Write("""
            You no longer have any pets to care for in this game
            
            Press ENTER to continue
            """);
            Console.ReadLine();
            Console.Clear();
        }
    }

    //this method returns a string that will be printed to a file 
    //attribute information will be seperated by the characters "(*)"
    public string GetSaveString()
    {
        return $"{_mammalSurvived}(*){_reptileSurvived}(*){_birdSurvived}(*){_fishSurvived}(*){_totalHoursPlayed}(*){_gameCompleted}";
    }

    //these methods increment the corresponding attrubutes by +1 ----v
    public void IncrementMammal(int hours)
    {
        _mammalSurvived += hours;
    }
    public void IncrementReptile(int hours)
    {
        _reptileSurvived += hours;
    }
    public void IncrementBird(int hours)
    {
        _birdSurvived += hours;
    }
    public void IncrementFish(int hours)
    {
        _fishSurvived += hours;
    }
    //-------------------------------------------^

    //adds hours to the total play time
    public void IncrementPlayTime(int hours)
    {
        _totalHoursPlayed += hours;
    }




}