using System;
using System.Reflection.Metadata;

class Program
{
    static void Main(string[] args)
    {
        Menu menu = new Menu();
        Console.Write("""
        
        Welcome to the Possibly Frustrating Pet Simulator. 
        In this simulation you will have to take care of 4 pets.

        I have absolutley no idea what any of these things are so...
        Here, you can have these.

        """);

        Console.Write("Press Enter to continue: ");
        Console.ReadLine(); 

        Console.WriteLine("""

        Here you go. 
        
        """);
        Thread.Sleep(100);
        Console.WriteLine("+1 Mammal");
        Thread.Sleep(50);
        Console.WriteLine("+1 Reptile");
        Thread.Sleep(50);
        Console.WriteLine("+1 Bird");
        Thread.Sleep(50);
        Console.WriteLine("+1 Fish");

        Console.Write("Press Enter to continue: ");
        Console.ReadLine();

        Console.WriteLine("""
        
        Oh yea, by the way. For some reason these things experience time differently
        for some reason and die super quickley if their needs aren't met so you're 
        going to need to give them pretty much constant care and attention. 

        Welp, bye.

        """);

        Console.Write("Press Enter to continue: ");
        Console.ReadLine(); 

        Console.Clear(); 
        
        int quit = 1;
        while (quit == 1)
        {
        Console.Write("""
            What would you like to do? 

            1. New game 
            2. Load game 
            3. Quit

            Please enter a menu number: 
            """);
            
            string answer = Console.ReadLine(); 

            switch (answer)
            {
                case "1": 
                menu.NewGame();
                break;
                case "2": 
                menu.LoadGame();
                break;
                case "3":
                quit = 0;
                break;
            }   
            Console.Clear();
        }

    }

}