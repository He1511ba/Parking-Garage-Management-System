using System;
using System.Collections.Generic;
using System.Text;

namespace ParkingGarageSystem
{
    enum SlotSize
    {
        SmallSlot,
        MediumSlot,
        LargeSlot
    }
    abstract class Vehicle
    {
        public string LincensePlate { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public Vehicle(string lincensePlate, string brand, string model)
        {
            LincensePlate = lincensePlate;
            Brand = brand;
            Model = model;
        }

        public abstract int CalculateParkingFees(double hours);
        public abstract SlotSize GetRequiredSlotSize();
    }
    class Motorcycle : Vehicle
    {
        public Motorcycle(string lincensePlate, string brand, string model) : base(lincensePlate, brand, model)
        {

        }
        public override int CalculateParkingFees(double hours)
        {
            int billedHours = (int)Math.Ceiling(hours);
            return billedHours * 10;
        }
        public override SlotSize GetRequiredSlotSize()
        {
            return SlotSize.SmallSlot;
        }
    }
    class Car : Vehicle
    {
        public Car(string lincensePlate, string brand, string model) : base(lincensePlate, brand, model)
        {

        }

        public override int CalculateParkingFees(double hours)
        {
            int billedHours = (int)Math.Ceiling(hours);
            return billedHours * 20;
        }
        public override SlotSize GetRequiredSlotSize()
        {
            return SlotSize.MediumSlot;
        }
    }
    class Truck : Vehicle
    {
        public Truck(string lincensePlate, string brand, string model) : base(lincensePlate, brand, model)
        {

        }
        public override int CalculateParkingFees(double hours)
        {
            int billedHours = (int)Math.Ceiling(hours);
            return billedHours * 40;
        }
        public override SlotSize GetRequiredSlotSize()
        {
            return SlotSize.LargeSlot;
        }
    }

}