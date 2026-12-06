
public abstract class Pet
{
    protected string _petType = "";
    protected int _healthScore = 100;
    protected int _foodResource = 100;
    protected int _waterResource = 100;
    protected int _enrichmentResource = 100;
    protected int _foodDecayRate;
    protected int _waterDecayRate;
    protected int _enrichmentDecayRate;

    //base contructor
    public Pet() {}
    //constructor meant for when the class is rebuilt from a previous save file
    public Pet(string type, int health, int food, int water, int enrichment, int foodDecay, 
    int waterDecay, int enrichmentDecay)
    {
    _petType = type;
    _healthScore = health;
    _foodResource = food;
    _waterResource = water;
    _enrichmentResource = enrichment;
    _foodDecayRate = foodDecay;
    _waterDecayRate = waterDecay;
    _enrichmentDecayRate = enrichmentDecay;
    }


    //method to edit/update all Pet attributes according to an int number of hours passed. 
    // takes in an int argument for 
    public int TimePasses(int hours)
    {
        int survived = 0;
        //checks the state of each resource and augments the decay rates accordingly
        //for the food resource
        if (_foodResource < 30)
        {
            _foodDecayRate += 7;
        } else if (_foodDecayRate < 50)
        {
            _foodDecayRate += 3;
        }
        //for the water resource
        if (_waterResource < 30)
        {
            _waterDecayRate += 7;
        } else if (_waterDecayRate < 50)
        {
            _waterDecayRate += 3;
        }
        //for the enrichment resource
        if (_enrichmentResource < 30)
        {
            _enrichmentDecayRate += 7;
        } else if (_enrichmentDecayRate < 50)
        {
            _enrichmentDecayRate += 4;
        }

        //for each hour that passess, subtract the decay rate for each resource from each resource
        for (int i = 0; i < hours ; i++){
            //for each point of decay for an hour's unit of decay, if the decaying resource is 0
            //subtract that point of decay from the health score instead
            for (int j = 0; j < _foodDecayRate; j++)
            {
                if (_foodResource <= 0)
                {
                    _healthScore -= 1;
                } 
                else
                {
                    _foodResource -= 1;
                }
            }
            //for each point of decay for an hour's unit of decay, if the decaying resource is 0
            //subtract that point of decay from the health score instead
            for (int j = 0; j < _waterDecayRate; j++)
            {
                if (_waterResource <= 0)
                {
                    _healthScore -= 1;
                } 
                else
                {
                    _waterResource -= 1;
                }
            }
            //for each point of decay for an hour's unit of decay, if the decaying resource is 0
            //subtract that point of decay from the health score instead
            for (int j = 0; j < _enrichmentDecayRate; j++)
            {
                if (_enrichmentResource <= 0)
                {
                    _healthScore -= 1;
                } 
                else
                {
                    _enrichmentResource -= 1;
                }
            }

            //The pet's health just naturally goes down 1/hour as time passes
            _healthScore -= 1;

            //if the pet's health is above 0, +1 to the Pet's survival time
            if (_healthScore > 0)
            {
                survived ++;
            }
        }
        return survived;
    }

    //this method returns a string that will be printed to a file 
    //attribute information will be seperated by the characters "*!"
    public string GetSaveString() {
    return $"{_petType}*!{_healthScore}*!{_foodResource}*!{_waterResource}*!{_enrichmentResource}*!{_foodDecayRate}*!{_waterDecayRate}*!{_enrichmentDecayRate}";
    }

    public void TakeToVet()
    {
        _healthScore += 50;
        if (_healthScore > 100)
        {
            _healthScore = 100;
        }

        TimePasses(4);
    }


    public string GetPetType()
    {
        return _petType;
    } 

    public int GetHealth()
    {
        return _healthScore;
    }


    //These methods replenish their respective resource scores up to a cap of 100 -v
    public abstract void Feed();
    public abstract void Water();
    public abstract void Enrich();
    //-------------------------------------------^

    //this method prints a resource and decay rates summary to the console
    public abstract void CheckPets(); 



}

