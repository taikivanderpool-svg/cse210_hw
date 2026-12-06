


public class Bird : Pet
{
    // base constructor 
    public Bird() : base()
    {
        _petType = "Bird";
        _foodDecayRate = 20;
        _waterDecayRate = 15;
        _enrichmentDecayRate = 25;
    }

    //constructor meant for when the class is rebuilt from a previous save file
    public Bird(string type, int health, int food, int water, int enrichment, int foodDecay, 
    int waterDecay, int enrichmentDecay) : 
    base (type, health, food, water, enrichment, foodDecay, waterDecay, enrichmentDecay)
    {}



public override void Feed() {
    _foodResource += 80; 
    _enrichmentResource += 20;
    _waterResource -= 3;
    if (_foodResource > 100)
        {
            _foodResource = 100;
        }
    
    _foodDecayRate = 20;
}
public override void Water() {
    _waterResource += 70; 
    _enrichmentResource += 10;
    if (_waterResource > 100)
        {
            _waterResource = 100;
        }
    
    _waterDecayRate = 1;
}
public override void Enrich() {
    _enrichmentResource += 80; 
    if (_enrichmentResource > 100)
        {
            _enrichmentResource = 100;
        }
    
    _enrichmentDecayRate = 25;
    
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