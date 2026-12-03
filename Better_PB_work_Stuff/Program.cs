using System.Media;
using ForgottenApp;

namespace Better_PB_work_Stuff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Room room1 = new Room(RoomGenerator.Room1Generate());
            Room room2 = new Room(RoomGenerator.Room2Generate());
            Room room3 = new Room(RoomGenerator.Room3Generate());
            Player player = new Player("j;7");
            SoundPlayer Music = new SoundPlayer("core.wav");
            Random rnd = new Random();
            bool controlling = true;
            bool music = true;
            int plantedFarmlandCount = 330;
            int plantedFarmlandCount2 = 136;
            int plantedFarmlandCount3 = 350;
            int roomNum = 1;
            Visual.Allignment();
            ConsoleKey input = Console.ReadKey(true).Key; 
            Music.PlayLooping();
            while (controlling)
            {
                switch (roomNum)
                {
                    case 1:
                        Visual.Room(room1, player.Tile, plantedFarmlandCount);
                        input = Console.ReadKey(true).Key;
                        switch (input)
                        {
                            case ConsoleKey.W or ConsoleKey.UpArrow:
                                player.Move('N', room1);
                                break;
                            case ConsoleKey.S or ConsoleKey.DownArrow:
                                player.Move('S', room1);
                                break;
                            case ConsoleKey.A or ConsoleKey.LeftArrow:
                                player.Move('W', room1);
                                break;
                            case ConsoleKey.D or ConsoleKey.RightArrow:
                                player.Move('E', room1);
                                if (player.Tile == "j;49")
                                {
                                    foreach (Tile t in room1.Tiles)
                                    {
                                        if (t.Id == "j;49")
                                        {
                                            if (t.IsDoorOpen == true)
                                            {
                                                roomNum++;
                                                player.Tile = "j;5";
                                            }
                                            else
                                            {
                                                player.Tile = "j;48";
                                            }
                                        }
                                    }
                                }
                                break;
                            case ConsoleKey.Escape:
                                Environment.Exit(0);
                                break;
                            case ConsoleKey.G:
                                if (music)
                                {
                                    Music.Stop();
                                    music = false;
                                }
                                else
                                {
                                    Music.PlayLooping();
                                    music = true;
                                }
                                break;
                        }
                        foreach (Tile t in room1.Tiles)
                        {
                            if (t.Id == player.Tile)
                            {
                                plantedFarmlandCount -= t.Plant();
                            }
                        }
                        if (plantedFarmlandCount == 0)
                        {
                            foreach (Tile t in room1.Tiles)
                            {
                                if (t.Id == "j;49")
                                {
                                    t.DoorOpen();
                                }
                            }
                        }
                        break;
                    case 2:
                        Visual.Room(room2, player.Tile, plantedFarmlandCount2);
                        input = Console.ReadKey(true).Key;
                        switch (input)
                        {
                            case ConsoleKey.W or ConsoleKey.UpArrow:
                                player.Move('N', room2);
                                break;
                            case ConsoleKey.S or ConsoleKey.DownArrow:
                                player.Move('S', room2);
                                break;
                            case ConsoleKey.A or ConsoleKey.LeftArrow:
                                player.Move('W', room2);
                                if (player.Tile == "j;4")
                                {
                                    foreach (Tile t in room2.Tiles)
                                    {
                                        if (t.Id == "j;4")
                                        {
                                            if (t.IsDoorOpen == true)
                                            {
                                                roomNum--;
                                                player.Tile = "j;48";
                                            }
                                            else
                                            {
                                                player.Tile = "j;5";
                                            }
                                        }
                                    }
                                }
                                break;
                            case ConsoleKey.D or ConsoleKey.RightArrow:
                                player.Move('E', room2);
                                if (player.Tile == "j;49")
                                {
                                    foreach (Tile t in room2.Tiles)
                                    {
                                        if (t.Id == "j;49")
                                        {
                                            if (t.IsDoorOpen == true)
                                            {
                                                roomNum++;
                                                player.Tile = "j;2";
                                                if (rnd.Next(0, 101) == 66)
                                                {
                                                    Music.Stop();
                                                    ForgottenMan.EndOfProgram();
                                                }
                                            }
                                            else
                                            {
                                                player.Tile = "j;48";
                                            }
                                        }
                                    }
                                }
                                break;
                            case ConsoleKey.Escape:
                                Environment.Exit(0);
                                break;
                            case ConsoleKey.G:
                                if (music)
                                {
                                    Music.Stop();
                                    music = false;
                                }
                                else
                                {
                                    Music.PlayLooping();
                                    music = true;
                                }
                                break;
                        }
                        foreach (Tile t in room2.Tiles)
                        {
                            if (t.Id == player.Tile)
                            {
                                plantedFarmlandCount2 -= t.Plant();
                            }
                        }
                        if (plantedFarmlandCount2 == 0)
                        {
                            foreach (Tile t in room2.Tiles)
                            {
                                if (t.Id == "j;49")
                                {
                                    t.DoorOpen();
                                }
                            }
                        }
                        break;
                    case 3:
                        Visual.Room(room3, player.Tile, plantedFarmlandCount3);
                        input = Console.ReadKey(true).Key;
                        switch (input)
                        {
                            case ConsoleKey.W or ConsoleKey.UpArrow:
                                player.Move('N', room3);
                                break;
                            case ConsoleKey.S or ConsoleKey.DownArrow:
                                player.Move('S', room3);
                                break;
                            case ConsoleKey.A or ConsoleKey.LeftArrow:
                                player.Move('W', room3);
                                if (player.Tile == "j;1")
                                {
                                    foreach (Tile t in room3.Tiles)
                                    {
                                        if (t.Id == "j;1")
                                        {
                                            if (t.IsDoorOpen == true)
                                            {
                                                roomNum--;
                                                player.Tile = "j;48;";
                                                if (rnd.Next(0, 101) == 66)
                                                {
                                                    Music.Stop();
                                                    ForgottenMan.EndOfProgram();
                                                }
                                            }
                                            else
                                            {
                                                player.Tile = "j;2";
                                            }
                                        }
                                    }
                                }
                                break;
                            case ConsoleKey.D or ConsoleKey.RightArrow:
                                player.Move('E', room3);
                                break;
                            case ConsoleKey.Escape:
                                Environment.Exit(0);
                                break;
                            case ConsoleKey.G:
                                if (music)
                                {
                                    Music.Stop();
                                    music = false;
                                }
                                else
                                {
                                    Music.PlayLooping();
                                    music = true;
                                }
                                break;
                        }
                        foreach (Tile t in room3.Tiles)
                        {
                            if (t.Id == player.Tile)
                            {
                                plantedFarmlandCount3 -= t.Plant();
                            }
                        }
                        if (plantedFarmlandCount3 == 0)
                        {
                            controlling = false;
                        }
                        break;
                    default:
                        Visual.Empty();
                        ForgottenMan.EndOfProgram();
                        break;
                }
            }
            Visual.YouWon();
            Console.ReadKey(true);
        }
    }
}
