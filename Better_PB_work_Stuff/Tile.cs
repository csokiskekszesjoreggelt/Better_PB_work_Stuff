using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Tile
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public bool IsDoorOpen { get; set; }
        public Tile(string id, string type)
        {
            Id = id;
            Type = type;
            IsDoorOpen = false;
        }
        public void DoorOpen()
        {
            IsDoorOpen = true;
        }
        public int Plant()
        {
            if (Type == "Farmland")
            {
                Type = "Plantedland";
                return 1;
            }
            return 0;
        }
    }
}
