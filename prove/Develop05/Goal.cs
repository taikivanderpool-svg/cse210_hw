using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;

public abstract class Goal
{
    //Attributes
    private int _points = 0;
    private string _goalName; 
    private string _goalDescription;
    private bool _isComplete = false;
    


//Constructors
    public Goal(int points, string goal, string description)
    {
        _points = points;
        _goalName = goal;
        _goalDescription = description;
    }

    //this constructor will only be used to reinstantiate saved goals when a goal file is 
    //loaded from a previous save.
    public Goal(int points, string goal, string description, bool completionStatus)
    {
        _points = points;
        _goalName = goal;
        _goalDescription = description;
        _isComplete = completionStatus;
    }



    //Methods

        //getter
    public int GetPoints()
    {
        return _points;
    }

        //getter
    public string GetName()
    {
        return _goalName;
    }

        //getter
    public string GetDescription()
    {
        return _goalDescription;
    }

        //getter
    public bool GetCompletionStatus()
    {
        return _isComplete;
    }

        //setter
    public void SetComplete()
    {
        _isComplete = true;
    }


    //method to get a string with goal information to be displayed to the console
    public virtual string GetDisplayString()
    {
        string trueOrFalse = " ";
        if (_isComplete == true)
        {
            trueOrFalse = "X";
        }
        return $"[{trueOrFalse}] {_goalName} ({_goalDescription})";
    }

    //create a string from the information of a goal that will be saved into a file
    public abstract string GetStringFromClass();

    //updates a goal when the user has completed a task 
    public abstract int UpdateGoal();

}