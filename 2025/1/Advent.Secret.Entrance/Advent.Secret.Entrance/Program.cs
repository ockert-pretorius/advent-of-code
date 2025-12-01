using System;

namespace Advent.Secret.Entrance
{
    internal class Program
    {
       
        private static List<CombinationResult> _results = [];
        
        static void Main(string[] args)
        {
            //var inputRotations = File.ReadAllLines("TestRecords.txt");
            
            var inputRotations = File.ReadAllLines("FirstInputs.txt");
            // 5956 too high
            // 5933 answer
            
            char direction;
            int clicks;
            int safeCombination = 50;

            foreach (var inputRotation in inputRotations)
            {
                direction = IdentifyDirection(inputRotation);
                clicks = IdentifyClicks(inputRotation);
                var result = ApplyRotationBruteForce(safeCombination,direction, clicks);
                safeCombination = result.EndResult;
                _results.Add(result);
            }
            
            int totalZeros = _results.Sum(x => x.TotalZeros);

            foreach (var result in _results)
            {
                Console.WriteLine($"{result.Movement} : {result.StartResult} -> {result.EndResult} : {result.TotalZeros}");
            }
            
            Console.WriteLine($"Total zeros: {totalZeros}");
        }
        
        private static char IdentifyDirection(string rotation)
        {
            return rotation[0];
        }

        private static int IdentifyClicks(string rotation)
        {
            int clicks = int.Parse(rotation.Substring(1));
            
            return clicks;  
        }

        private static CombinationResult ApplyRotationBruteForce(int safeCombination, char direction, int clicks)
        {
            CombinationResult result;
            
            if (direction == 'R')
            {
                result = SimulateRightMovement(safeCombination,clicks);
            }
            else
            {
                result = SimulateLeftMovement(safeCombination,clicks);
            }
            
            return result;
        }
        
        private static CombinationResult SimulateLeftMovement(int safeCombination, int clicks)
        {
            CombinationResult result = new();
            int totalZeros = 0;
            int safeState = safeCombination;

            for (int i = 0; i < clicks; i++)
            {
                safeState--;

                if (safeState < 0)
                {
                    safeState = 99;
                }

                if (safeState == 0)
                {
                    totalZeros++;
                }
            }
            
            result.TotalZeros = totalZeros;
            result.Movement = $"R{clicks}";
            result.StartResult = safeCombination;
            result.EndResult = safeState; 
            
            return result;
            
        }

        private static CombinationResult SimulateRightMovement(int safeCombination, int clicks)
        {
            CombinationResult result = new();
            int totalZeros = 0;
            int safeState = safeCombination;

            for (int i = 0; i < clicks; i++)
            {
                safeState++;

                if (safeState > 99)
                {
                    safeState = 0;
                }

                if (safeState == 0)
                {
                    totalZeros++;
                }
            }
            
            result.TotalZeros = totalZeros;
            result.Movement = $"L{clicks}";
            result.StartResult = safeCombination;
            result.EndResult = safeState; 
            
            return result;
            
        }

        private static CombinationResult ApplyRotationReWrite(int safeCombination, char direction, int clicks)
        {
            int totalClicks = clicks / 100;
            int remainder = clicks % 100;
            
            
            int multiplier = direction;
            if (direction == 'R')
            {
                multiplier = 1;
            }
            else
            {
                multiplier = -1;
            }
            
            int movement = remainder * multiplier;
            int safeMovement = safeCombination + movement;
            int safeResult;

            if (safeMovement > 99)
            {
                safeResult = safeMovement-100;
                totalClicks++;
            }
            else if (safeMovement < 0)
            {
                safeResult = safeMovement+100;
                totalClicks++;
            }
            else
            {
                safeResult = safeMovement;
            }

            
            var result = new CombinationResult();
            result.Movement = $"{direction}{clicks}";
            result.EndResult = safeResult;
            result.TotalZeros = totalClicks;
            result.StartResult = safeCombination;
            
            return result;
        }

        private static CombinationResult ApplyRotation(int safeCombination,char direction, int clicks)
        {
            
            int multiplier;
            int totalClicks = 0;
            if (safeCombination == 0)
            {
                totalClicks--;
            }
            
            if (direction == 'R')
            {
                multiplier = 1;
            }
            else
            {
                multiplier = -1;
            }
            
            int remainderClicks = clicks % 100;
            totalClicks += clicks / 100;
            
            int movement = multiplier * remainderClicks;
            
            int newMovement = safeCombination + movement;

            if (newMovement > 99)
            {
                newMovement -= 100;
                totalClicks++;
            }
            else if (newMovement < 0)
            {
                newMovement += 100;
                totalClicks++;
            }
            else if (newMovement == 0)
            {
                totalClicks++;
            }
            

            var result = new CombinationResult();
            result.Movement = $"{direction}{clicks}";
            result.EndResult = newMovement;
            result.TotalZeros = totalClicks;
            return result;
        }
    }

    internal class CombinationResult
    {
        public string Movement { get; set; }
        public int EndResult { get; set; }
        public int StartResult { get; set; }
        
        public int TotalZeros { get; set; }
    }
}
// Identify Direction
// Identify The Clicks
// Create Global Ticker and ensure it wraps around at 100
// Create global to keep track of zeros

