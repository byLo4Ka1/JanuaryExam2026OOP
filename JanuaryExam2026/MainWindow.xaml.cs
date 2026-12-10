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
        }

        //Creates a list of robots and adds them to the robot list
        private void CreateRobots()
        {
            HouseholdRobot cleanBot = new HouseholdRobot("ClearBot", 5.0);
            HouseholdRobot gardenBot = new HouseholdRobot("GardenMate", 10.0);
            HouseholdRobot houseBot = new HouseholdRobot("HouseMate 3000", 35);


            DeliveryRobot deliveryBot = new DeliveryRobot("DeliverOO", DeliveryMode.Walking,15,50);
            DeliveryRobot flyBot = new DeliveryRobot("FlyBot",DeliveryMode.Flying, 40,20);
            DeliveryRobot driveBot = new DeliveryRobot("Driver",DeliveryMode.Driving,50,150);

            robots.AddRange(new List<Robot> { cleanBot, gardenBot, houseBot, deliveryBot, flyBot, driveBot });

            lbxRobots.ItemsSource = robots;
        }

        private void lbxRobots_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Robot selectedRobot = lbxRobots.SelectedItem as Robot;

            if(selectedRobot != null)
            {
                tblkRobotDetails.Text = selectedRobot.DescribeRobot();
            }
        }
    }
}