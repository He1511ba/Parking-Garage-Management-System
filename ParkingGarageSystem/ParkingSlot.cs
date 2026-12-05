using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarageSystem
{
    enum SlotStatus
    {
        Available,
        Occupied
    }
    internal class ParkingSlot
    {
        public int SlotID { get; set; }
        public SlotSize SlotType { get; private set; }
        public SlotStatus Status { get; private set; } = SlotStatus.Available; //Defualt Value

        public ParkingSlot(int slotID, SlotSize slotType)
        {
            SlotID = slotID;
            SlotType = slotType;
        }

        public bool CheckIsAvailable()
        {
            return Status == SlotStatus.Available;
        }

        public bool OccupySlot()
        {
            if (Status == SlotStatus.Available)
            {
                Status = SlotStatus.Occupied;
                return true;
            }
            return false;
        }
        public bool ReleaseSlot()
        {
            if (Status == SlotStatus.Occupied)
            {
                Status = SlotStatus.Available;
                return true;
            }
            else
                return false;
        }
    }
}
