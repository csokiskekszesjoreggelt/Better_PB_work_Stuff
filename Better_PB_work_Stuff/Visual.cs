using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Visual
    {
        // " █ ▓ ▒ ░ "
        public static void Empty()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("*--------------------------------------------------------=<()>=--------------------------------------------------------*");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("*--------------------------------------------------------=<()>=--------------------------------------------------------*");
        }
        public static void Allignment()
        {
            Console.WriteLine("*--------------------------------------------------------=<()>=--------------------------------------------------------*");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine(":----------------------------------------------------------------------------------------------------------------------:");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|   Align the borders of the window to fit this box properly before going onwards.                                     |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|   Press any button to continue...                                                                                    |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("*--------------------------------------------------------=<()>=--------------------------------------------------------*");
        }
        public static void Room(Room r, string PlayerPos, int remain)
        {
            Console.SetCursorPosition(0, 0);
            string wall = "  ";
            string ground = "▒▒";
            string robot = "██";
            string farmland = "░░";
            string plantedland = "▓▓";
            string door = "[]";
            int count = 1;
            Console.WriteLine("*--------------------------------------------------------=<()>=--------------------------------------------------------*");
            Console.WriteLine("|                                                                                                                      |");
            foreach (Tile t in r.Tiles)
            {
                if (count == 1)
                {
                    if (t.Id == PlayerPos)
                    {
                        Console.Write($"|       {robot}");
                    }
                    else if (t.Type == "Ground")
                    {
                        Console.Write($"|       {ground}");
                    }
                    else if (t.Type == "Farmland")
                    {
                        Console.Write($"|       {farmland}");
                    }
                    else if (t.Type == "Plantedland")
                    {
                        Console.Write($"|       {plantedland}");
                    }
                    else if (t.Type == "Door" && t.IsDoorOpen)
                    {
                        Console.Write($"|       {door}");
                    }
                    else
                    {
                        Console.Write($"|       {wall}");
                    }
                    count++;
                }
                else if (count == 52)
                {
                    if (t.Id == PlayerPos)
                    {
                        Console.Write($"{robot}       |\n");
                    }
                    else if (t.Type == "Ground")
                    {
                        Console.Write($"{ground}       |\n");
                    }
                    else if (t.Type == "Farmland")
                    {
                        Console.Write($"{farmland}       |\n");
                    }
                    else if (t.Type == "Plantedland")
                    {
                        Console.Write($"{plantedland}       |\n");
                    }
                    else if (t.Type == "Door" && t.IsDoorOpen)
                    {
                        Console.Write($"{door}       |\n");
                    }
                    else
                    {
                        Console.Write($"{wall}       |\n");
                    }
                    count = 1;
                }
                else
                {
                    if (t.Id == PlayerPos)
                    {
                        Console.Write($"{robot}");
                    }
                    else if (t.Type == "Ground")
                    {
                        Console.Write($"{ground}");
                    }
                    else if (t.Type == "Farmland")
                    {
                        Console.Write($"{farmland}");
                    }
                    else if (t.Type == "Plantedland")
                    {
                        Console.Write($"{plantedland}");
                    }
                    else if (t.Type == "Door" && t.IsDoorOpen)
                    {
                        Console.Write($"{door}");
                    }
                    else
                    {
                        Console.Write($"{wall}");
                    }
                    count++;
                }
            }
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine(":----------------------------------------------------------------------------------------------------------------------:");
            Console.WriteLine("| Tutorial:                                      | Controls:                     | Gradient Info:        Wall --> '  ' |");
            Console.WriteLine("| --------                                       | ---------   Movement --> WASD | --------------      Ground --> '▒▒' |");
            Console.WriteLine("| *Replant all the farmlands to open the door to |           Movement --> Arrows |                     Player --> '██' |");
            Console.WriteLine("|  the next room.                                |         Close Program --> Esc |             Empty Farmland --> '░░' |");
            if (remain.ToString().Length == 1)
            {
                Console.WriteLine($"|  Remaining: {remain}                                  |      Start / Stop Music --> G |           Planted Farmland --> '▓▓' |");
            }
            else if (remain.ToString().Length == 2)
            {
                Console.WriteLine($"|  Remaining: {remain}                                 |      Start / Stop Music --> G |           Planted Farmland --> '▓▓' |");
            }
            else
            {
                Console.WriteLine($"|  Remaining: {remain}                                |      Start / Stop Music --> G |           Planted Farmland --> '▓▓' |");
            }
            Console.WriteLine("|                                                |                               |                       Door --> '[]' |");
            Console.WriteLine("*--------------------------------------------------------=<()>=--------------------------------------------------------*");
        }
        public static void YouWon()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("*--------------------------------------------------------=<()>=--------------------------------------------------------*");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine(@"|                                 _____ _                 _                        _                                   |");
            Console.WriteLine(@"|                                |_   _| |__   __ _ _ __ | | __  _   _  ___  _   _| |                                  |");
            Console.WriteLine(@"|                                  | | | '_ \ / _` | '_ \| |/ / | | | |/ _ \| | | | |                                  |");
            Console.WriteLine(@"|                                  | | | | | | (_| | | | |   <  | |_| | (_) | |_| |_|                                  |");
            Console.WriteLine(@"|                                  |_| |_| |_|\__,_|_| |_|_|\_\  \__, |\___/ \__,_(_)                                  |");
            Console.WriteLine(@"|                                                                |___/                                                 |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                          ...for participating in this test.                                          |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|   Press any button to conclude the test...                                                                           |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("*--------------------------------------------------------=<()>=--------------------------------------------------------*");
        }
    }
}
