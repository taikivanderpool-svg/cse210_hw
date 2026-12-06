


using System.ComponentModel.Design;
using System.Formats.Asn1;
using System.Runtime.CompilerServices;

public class GameScreen
{
    private List<Pet> _pets = [];
    private List<Pet> _alivePets = [];
    private Stats _stats = new Stats();


    public void ResetStats()
    {
        _stats.ResetStats();
    }

    public void PlayGame(bool loading)
    { 
        if (loading == false)
        {
            //clears all of the attributes for when a file is loaded after a previous file was opened
            _pets.Clear();
            _alivePets.Clear();
            _stats.ResetStats();
        
            //instantiating each of the game pets 
            Mammal mammal = new Mammal();
            Reptile reptile = new Reptile();
            Bird bird = new Bird();
            Fish fish = new Fish();

            _pets.Add(mammal);
            _pets.Add(reptile);
            _pets.Add(bird);
            _pets.Add(fish);
            
            _alivePets.Add(mammal);
            _alivePets.Add(reptile);
            _alivePets.Add(bird);
            _alivePets.Add(fish);
        }

        int quit = 1;
        while (quit == 1)
        {

            if (_alivePets.Count() > 0)
            {
                Console.Clear();
                Console.Write($"""
                Please select an action 

                1. Care for pets
                2. Check pets - 1 hour passes
                3. View stats - free action
                4. Close game

                Please enter a menu number: 
                """);

                string selected = Console.ReadLine();

                switch (selected)
                {
                    //feed, water, enrich, or take one of the alive pets to the vet
                    case "1":
                        CareForPet();
                    break;
                    //check the pet's current resources and attributes
                    case "2":
                        CheckPet();
                    break;
                    //view the game file's stats
                    case "3":
                        ViewStats();
                    break;
                    //close the file
                    case "4":
                        quit = 0;
                    break;
                }
            }
            else
            {
                Console.Clear();
                Console.Write($"""
                Please select an action 

                1. View stats 
                2. Close game and quit 

                Enter:
                """);

                string selected = Console.ReadLine(); 

                switch (selected)
                {
                    //feed, water, enrich, or take one of the alive pets to the vet
                    case "1":
                        ViewStats();
                    break;

                    case "2":
                        quit = 0;
                    break;
                }
            }
        }
    }


    public void CareForPet()
    {
        Console.Clear(); 
        Console.WriteLine("""
        Which pet would you like to care for?
        
        """);

        for (int i = 0; i < _alivePets.Count(); i++)
        {
            Console.WriteLine($"{i + 1}. {_alivePets[i].GetPetType()}");
        }
        Console.Write($"""
        {_alivePets.Count() + 1}. Back 

        Please enter a Pet number: 
        """);

        int answer = int.Parse(Console.ReadLine());

        if (answer <= _alivePets.Count)
        {
            ApplyCare(_alivePets[answer - 1]);
        }
        
    }


    public void ApplyCare(Pet pet)
    {
        

            Console.Clear();
            Console.Write("""
            Would you like to 

            1. Feed - 1 hour passes
            2. Water - 1 hour passes
            3. Enrich - 1 hour passes
            4. Take to the vet - 4 hours pass
            5. back

            Please enter a menu number: 
            """);

            string answer = "";
        do
        {
            answer = Console.ReadLine();

                switch (answer)
            {

                case "1": 
                pet.Feed();
                TimePasses(1);
                break;
                case "2":
                pet.Water();
                TimePasses(1);
                break;
                case "3": 
                pet.Enrich();
                TimePasses(1);
                break;
                case "4":
                pet.TakeToVet();
                TimePasses(2);
                break;
                case "5":
                CareForPet();
                break;
            }
            
        } while (!int.TryParse(answer, out int number) || int.Parse(answer) > 5);
    }


        public void CheckPet()
    {
        Console.Clear();
        Console.WriteLine($"Which pet would you like to check?");
        Console.WriteLine("");
        for (int i = 0; i < _alivePets.Count(); i++)
        {
            Console.WriteLine($"{i + 1}. {_alivePets[i].GetPetType()}");
        }
        int answer = int.Parse(Console.ReadLine());

        _alivePets[answer - 1].CheckPets();

        TimePasses(1);
    }


    public void ViewStats()
    {
        _stats.Display();
    }


    public List<string> GetSaveStrings()
    {
        List<string> saveStrings = [];
        saveStrings.Add(_stats.GetSaveString());
        foreach (Pet pet in _pets)
        {
            saveStrings.Add(pet.GetSaveString());
        }

        return saveStrings;
    }


    public void TimePasses(int hours)
    {
        int hoursSurvived = 0;
        int hoursSurvived2 = 10000000;
        foreach (Pet pet in _alivePets)
        {
            hoursSurvived = pet.TimePasses(hours);

            switch (pet.GetPetType())
            {
                case "Mammal":
                _stats.IncrementMammal(hoursSurvived);
                break;
                case "Reptile":
                _stats.IncrementReptile(hoursSurvived);
                break;
                case "Bird":
                _stats.IncrementBird(hoursSurvived);
                break;
                case "Fish":
                _stats.IncrementFish(hoursSurvived);
                break;
            }
            if (hoursSurvived < hoursSurvived2 && _alivePets.Count() == 1)
            {
                hoursSurvived2 = hoursSurvived;
            }
        }
        if (hours > hoursSurvived2)
        _stats.IncrementPlayTime(hours - hoursSurvived2);
        else
        {
            _stats.IncrementPlayTime(hours);
        }
        VerifyPetsHealth();
    }


    public void VerifyPetsHealth()
    {
        foreach (Pet pet in _pets)
        {
            if (pet.GetHealth() <= 0)
            {
                _alivePets.Remove(pet);
            }
        }

        if (_alivePets.Count() <= 0)
        {
            _stats.GameComplete();
        }
    }

    public void LoadPreviousFile(string file)
    {
        _pets.Clear();
        _alivePets.Clear();
        _stats.ResetStats();
        string[] lines = File.ReadAllLines(file); 
        foreach (string line in lines)
        {
            if (line.Contains("(*)"))
            { 
                string[] parts = line.Split("(*)");
                _stats = new Stats(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]), 
                int.Parse(parts[3]), int.Parse(parts[4]), bool.Parse(parts[5]));
            } 
            else
            {
                string[] parts = line.Split("*!");

                switch (parts[0])
                {
                    case "Mammal":
                        Mammal mammal = new Mammal(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]), 
                        int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]));
                        _pets.Add(mammal);
                        if (mammal.GetHealth() > 0)
                        {
                         _alivePets.Add(mammal);   
                        }
                        
                    break; 
                    case "Reptile":
                        Reptile reptile = new Reptile(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]), 
                        int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]));
                        _pets.Add(reptile);
                        if (reptile.GetHealth() > 0)
                        {
                         _alivePets.Add(reptile);   
                        }
                        break;
                    case "Bird":
                        Bird bird = new Bird(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]), 
                        int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]));
                        _pets.Add(bird);
                        if (bird.GetHealth() > 0)
                        {
                         _alivePets.Add(bird);   
                        }
                    break;
                    case "Fish":
                        Fish fish = new Fish(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]), 
                        int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]));
                        _pets.Add(fish);
                        if (fish.GetHealth() > 0)
                        {
                         _alivePets.Add(fish);   
                        }
                    break;
                }
            }
        }
    }
}