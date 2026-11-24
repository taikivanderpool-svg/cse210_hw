using System.Collections;
using System.Globalization;

public class Menu
{
    //Attributes
    private int _earnedPoints = 0;
    private List<Goal> _goals = []; 
    private int _level = 0;


    //Getter 
    public int GetEarnedPoints()
    {
        return _earnedPoints;
    }

    public int GetLevel()
    {
        return _level;
    }

    //Methods
    //creates a new goal of the specified type
    public void CreateGoal()
    {
        //gives the user options for which goal to set
        Console.Write("""
        The types of goals are: 
            1. Simple Goal 
            2. Enternal Goal 
            3. Checklist Goal 
        Which type of goal would you like to create? 
        """);
        string answer = Console.ReadLine();

        //gets information commonly required for all goals
        Console.Write("What is the name of your goal? ");
        string  goalName = Console.ReadLine();

        Console.Write("Give a short description of your goal. ");
        string description = Console.ReadLine();

        Console.Write("what is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        //gets the rest of the required information based on the selected goal 
        //and instantiates the goal and adds it to the list _goals
        switch (answer)
        {
            case "1":
            //simple goal
                _goals.Add(new SimpleGoal(points, goalName, description));
                break;

            case "2":
            //ongoing goal
                _goals.Add(new OnGoingGoal(points, goalName, description));
                break;
            
            case "3":
            //checklist goal
                //getting additional information for the checklist goal
                Console.Write("How many times do you need to do this goal for a bonus?");
                int timesToBeCompleted = int.Parse(Console.ReadLine());

                Console.Write($"What is the bonus for accomplishing it {timesToBeCompleted} times?");
                int bonusPoints = int.Parse(Console.ReadLine());

                _goals.Add(new CheckListGoal(points, goalName, description, 
                timesToBeCompleted, bonusPoints));
                break;
        }
    }

    //listing out all of the current goals
    public void ListGoals()
    {
        Console.WriteLine("""
        Your goals are: 

        """);

        int i = 1;
        foreach(Goal goal in _goals)
        {
            Console.WriteLine($"{i}. {goal.GetDisplayString()}");
            i++;
        }
        Console.WriteLine("");
    }


    //saving a goals session into a file
    public void SaveGoals()
    {
        Console.Write("what is the file name of the goal file?");
        string fileName = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine($"{_earnedPoints}@*{_level}");

            foreach(Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringFromClass());
            }
        }
    }


    //loading a save file of a previous goals session 
    public void LoadGoals()
    {
        Console.Write("what is the file name of the goal file?");
        string fileName = Console.ReadLine();

        string[] lines = System.IO.File.ReadAllLines(fileName);

        //resetting the current Menu class
        _goals.Clear();
        //loading each goal in the file 
        foreach (string line in lines)
        {
            //this if sets the earned points
            if (!line.Contains("!*"))
            {
                string[] splitLines = line.Split("@*");

                _earnedPoints = int.Parse(splitLines[0]);
                _level = int.Parse(splitLines[1]);
            }
            //this else loads the rest of the goals
            else
            {
                string[] parts = line.Split("!*");
                string goalType = parts[0];


                if (goalType == "SimpleGoal")
                {
                    _goals.Add(new SimpleGoal(int.Parse(parts[1]), parts[2], parts[3], bool.Parse(parts[4])));
                }
                else if (goalType == "OnGoingGoal")
                {
                    _goals.Add(new OnGoingGoal(int.Parse(parts[1]), parts[2], parts[3], int.Parse(parts[4])));
                }
                else if (goalType == "CheckListGoal")
                {
                    _goals.Add(new CheckListGoal(int.Parse(parts[1]), parts[2], parts[3], bool.Parse(parts[4]), 
                        int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7])));
                }
                // switch (goalType)
                // {
                //     case "SimpleGoal":
                //         _goals.Add(new SimpleGoal(int.Parse(parts[1]), parts[2], parts[3], bool.Parse(parts[4])));
                //         return;

                //     case "OnGoingGoal":
                //         _goals.Add(new OnGoingGoal(int.Parse(parts[1]), parts[2], parts[3], int.Parse(parts[4])));

                //         return;

                //     case "CheckListGoal":
                //         _goals.Add(new CheckListGoal(int.Parse(parts[1]), parts[2], parts[3], bool.Parse(parts[4]), 
                //         int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7])));
                //         return;
                // };
            };
        };
    }


    //updates a goal or marks an iteration of a goal complete
    public void RecordEvent()
    {
        Console.WriteLine("Which event woud you like to record an event for?");
        int i = 1;
        int j = 0;
        List<int> indexes= [];
        foreach(Goal goal in _goals)
        {
            if (goal.GetCompletionStatus() == false)
            {
                Console.WriteLine($"{i}. {goal.GetDisplayString()}");
                i++;
                indexes.Add(j);
            }
            j ++;
        }
        int index = int.Parse(Console.ReadLine());
        Goal selectedGoal = _goals[indexes[index - 1]];

        int newPoints = selectedGoal.UpdateGoal();
        _earnedPoints += newPoints;
        Console.WriteLine($"You have earned {newPoints} points.");

        if (CheckLevelUp(_level, newPoints, _earnedPoints))
        {
            _level ++; 
            Console.WriteLine($"""
            Congradulations! You've leveled up!
            You are now level {_level}
            """);
        }
    }


    //checks if the user levels up
    private bool CheckLevelUp(int level, int pointIncrease, int earnedPoints)
    {
        int levelThreshold = 10 * level * level + 30;

        if (earnedPoints - pointIncrease < levelThreshold && earnedPoints >= levelThreshold)
        {
            return true;
        }
        else
        {
            return false;
        };
    }

}