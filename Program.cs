// Megan McBrayer
// ENGR 115
// Assignment: Checkpoint 5
// This project will develop a computer program that models the motion of a spacecraft while reinforcing
// core programming concepts. The program will be used to compute the orbital velocity required to
// maintain a stable circular orbit, the escape velocity necessary to leave a gravitational field, and
// an estimated travel time from Earth to another celestial body. The output of these calculations will
// provide a simplified version of the framework used to analyze inter-body space travel while still
// being realistic.
// In module 5 we learned about classes and how to use them to organize our code.

using System.Diagnostics;
using System.Reflection.Metadata;

namespace ENGR115_JanuaryTerm_Project
{

    internal class Program
    {
        // Assign the bodies to their index
        const int EARTH = 0;
        const int MOON = 1;
        const int MARS = 2;
        const int JUPITER = 3;
        const int NEPTUNE = 4;



        static void StoreBodyData(string[] bodyName, double[] bodyMass, double[] bodyRadius, double[] orbitCenterDistance, double[] earthDistance, string[] orbitCenter)
        {
            
            bodyName[index] = name;
            bodyMass[index] = mass;
            bodyRadius[index] = radius;
            orbitCenterDistance[index] = orbit_center_distance;
            earthDistance[index] = earth_distance;
            orbitCenter[index] = orbit_center;

            if(index == EARTH)
            {
                startingBodyName[index] = name;
                startingBodyMass[index] = mass;
                startingBodyRadius[index] = radius;
            }
        }

        static int SetNumberOfMissions()
        {
            string inputStringQty = "\0";
            int inputMissionQty = 0;
            
            //requests a number of missions from the user and verifies that it is a proper input
            do
            {
                Console.WriteLine("Please enter the number of missions required:");
                inputStringQty = Console.ReadLine();

                if (!int.TryParse(inputStringQty, out inputMissionQty) || inputMissionQty <= 0)
                {
                    Console.WriteLine("Invalid entry. Please enter a positive integer for the number of " +
                        "missions required");
                }
            } while (!int.TryParse(inputStringQty, out inputMissionQty) || inputMissionQty <= 0);

            return inputMissionQty;
        }

        static void DisplayOutput(int missionNumber)
        {
            double startingBodyRadiusKm = 0.0;
            double targetBodyRadiusKm = 0.0;
            
            //used the formatting from the "formatting Output" video
            //first write line is the headers, I used the same spacing as the other two lines to keep everything lined up.
            Console.WriteLine("{0,-10}   {1,-13}  {2,-10}  {3,-11}   {4,-13}  {5,-10}  {6,-11}   {7,-13}  {8,-20}  {9,-18}  {10,-20}",
                " ", "Starting Body"," ", " ","Target Body", " ", " ", "Mission Data", " ", " ", " ");
            //this write line prints each of the column headers
            Console.WriteLine("{0,-10} | {1,-13}  {2,-10}  {3,-10} | {4,-13}  {5,-10}  {6,-10} | {7,-13}  {8,-20}  {9,-18}  {10,-20}", 
                "Mission #", "Name", "Mass (kg)", "Radius (km)", "Name", "Mass (kg)", "Radius (km)", "Orbit Center", "Escape Velocit (m/s)", "Travel Time (days)", "Orbital Velocity (m/s)");
            //this write line prints the data either calculated or given
            for(int i = 0; i < missionNumber; i++)
            {
                //convert the starting and target body radii to km from m
                startingBodyRadiusKm = startingBodyRadius[EARTH] / 1000;
                targetBodyRadiusKm = targetBodyRadius[i] / 1000;

                //Starting body is ALWAYS earth
                Console.WriteLine("{0,-10}   {1,-13}  {2,-10:0.###E+0}  {3,-11:0}   {4,-13}  {5,-10:0.###E+0}  {6,-11:0}   {7,-13}  {8,-20:0}  {9,-18:0}  {10,-20:0}", 
                                (i+1), startingBodyName[EARTH], startingBodyMass[EARTH], startingBodyRadiusKm, targetBodyName[i], targetBodyMass[i], targetBodyRadiusKm, 
                                targetOrbitCenter[i], escapeVelocity[i], travelTime[i], orbitalVelocity[i]);
            }
        }

