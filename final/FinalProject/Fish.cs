


public class Fish : Pet
{
    // base constructor 
    public Fish() : base()
    {
        _petType = "Fish";
        _foodDecayRate = 3;
        _waterDecayRate = 1;
        _enrichmentDecayRate = 5;
    }

    //constructor meant for when the class is rebuilt from a previous save file
    public Fish(string type, int health, int food, int water, int enrichment, int foodDecay, 
    int waterDecay, int enrichmentDecay) : 
    base (type, health, food, water, enrichment, foodDecay, waterDecay, enrichmentDecay)
    {}



public override void Feed() {
    _foodResource += 30; 
    _enrichmentResource += 1;
    if (_foodResource > 100)
        {
            _foodResource = 100;
        }
    
    _foodDecayRate = 3;
}
public override void Water() {
    _waterResource += 45; 
    if (_waterResource > 100)
        {
            _waterResource = 100;
        }
    
    _waterDecayRate = 1;
}
public override void Enrich() {
    _enrichmentResource += 60; 
    if (_enrichmentResource > 100)
        {
            _enrichmentResource = 100;
        }
    
    _enrichmentDecayRate = 5;
    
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