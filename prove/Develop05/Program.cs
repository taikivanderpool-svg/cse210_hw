using System;
using System.Collections;

class Program
{
    static void Main(string[] args)
    {
        Menu menu = new Menu();
        string action = "0";

        while (action != "6")
        {
            Console.Write($"""
            You are level {menu.GetLevel()} with {menu.GetEarnedPoints()} points.

            Menu Options:
                1. Create New Goal 
                2. List Goals 
                3. Save Goals 
                4. Load Goals 
                5. Record Event 
                6. Quit
            Select a choice from the menu: 
            """);
            action = Console.ReadLine();

            switch (action)
            {
                case "1":
                    menu.CreateGoal();
                    break;

                case "2":
                    menu.ListGoals();
                    break;
                
                case "3":
                    menu.SaveGoals();
                    break;
                
                case "4":
                    menu.LoadGoals();
                    break;
                
                case "5":
                    menu.RecordEvent();
                    break;
            }
        }
    }
}