using System.Security.Cryptography.X509Certificates;

public class CheckListGoal : Goal
{
    //Attributes 
    private int _timesToBeCompleted;
    private int _completionBonusPoints;
    private int _timesCompleted = 0;

    //Constructors
    public CheckListGoal(int points, string goal, string description, int toBeCompletedNumber, 
    int completionBonus) : 
    base(points, goal, description)
    {
        _timesToBeCompleted = toBeCompletedNumber;
        _completionBonusPoints = completionBonus;
    }

    //this constructor will only be used to reinstantiate saved goals when a goal file is 
    //loaded from a previous save.
    public CheckListGoal(int points, string goal, string description, bool completionStatus, 
    int toBeCompletedNumber, int completionBonus, int timesCompleted) : 
    base(points, goal, description, completionStatus)
    {
        _timesToBeCompleted = toBeCompletedNumber;
        _completionBonusPoints = completionBonus;
        _timesCompleted = timesCompleted;
    }


    //methods 
        //method to get a string with goal information to be displayed to the console
    public override string GetDisplayString()
    {
        string isCompleted = " ";
        if (GetCompletionStatus() == true)
        {
            isCompleted = "X";
        }
        return $"[{isCompleted}] {GetName()} ({GetDescription()}) -- Currently completed {_timesCompleted}/{_timesToBeCompleted} times.]";
    }

    //create a string from the information of a goal that will be saved into a file
    public override string GetStringFromClass()
    {
        return $"CheckListGoal!*{GetPoints()}!*{GetName()}!*{GetDescription()}!*{GetCompletionStatus()}!*{_timesToBeCompleted}!*{_completionBonusPoints}!*{_timesCompleted}";
    }

    public override int UpdateGoal()
    {
        int points = GetPoints();
        if (_timesCompleted < _timesToBeCompleted)
        {
            _timesCompleted ++;

            if (_timesCompleted == _timesToBeCompleted)
            {
                points += _completionBonusPoints;
                SetComplete();
            }
        }

        return points;
    }
}