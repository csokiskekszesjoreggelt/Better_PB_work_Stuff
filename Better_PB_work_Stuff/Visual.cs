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
        public static void Allignment()
        {

        }
        public static void Room(Room r, string PlayerPos)
        {
            Console.SetCursorPosition(0, 0);
            string wall = "  ";
            string ground = "▒▒";
            string robot = "██";
            string farmland = "░░";
            string plantedland = "▓▓";
            string door = "[]";
            int count = 1;
            Console.WriteLine(".---------------------------------------------------------<()>---------------------------------------------------------.");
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
                    else if (t.Type == "Door")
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
                    else if (t.Type == "Door")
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
                    else if (t.Type == "Door")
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
            Console.WriteLine("|                                                |              Stop Music --> G |           Planted Farmland --> '//' |");
            Console.WriteLine("|                                                |                               |                       Door --> '▓▓' |");
            Console.WriteLine("'---------------------------------------------------------<()>---------------------------------------------------------'");
        }
    }
}
