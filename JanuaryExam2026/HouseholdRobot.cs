using System;
using System.Collections.Generic;
using System.Text;

namespace JanuaryExam2026
{
    public enum HouseholdSkill
    {
        Cleaning,
        Cooking,
        Laundry,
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
            //Skills.Add(HouseholdSkill.Cleaning);
            DownloadSkill(HouseholdSkill.Cleaning);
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

        public string DownloadSkill(HouseholdSkill skill)
        {
            //check if the skill is already in the list
            bool skillExists = false;

            foreach(HouseholdSkill existingskill in Skills)
            {
                if(existingskill.Equals(skill))
                {
                    skillExists = true;
                    break;
                }

            }

            //if skill exists, return a meassage indicating the skill is already download

            if(skillExists)
            {
                return $"Skill '{skill}' is already downloaded";
            }

            else
            {
                Skills.Add(skill);
                return $"Skill '{skill}' has been successfully downloaded";
            }
        }
    }
}
