using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Room
    {
        public List<Tile> Tiles = new List<Tile>();
        public Room(List<Tile> tiles)
        {
            Tiles = tiles;
        }
    }
    public class RoomGenerator()
    {
        public static List<Tile> Room1Generate()
        {
            List<Tile> t = new List<Tile>();
            char letter = 'a';
            while (letter != 's')
            {
                foreach (Tile tile in Row1Generate(letter))
                {
                    t.Add(tile);
                }
                letter++;
            }
            return t;
        }
        private static List<Tile> Row1Generate(char l)
        {
            List<Tile> t = new List<Tile>();
            if (l == 'a' || l == 'b' || l == 'q' || l == 'r')
            {
                for (int i = 1; i < 53; i++)
                {
                    t.Add(new Tile($"{l};{i}", "Wall"));
                }
            }
            else if (l == 'c' || l == 'd' || l == 'p' || l == 'o')
            {
                for (int i = 1; i < 53; i++)
                {
                    if (i < 5 || i > 48)
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            else
            {
                for (int i = 1; i < 53; i++)
                {
                    if (l == 'j' && i == 49)
                    {
                        t.Add(new Tile($"{l};{i}", "Door"));
                    }
                    else if (i < 5 || i > 48)
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else if (i > 10 && i < 44)
                    {
                        t.Add(new Tile($"{l};{i}", "Farmland"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            return t;
        }
        public static List<Tile> Room2Generate()
        {
            List<Tile> t = new List<Tile>();
            char letter = 'a';
            while (letter != 's')
            {
                foreach (Tile tile in Row2Generate(letter))
                {
                    t.Add(tile);
                }
                letter++;
            }
            return t;
        }
        private static List<Tile> Row2Generate(char l)
        {
            List<Tile> t = new List<Tile>();
            if (l == 'a' || l == 'b' || l == 'q' || l == 'r')
            {
                for (int i = 1; i < 53; i++)
                {
                    t.Add(new Tile($"{l};{i}", "Wall"));
                }
            }
            else if (l == 'c' || l == 'd' || l == 'p' || l == 'o')
            {
                for (int i = 1; i < 53; i++)
                {
                    if (i < 5 || i > 48 || i == 25 || i == 26 || i == 27)
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            else if (l == 'h' || l == 'i' || l == 'j' || l == 'k')
            {
                for (int i = 1; i < 53; i++)
                {
                    if (l == 'j' && (i == 49 || i == 4))
                    {
                        t.Add(new Tile($"{l};{i}", "Door"));
                        if (i == 4)
                        {
                            t.Last().DoorOpen();
                        }
                    }
                    else if (i < 5 || i > 48)
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else if ((i >= 13 && i <= 15) || (i >= 31 && i <= 33) || (i >= 37 && i <= 39) || (i >= 43 && i <= 45))
                    {
                        t.Add(new Tile($"{l};{i}", "Farmland"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            else if (l == 'l' || l == 'm' || l == 'f' || l == 'g')
            {
                for (int i = 1; i < 53; i++)
                {
                    if (i < 5 || i > 48 || i == 25 || i == 26 || i == 27)
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else if ((i >= 13 && i <= 15) || (i >= 31 && i <= 33) || (i >= 37 && i <= 39) || (i >= 43 && i <= 45))
                    {
                        t.Add(new Tile($"{l};{i}", "Farmland"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            else
            {
                for (int i = 1; i < 53; i++)
                {
                    if (i < 5 || i > 48 || i == 25 || i == 26 || i == 27)
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else if ((i >= 12 && i <= 16) || (i >= 30 && i <= 34) || (i >= 36 && i <= 40) || (i >= 42 && i <= 46))
                    {
                        t.Add(new Tile($"{l};{i}", "Farmland"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            return t;
        }
        public static List<Tile> Room3Generate()
        {
            List<Tile> t = new List<Tile>();
            char letter = 'a';
            while (letter != 's')
            {
                foreach (Tile tile in Row3Generate(letter))
                {
                    t.Add(tile);
                }
                letter++;
            }
            return t;
        }
        private static List<Tile> Row3Generate(char l)
        {
            List<Tile> t = new List<Tile>();
            if (l == 'a' || l == 'r')
            {
                for (int i = 1; i < 53; i++)
                {
                    t.Add(new Tile($"{l};{i}", "Wall"));
                }
            }
            else if (l == 'b' || l == 'q' || l == 'p' || l == 'c')
            {
                for (int i = 1; i < 53; i++)
                {
                    if (i == 1 || i == 52)
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            else if (l == 'i' || l == 'j')
            {
                for (int i = 1; i < 53; i++)
                {
                    if (l == 'j' && i == 1)
                    {
                        t.Add(new Tile($"{l};{i}", "Door"));
                        if (i == 4)
                        {
                            t.Last().DoorOpen();
                        }
                    }
                    else if (i == 1 || i == 52 || (i > 5 && i < 47))
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            else
            {
                for (int i = 1; i < 53; i++)
                {
                    if (i == 1 || i == 52 || i == 14 || i == 15 || i == 26 || i == 27 || i == 39 || i == 40)
                    {
                        t.Add(new Tile($"{l};{i}", "Wall"));
                    }
                    else if (i > 5 && i < 47)
                    {
                        t.Add(new Tile($"{l};{i}", "Farmland"));
                    }
                    else
                    {
                        t.Add(new Tile($"{l};{i}", "Ground"));
                    }
                }
            }
            return t;
        }
    }
}
