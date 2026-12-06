using System; 
using System.IO;

public class Menu
{
    private GameScreen _gameScreen = new GameScreen(); 
    private string _fileName; 


    public void NewGame()
    {
        Console.Clear();
        Console.Write($"""
        What would you like to name this new file? 
        -
        """);
        _fileName = Console.ReadLine();

        //if the file already exists, give the user 3 options on what to do with it
        if (File.Exists(_fileName))
        {
            Console.WriteLine($"""
            It looks like you already have a game save named {_fileName}. 
            
            Would you like to: 
            1. Open the save file 
            2. Delete the file 
            3. Overwrite the file and start
            4. Go back

            Please enter an menu number: 
            """);
            string answer = Console.ReadLine();

            switch(answer)
            {
                case "1":
                    _gameScreen.LoadPreviousFile(_fileName);
                    _gameScreen.PlayGame(true);
                    SaveAndQuit();
                break; 
                case "2": 
                    File.Delete(_fileName);
                    Console.Write($"""
                    Deleting File {_fileName}
                    Please wait a moment 
                    """);
                    DisplaySpinner(4);
                break;
                case "3":
                    File.Delete(_fileName);
                    Console.WriteLine($"Joining {_fileName}");
                    DisplaySpinner(3);
                    _gameScreen.ResetStats();
                    _gameScreen.PlayGame(false); 
                    SaveAndQuit();
                break;
            }
        } 
        else 
        {
            _gameScreen.PlayGame(false);
            SaveAndQuit();
        }
    }

    public void LoadGame()
    {
        Console.Clear();
        Console.Write($"""
        What is the name of the file you would like to load? 
        -
        """); 
        _fileName = Console.ReadLine();
        if (File.Exists(_fileName))
        {
            _gameScreen.LoadPreviousFile(_fileName);
            _gameScreen.PlayGame(true);
            SaveAndQuit();
        } 
        else
        {
        Console.WriteLine($"""
            It looks like you do not have a game save named {_fileName}. 
            
            Would you like to: 
            1. Create {_fileName} as a new game file
            2. Go back

            Please enter an menu number: 
            """);
            string answer = Console.ReadLine();

            switch(answer)
            {
                case "1":
                    Console.WriteLine($"Creating new file {_fileName}");
                    Console.WriteLine($"Joining {_fileName}");
                    DisplaySpinner(4);
                    Console.Clear();
                    _gameScreen.PlayGame(true);
                    SaveAndQuit();
                break; 
            }
        }
    } 

    public void SaveAndQuit()
    {
        List<string> saveStrings = _gameScreen.GetSaveStrings();
       
       
        using StreamWriter file = new StreamWriter(_fileName, false);
        
        foreach (string line in saveStrings)
        {
            file.WriteLine(line);
        }
    }


        public void DisplaySpinner(int seconds)
    {
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        DateTime currentTime = DateTime.Now;
        List<string> list = ["|", "/", "-", "\\"];
        int counter = 0;
        while (currentTime < endTime)
        {
            if (counter > 3)
            {
                counter = 0;
            }
            Console.Write(list[counter]);
            Thread.Sleep(500);
            Console.Write("\b \b");
            currentTime = DateTime.Now;
            counter ++;
        }
    }

}