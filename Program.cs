using System;

namespace PlanetGravityAssignment
{
    enum PlanetName
    {
        Mercury,
        Venus,
        Earth,
        Mars,
        Jupiter,
        Saturn,
        Uranus,
        Neptune
    }
    class GravityCalculator
    {
        public static double GetGravityFactor(PlanetName planet)
        {
            switch (planet)
            {
                case PlanetName.Mercury: return 0.38;
                case PlanetName.Venus: return 0.91;
                case PlanetName.Earth: return 1.0;
                case PlanetName.Mars: return 0.38;
                case PlanetName.Jupiter: return 2.37;
                case PlanetName.Saturn: return 1.06;
                case PlanetName.Uranus: return 0.92;
                case PlanetName.Neptune: return 1.19;
                default: return 1.0;
            }
        }
        public static double CalculateWeight(double earthWeight, PlanetName planet)
        {
            double factor = GetGravityFactor(planet);
            return earthWeight * factor;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your weight on Earth: ");
            double earthWeight = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("\nEquivalent weight on different planets:\n");
            foreach (PlanetName p in Enum.GetValues(typeof(PlanetName)))
            {
                if (p == PlanetName.Earth)
                    continue;
                double newWeight = GravityCalculator.CalculateWeight(earthWeight, p);
                Console.WriteLine($"Weight on {p}: {newWeight:F2} kg");
            }
            Console.ReadLine();
        }
    }
}