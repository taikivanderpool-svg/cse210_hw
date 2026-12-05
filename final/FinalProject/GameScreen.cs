


using System.ComponentModel.Design;

public class GameScreen
{
    private List<Pet> _pets = [];
    private List<Pet> _alivePets = [];
    private Stats _stats = new Stats();


    public void PlayGame()
    {
        int quit = 1;
        while (quit == 1)
        {

            if (_alivePets.Count() > 0)
            {
                Console.Clear();
                Console.Write($"""
                Please select an action 

                1. Care for pets 
                2. Check pets (1 hour progression)
                3. View stats 
                4. Close game and quit 

                Enter:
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
                    //save the game and close the file
                    case "4":
                        SaveAndQuit();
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
                        SaveAndQuit();
                    break;
                }
            }
        }
    }


    public void CareForPet()
    {
        
    }


        public void CheckPet()
    {
        Console.Clear();
        Console.WriteLine($"Which pet would you like to check?");
        Console.WriteLine("");
        for (int i = 0; i < _alivePets.Count(); i++)
        {
            Console.WriteLine($"{i + 1}. {_alivePets[i].GetName()}");
        }
        int answer = int.Parse(Console.ReadLine());

        _alivePets[answer - 1].CheckPets();

        TimePasses(1);
    }


    public void ViewStats()
    {
        _stats.Display();
    }


    public void SaveAndQuit()
    {
        
    }


    public void TimePasses(int hours)
    {
        foreach (Pet pet in _alivePets)
        {
            int hoursSurvived = pet.TimePasses(hours);

            switch (pet.GetName())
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

            if (hoursSurvived < hours)
            {
                _stats.IncrementPlayTime(hours - hoursSurvived);
            } 
            else
            {
                _stats.IncrementPlayTime(hours);
            }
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
    }
}