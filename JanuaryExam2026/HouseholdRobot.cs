using System;
using System.Collections.Generic;
using System.Text;

namespace JanuaryExam2026
{
    public enum HouseholdSkill
    {
        Cleaning,
        Cooking,
        Laungry,
        Gardening,
        ChildCare
    }
    public class HouseholdRobot: Robot
    {
        //Properties
        public List<HouseholdSkill> Skills { get; set; }

        //Constructor
        public HouseholdRobot(string name, double powerCapacity) : base(name, powerCapacity)
        {
            Skills = new List<HouseholdSkill>();
            Skills.Add(HouseholdSkill.Cleaning);
        }

        public override string DescribeRobot()
        {
            StringBuilder robotDescription = new StringBuilder("I'm a household robot");
            robotDescription.Append("\n");
            robotDescription.Append("I can help with chores around the house.");
            robotDescription.Append("\n\n");
            robotDescription.Append(string.Join(", ", Skills));
            robotDescription.Append("\n\n");
            robotDescription.Append(DisplayBatteryInformation());

            return robotDescription.ToString();
        }
    }
}
