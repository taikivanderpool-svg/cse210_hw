


public class Mammal : Pet
{


    // base constructor 
    Mammal() : base()
    {
        _name = "mammal";
        _foodDecayRate = 15;
        _waterDecayRate = 20;
        _enrichmentDecayRate = 15;
    }

    //constructor meant for when the class is rebuilt from a previous save file
    public Mammal(string name, int health, int food, int water, int enrichment, int foodDecay, 
    int waterDecay, int enrichmentDecay) : 
    base (name, health, food, water, enrichment, foodDecay, waterDecay, enrichmentDecay)
    {}



public override void Feed() {

}
public override void Water() {

}
public override void Enrich() {

}
public override void CheckPets() {

}
//this method returns a string that will be printed to a file 
//attribute information will be seperated by the characters "(*)"
public override string GetSaveString() {
    return "";
}
}