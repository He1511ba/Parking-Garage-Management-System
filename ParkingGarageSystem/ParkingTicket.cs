using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarageSystem
{
    internal class ParkingTicket
    {
        public int TicketID { get; set; }
        public DateTime EntryTime { get; set; } = DateTime.Now; // DataTime is struct (Built-in data types) in C#
        public DateTime? ExitTime { get; set; }
        public Vehicle ParkedVehicle {  get; set; }
        public ParkingSlot AssignedSlot {  get; set; }
        public ParkingTicket(Vehicle vehicle , parking)
        {

        }

        public double CalculateDuration() // TimeSpan is struct (Built-in data types) in C#
        {
            if (ExitTime == null)
                throw new InvalidOperationException("Vehicle has not Exited yet.....") ;
            TimeSpan duration = ExitTime.Value - EntryTime;
            double TotalHours = duration.TotalHours;
            return TotalHours;
        }
        public decimal CalculateTotalFee()
        {
            double TotalHours = CalculateDuration();
            decimal fee = ParkedVehicle.CalculateParkingFees(TotalHours);
            return fee;
        }
    }
}