        static int GetTargetBody(int missionNumber)
        {
            bool validOption = false;
            string targetBodyOption = "1 = Moon\n" +
                                      "2 = Mars\n" +
                                      "3 = Jupiter\n" +
                                      "4 = Neptune";
            string inputStringTarget = "\0";
            int inputTarget = 0;

            while(!validOption)
            {
                Console.WriteLine("Enter Target Body for Mission {0}", missionNumber+1);
                Console.WriteLine("{0}", targetBodyOption);
                inputStringTarget = Console.ReadLine();

                if(int.TryParse(inputStringTarget, out inputTarget) && inputTarget >= 1 && inputTarget <= 4)
                {

                    validOption = true;
                    

                    switch (inputTarget)
                    {
                        case MOON:
                            targetBodyName[missionNumber] = bodyName[MOON];
                            targetBodyMass[missionNumber] = bodyMass[MOON];
                            targetBodyRadius[missionNumber] = bodyRadius[MOON];
                            targetOrbitCenter[missionNumber] = orbitCenter[MOON];
                            break;
                        case MARS:
                            targetBodyName[missionNumber] = bodyName[MARS];
                            targetBodyMass[missionNumber] = bodyMass[MARS];
                            targetBodyRadius[missionNumber] = bodyRadius[MARS];
                            targetOrbitCenter[missionNumber] = orbitCenter[MARS];
                            break;
                        case JUPITER:
                            targetBodyName[missionNumber] = bodyName[JUPITER];
                            targetBodyMass[missionNumber] = bodyMass[JUPITER];
                            targetBodyRadius[missionNumber] = bodyRadius[JUPITER];
                            targetOrbitCenter[missionNumber] = orbitCenter[JUPITER];
                            break;
                        case NEPTUNE:
                            targetBodyName[missionNumber] = bodyName[NEPTUNE];
                            targetBodyMass[missionNumber] = bodyMass[NEPTUNE];
                            targetBodyRadius[missionNumber] = bodyRadius[NEPTUNE];
                            targetOrbitCenter[missionNumber] = orbitCenter[NEPTUNE];
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid entry, please enter a valid target body (1-4)\n");
                }
            }
            return inputTarget;
        }

        static double CalcOrbitalVelocity(double targetBodyMass, double targetBodyRadius)
        {
            //Calculate orbital velocity
            double orbitalVelocity = Math.Sqrt((gravitationalConstant * targetBodyMass) / targetBodyRadius);
            return orbitalVelocity;
        }

        static double CalcEscapeVelocity(double startingBodyMass, double startingBodyRadius)
        {
            //calculate escape velocity
            double escapeVelocity = Math.Sqrt(2 * gravitationalConstant * startingBodyMass / startingBodyRadius);
            return escapeVelocity;
        }

        static double CalcTravelTime(double startingBodyRadius, double targetBodyDistance, double earthMass)
        {
            //calculate the mission time in seconds
            double a = (startingBodyRadius + targetBodyDistance) / 2.0;
            double missionSegmentTime = Math.PI * Math.Sqrt((a * a * a) / (gravitationalConstant * earthMass));

            //convert the resulting missionSegmentTime from seconds to days
            double missionTimeDays = missionSegmentTime / 86400;
            return missionTimeDays;
        }
        static void Main(string[] args)
        {            
            // Arrays that store Body Information
            string[] bodyName = new string[10];
            double[] bodyMass = new double[10];
            double[] bodyRadius = new double[10];
            string[] orbitCenter = new string[10];
            double[] orbitCenterDistance = new double[10];
            double[] earthDistance = new double[10];

            // Arrays that store Mission analysis information
            string[] startingBodyName = new string[10];
            double[] startingBodyMass = new double[10];
            double[] startingBodyRadius = new double[10];
            string[] targetBodyName = new string[10];
            double[] targetBodyMass = new double[10];
            double[] targetBodyRadius = new double[10];
            string[] targetOrbitCenter = new string[10];
            double[] orbitalVelocity = new double[10];
            double[] escapeVelocity = new double[10];
            double[] travelTime = new double[10];

            int missionQty = 0;
            int targetBodyIndex = 0;
            
            // Set array data for bodies
            //StoreBodyData("Earth", 5.972e+24, 6.371e+6, 1.496e11, 0, "Sun");
            StoreBodyData(earthName, earthMass, earthRadius, earthOrbitCenterDistance, earthEarthDistance, earthOrbitCenter);
            //StoreBodyData("Moon", 7.35e+22, 1.74e6, 1.74e6, 1.74e6, "Earth");
            StoreBodyData(moonName, moonMass, moonRadius, moonOribitCenterDistance, moonEarthDistance, moonOrbitCenter);
            //StoreBodyData("Mars", 7.39e+23, 3.39e+6, 2.25e+11, 2.279e+11, "Sun");
            StoreBodyData(marsName, marsMass, marsRadius, marsOrbitCenterDistance, marsEartDistance, marsOrbitCenter);
            //StoreBodyData("Jupiter", 1.90e+27, 6.99e+7, 28e+11, 7.785e+11, "Sun");
            StoreBodyData(jupiterName, jupiterMass, jupiterRadius, jupiterOrbitCenterDistance, jupiterEarthDistance, jupiterOrbitCenter);
            //StoreBodyData("Neptune", 1.02e+26, 2.46e+7, 4.34e+12, 4.495e+12, "Sun");
            StoreBodyData(neptuneName, neptuneMass, neptuneRadius, neptuneOrbitCenterDistance, neptuneEarthDistance, neptuneOrbitCenter);

            //Earth
            //This will include all of the data set informtion for the Earth
            const string earthName = "Earth";
            const double earthMass = 5.972e+24;
            const double earthRadius = 6.371e6;
            const double distanceEarthToSun = 1.496e11;
            string orbitCenterEarth = "Sun";
            
            //Moon
            //This will include all of the data set informaiton for the Moon
            const string moonName = "Moon";
            const double moonMass = 7.35e+22;
            const double moonRadius = 1.74e6;
            const double distanceMoonToEarth = 3.84e8;
            string orbitCenterMoon = "Earth";

            //Mars
            //This will include all of the data set information for Mars
            const string marsName = "Mars";
            const double marsMass = 7.39e+23;
            const double marsRadius = 3.39e+6;
            const double distanceMarsToEarth = 2.25e+11;
            const double distanceMarsToSun = 2.279e+11;
            string orbitCenterMars = "Sun";

            //Jupiter
            //This will include all of the data set information for Jupiter
            const string jupiterName = "Jupiter";
            const double jupiterMass = 1.90e+27;
            const double jupiterRadius = 6.99e+7;
            const double distanceJupiterToEarth = 6.28e+11;
            const double distanceJupiterToSun = 7.785e+11;
            string orbitCenterJupiter = "Sun";

            //Neptune
            //This will include all of the data set information for Neptune
            const string neptuneName = "Neptune";
            const double neptuneMass = 1.02e+26;
            const double neptuneRadius = 2.46e+7;
            const double distanceNeptuneToEarth = 4.34e+12;
            const double distanceNeptuneToSun = 4.495e+12;
            string orbitCenterNeptune = "Sun";

            // Get user input
            missionQty = SetNumberOfMissions();
            // Iteratively get targetBodyIndex for calculations
            for (int i = 0; i < missionQty; i++)
            {
                targetBodyIndex = GetTargetBody(i);

                //Calculate orbital velocity
                orbitalVelocity[i] = CalcOrbitalVelocity(targetBodyMass[i], targetBodyRadius[i]);
                //Starting Body is always Earth
                escapeVelocity[i] = CalcEscapeVelocity(startingBodyMass[EARTH], startingBodyRadius[EARTH]);
                //Calculate travel time (days)
                travelTime[i] = CalcTravelTime(startingBodyRadius[EARTH], earthDistance[targetBodyIndex], startingBodyMass[EARTH]);

                //Sanity check
                //Console.WriteLine("{0} {1} {2}", orbitalVelocity[i], escapeVelocity[i], travelTime[i]);
            }

            DisplayOutput(missionQty);
        }
/*

            //defines the integer input for the number of missions 
            //I used int because this should be a whole number that is being input
           int inputMissionQty;

            //define strings to store data and the users prompts
            string inputStringQty;

            /*
            string missionQtyRequest = "Please Enter The Number of Missions Required ";

            //Request the users input for the number of missions
            Console.WriteLine(missionQtyRequest);
            inputString = Console.ReadLine();
            inputMissionQty = int.Parse(inputString);
            

            //requests a number of missions from the user and verifies that it is a proper input
            //do
            //{
            //    Console.WriteLine("Please enter the number of missions required:");
            //    inputStringQty = Console.ReadLine();

            //    if (!int.TryParse(inputStringQty, out inputMissionQty) || inputMissionQty <= 0)
            //    {
            //        Console.WriteLine("Invalid entry. Please enter a positive integer for the number of " +
            //            "missions required");
            //    }

            //} while (!int.TryParse(inputStringQty, out inputMissionQty) || inputMissionQty <= 0);

            
            ////define the mission specific variables for the starting and target bodies
            //string startingBody;
            //double startingBodyMass;
            //double startingBodyRadius;

            //string targetBody = "";
            //string orbitCenter = "";
            //double targetBodyMass = 0;
            //double targetBodyRadius = 0;
            //double targetBodyDistance = 0;
            //

            //string targetBodyOption = "1 = Moon\n" +
            //                          "2 = Mars\n" +
            //                          "3 = Jupiter\n" +
            //                          "4 = Neptune";
            //string inputStringTarget;
            //int inputTarget;
            //int missionNumber = 1;
            
            //while (missionNumber <= inputMissionQty)
            //{
            //    bool validTarget = false;
            //    while (!validTarget)
            //    {
            //        Console.WriteLine("Enter Target Body for Mission {0}", missionNumber);
            //        Console.WriteLine(targetBodyOption);
            //        inputStringTarget = Console.ReadLine();

            //        if (int.TryParse(inputStringTarget, out inputTarget) && inputTarget >= 1 && inputTarget <= 4)
            //        {
            //            validTarget = true;
                        
            //            switch (inputTarget)
            //            {
            //                case 1: //Moon
            //                    targetBody = moonName;
            //                    targetBodyMass = moonMass;
            //                    targetBodyRadius = moonRadius;
            //                    targetBodyDistance = distanceMoonToEarth;
            //                    orbitCenter = orbitCenterMoon;
            //                    break;

            //                case 2: //Mars
            //                    targetBody = marsName;
            //                    targetBodyMass = marsMass;
            //                    targetBodyRadius = marsRadius;
            //                    targetBodyDistance = distanceMarsToEarth;
            //                    orbitCenter = orbitCenterMars;
            //                    break;

            //                case 3: //Jupiter
            //                    targetBody = jupiterName;
            //                    targetBodyMass = jupiterMass;
            //                    targetBodyRadius = jupiterRadius;
            //                    targetBodyDistance = distanceJupiterToEarth;
            //                    orbitCenter = orbitCenterJupiter;
            //                    break;

            //                case 4: //Neptune
            //                    targetBody = neptuneName;
            //                    targetBodyMass = neptuneMass;
            //                    targetBodyRadius = neptuneRadius;
            //                    targetBodyDistance = distanceNeptuneToEarth;
            //                    orbitCenter = orbitCenterNeptune;
            //                    break;

            //                default:
            //                    //This should never happen because of the if statement that this is inside of
            //                    //but I don't know if what else the default statement would be
            //                    Console.WriteLine("Invalid Target Body Selected");
            //                    break;



            //            }
            //        }
            //        else
            //        {

            //            Console.WriteLine("Please enter a valid selection (1-4)");
            //        }
            //    }

            

            
            
            ////for module 3, the starting body is always Earth
            //startingBodyMass = earthMass;
            //startingBodyRadius = earthRadius;


            ////targetBodyMass = moonMass;
            ////targetBodyRadius = moonRadius;
            ////targetBodyDistance = distanceMoonToEarth;


            ////compute the orbital and escape velocities and the estimated travel time between the earth and moon in days
            //double escapeVelocity = Math.Sqrt(2 * gravitationalConstant * startingBodyMass / startingBodyRadius);
            //double orbitalVelocity = Math.Sqrt(gravitationalConstant * targetBodyMass / targetBodyRadius);

            //double a = (startingBodyRadius + targetBodyDistance) / 2.0;
            //double missionSegmentTime = Math.PI * Math.Sqrt((a * a * a) / (gravitationalConstant * earthMass));
            
            ////convert the resulting missionSegmentTime from seconds to days
            //double missionTimeDays = missionSegmentTime / 86400;

            ////convert the starting and target body radii to km from m
            //double startingBodyRadiusKm = startingBodyRadius / 1000;
            //double targetBodyRadiusKm = targetBodyRadius / 1000;

            ////output
            ////used the formatting from the "formatting Output" video
            ////first write line is the headers, I used the same spacing as the other two lines to keep everything lined up.
            //Console.WriteLine("{0,-10}   {1,-13}  {2,-10}  {3,-11}   {4,-13}  {5,-10}  {6,-11}   {7,-13}  {8,-20}  {9,-18}  {10,-20}",
            //    " ", "Starting Body"," ", " ","Target Body", " ", " ", "Mission Data", " ", " ", " ");
            ////this write line prints each of the column headers
            //Console.WriteLine("{0,-10} | {1,-13}  {2,-10}  {3,-10} | {4,-13}  {5,-10}  {6,-10} | {7,-13}  {8,-20}  {9,-18}  {10,-20}", 
            //    "Mission #", "Name", "Mass (kg)", "Radius (km)", "Name", "Mass (kg)", "Radius (km)", "Orbit Center", "Escape Velocit (m/s)", "Travel Time (days)", "Orbital Velocity (m/s)");
            ////this write line prints the data either calculated or given
            //Console.WriteLine("{0,-10}   {1,-13}  {2,-10:0.###E+0}  {3,-11:0}   {4,-13}  {5,-10:0.###E+0}  {6,-11:0}   {7,-13}  {8,-20:0}  {9,-18:0}  {10,-20:0}", 
            //    missionNumber, earthName, startingBodyMass, startingBodyRadiusKm, targetBody, targetBodyMass, targetBodyRadiusKm, orbitCenter, escapeVelocity, missionTimeDays, orbitalVelocity);

            //    missionNumber++;   
*/
    }
/*
    public class BodyData
    {
        //global constants
        private double gravitationalConstant = 6.6743e-11;
        private double sunMass = 1.989e30;

        //body data variable
        private string _name;
        private double _mass;
        private double _radiusMeters;
        private double _orbitCenterDistance;
        private double _earthDistance;
        private string _orbitCenter;
        public BodyData(string name, double mass, double radiusMeters, double orbitCenterDistance,
        double earthDistance, string orbitCenter)
        {
            _name = name;
            _mass = mass;
            _radiusMeters = radiusMeters;
            _orbitCenterDistance = orbitCenterDistance;
            _earthDistance = earthDistance;
            _orbitCenter = orbitCenter;

        }

    }
    public class calculations
    {
        //calculate the 
    }
    */
}
