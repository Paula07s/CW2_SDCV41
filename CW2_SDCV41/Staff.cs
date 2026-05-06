using System;
using System.Collections.Generic;
using System.Text;

namespace CW2_SDCV41
{
    internal class Staff
    {
        //Properties store staff details
        public int StaffID { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }

        //Constructor sets the values when a new staff member is created
        public Staff(int StaffID, string Name, string Position)
        {
            this.StaffID = StaffID;
            this.Name = Name;
            this.Position = Position;
        }
    }
}
