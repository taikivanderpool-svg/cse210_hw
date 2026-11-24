public class SimpleGoal : Goal
{
    //Constructors
    public SimpleGoal(int points, string goal, string description) : 
    base(points, goal, description) {}

    //this constructor will only be used to reinstantiate saved goals when a goal file is 
    //loaded from a previous save.
    public SimpleGoal(int points, string goal, string description, bool completionStatus) : 
    base(points, goal, description, completionStatus) {}


    //Methods 

    //create a string from the information of a goal that will be saved into a file
    //{goal type}!*{points}!*{description}!*{completionStatus}
    // when the goal is loaded "!*" will be the seperator between data points
    public override string GetStringFromClass()
    {
        return $"SimpleGoal!*{GetPoints()}!*{GetName()}!*{GetDescription()}!*{GetCompletionStatus()}";
    }

    public override int UpdateGoal()
    {
        SetComplete(); 
        return GetPoints();
    }
}