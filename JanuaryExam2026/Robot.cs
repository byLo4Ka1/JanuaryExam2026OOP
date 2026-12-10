using System;
using System.Collections.Generic;
using System.Text;

namespace JanuaryExam2026
{
    public abstract class Robot
    {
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
    }
}
