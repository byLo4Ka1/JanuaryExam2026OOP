using System;
using System.Collections.Generic;
using System.Text;

namespace JanuaryExam2026
{
    public enum DeliveryMode
    {
        Walking,
        Flying,
        Driving
    }
    public class DeliveryRobot: Robot
    {
        //Properties
        public double MaxLoadKg {  get; set; }
        public DeliveryMode ModeOfDelivery { get; set; }

        //Constructors

        public DeliveryRobot(string name, DeliveryMode modeofDelivery, double powerCapacity, double maxLoadKg) : base(name, powerCapacity)
        {
            MaxLoadKg = maxLoadKg;
            ModeOfDelivery = modeofDelivery;
        }

        //Methods

        public override string DescribeRobot()
        {
            StringBuilder robotDescription = new StringBuilder("I'm a delivery robot");
            robotDescription.Append("\n");
            robotDescription.Append($"I can deliver with packages with {ModeOfDelivery.ToString().ToLower()}.");
            robotDescription.Append("\n\n");
            robotDescription.Append($"Maximum Load Capacity: {MaxLoadKg} kg");
            robotDescription.Append("\n\n");
            robotDescription.Append(DisplayBatteryInformation());

            return robotDescription.ToString();
        }
    }
}
