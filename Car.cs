using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties_Rutland_Xander
{
    class Car
    {
        // This is setting up the way the make and model are used.
        private string model;

        public string Model { get { return model; } set { model = value; } }
        
        public string Make { get; set; }


    }
}
