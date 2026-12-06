


public class Mammal : Pet
{
    // base constructor 
    public Mammal() : base()
    {
        _petType = "Mammal";
        _foodDecayRate = 15;
        _waterDecayRate = 20;
        _enrichmentDecayRate = 15;
    }

    //constructor meant for when the class is rebuilt from a previous save file
    public Mammal(string type, int health, int food, int water, int enrichment, int foodDecay, 
    int waterDecay, int enrichmentDecay) : 
    base (type, health, food, water, enrichment, foodDecay, waterDecay, enrichmentDecay)
    {}



public override void Feed() {
    _foodResource += 70; 
    _waterResource -= 3;
    if (_foodResource > 100)
        {
            _foodResource = 100;
        }
    
    _foodDecayRate = 15;
    
}
public override void Water() {
    _waterResource += 70; 
    if (_waterResource > 100)
        {
            _waterResource = 100;
        }
    
    _waterDecayRate = 20;
}
public override void Enrich() {
    _enrichmentResource += 70; 
    _waterResource -= 5; 
    _foodResource -= 4;
    if (_enrichmentResource > 100)
        {
            _enrichmentResource = 100;
        }
    
    _enrichmentDecayRate = 15;
    
}
public override void CheckPets() {
    Console.Clear();
    Console.Write($"""
    Your {_petType} has: 
    Health score: {_healthScore}
    Food score: {_foodResource} - Hunger score: {_foodDecayRate}
    Water score: {_waterResource} - Thirst score: {_waterDecayRate}
    Enrichment score: {_enrichmentResource} - Boredom score: {_enrichmentDecayRate}

    Press Enter to continue: 
    """);
    Console.ReadLine();
}

}