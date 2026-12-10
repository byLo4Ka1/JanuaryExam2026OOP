using System;
using System.Collections.Generic;
using System.Text;

namespace JanuaryExam2026
{
    public abstract class Robot
    {
        private const double chargerate = 7.5;
        //Properties
        public string RobotName { get; set; }
        public double PowerCapcitykWH { get; set; }
        public double CurrentPowerkWH {  get; set; }



        protected Robot(string name, double powerCapacity)
        {
            RobotName = name;
            PowerCapcitykWH = powerCapacity;
        }
        //Methods
        public double GetBatteryPrecentage()
        {
            return (CurrentPowerkWH / PowerCapcitykWH) * 100;
        }

        public string DisplayBatteryInformation()
        {
            return $"Robot Name: {RobotName}\n" +
                   $"Power Capacity (kWh): {PowerCapcitykWH}\n" +
                   $"Current Power (kWH): {CurrentPowerkWH}\n" +
                   $"Battery Precentage: {GetBatteryPrecentage():F2}%";
        }

        public abstract string DescribeRobot();

        public override string ToString()
        {
            return $"{RobotName} - [{this.GetType().Name}]";
        }

        public string Charge()
        {
            //How much power is neede to fully charge the robot
            double powerNeeded = PowerCapcitykWH - CurrentPowerkWH;


            //How many hours will that take
            double hoursNeeded = powerNeeded / chargerate;

            //Split the hours into whole hours and minutes
            int hours = (int)hoursNeeded;
            int minutes = (int)((hoursNeeded - hours) * 60);

            //Fill the battery
            CurrentPowerkWH = PowerCapcitykWH;

            //return meesage
            return $"Robot '{RobotName}' has been fully charged. It took {hours} hours and {minutes} minutes to charge.";
        }
    }
}
