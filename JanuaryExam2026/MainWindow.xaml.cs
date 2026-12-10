using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;

namespace JanuaryExam2026
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        List<Robot> robots = new List<Robot>();
        public MainWindow()
        {
            InitializeComponent();

            CreateRobots();

            rbAllRobots.IsChecked = true;
        }

        //Creates a list of robots and adds them to the robot list
        private void CreateRobots()
        {
            HouseholdRobot cleanBot = new HouseholdRobot("ClearBot", 5.0);
            HouseholdRobot gardenBot = new HouseholdRobot("GardenMate", 10.0);
            gardenBot.DownloadSkill(HouseholdSkill.Gardening);
            HouseholdRobot houseBot = new HouseholdRobot("HouseMate 3000", 35);
            houseBot.DownloadSkill(HouseholdSkill.Cooking);
            houseBot.DownloadSkill(HouseholdSkill.Laundry);


            DeliveryRobot deliveryBot = new DeliveryRobot("DeliverOO", DeliveryMode.Walking, 15, 50);
            DeliveryRobot flyBot = new DeliveryRobot("FlyBot", DeliveryMode.Flying, 40, 20);
            DeliveryRobot driveBot = new DeliveryRobot("Driver", DeliveryMode.Driving, 50, 150);

            robots.AddRange(new List<Robot> { cleanBot, gardenBot, houseBot, deliveryBot, flyBot, driveBot });

            lbxRobots.ItemsSource = robots;
        }

        private void lbxRobots_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Robot selectedRobot = lbxRobots.SelectedItem as Robot;

            if (selectedRobot != null)
            {
                tblkRobotDetails.Text = selectedRobot.DescribeRobot();
            }
        }

        private void btnCharge_Click(object sender, RoutedEventArgs e)
        {
            //get selected robot
            Robot selectedRobot = lbxRobots.SelectedItem as Robot;

            if (selectedRobot != null)
            {
                //check not fully charger
                if (selectedRobot.PowerCapcitykWH == selectedRobot.CurrentPowerkWH)
                {
                    MessageBox.Show("Robot is already fully charged.");
                    return;
                }

                else
                {
                    string chargeMessage = selectedRobot.Charge();
                    MessageBox.Show(chargeMessage);
                    tblkRobotDetails.Text = selectedRobot.DescribeRobot();
                }

            }
        }

        private void FilterRobots(object sender, RoutedEventArgs e)
        {
            RadioButton selected = sender as RadioButton;

            if (selected == null)
                return;

            string filter = selected.Content.ToString();

            List<Robot> filteredRobots = new List<Robot>();

            foreach (Robot robot in robots)
            {
                if (filter == "All Robots")
                {
                    filteredRobots.Add(robot);
                }
                else if (filter == "HouseHold Robots" && robot is HouseholdRobot)
                {
                    filteredRobots.Add(robot);
                }
                else if (filter == "Delivery Robots" && robot is DeliveryRobot)
                {
                    filteredRobots.Add(robot);
                }
            }

            lbxRobots.ItemsSource = filteredRobots;

            tblkRobotDetails.Text = "";
        }
    }
}