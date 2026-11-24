public class OnGoingGoal : Goal
{
    //Attributes 
    private int _timesCompleted = 0;
    //Constructors
    public OnGoingGoal(int points, string goal, string description) : 
    base(points, goal, description) {}

    //this constructor will only be used to reinstantiate saved goals when a goal file is 
    //loaded from a previous save.
    public OnGoingGoal(int points, string goal, string description, int timesCompleted) : 
    base(points, goal, description)
    {
        _timesCompleted = timesCompleted;
    }


    //methods 
        //method to get a string with goal information to be displayed to the console
    public override string GetDisplayString()
    {
        return $"[{_timesCompleted}] {GetName()} ({GetDescription()}) -- You have completed the Eternal Goal {_timesCompleted} times.";
    }

    //create a string from the information of a goal that will be saved into a file
    public override string GetStringFromClass()
    {
        return $"OnGoingGoal!*{GetPoints()}!*{GetName()}!*{GetDescription()}!*{_timesCompleted}";
    }

    public override int UpdateGoal()
    {
        _timesCompleted ++;
        return GetPoints();
    }

}