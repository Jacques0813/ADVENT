using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
using static System.Net.Mime.MediaTypeNames;

namespace ADVENT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string baseDir = Path.Combine(AppContext.BaseDirectory, "Inputs");

            //string dirDay1 = Path.Combine(baseDir, "Day1.txt");
            //Day1(dirDay1);

            //string dirDay2 = Path.Combine(baseDir, "Day2.txt");
            //Day2(dirDay2);

            //string dirDay3 = Path.Combine(baseDir, "Day3.txt");
            //Day3(dirDay3);

            //string dirDay4 = Path.Combine(baseDir, "Day4.txt");
            //Day4(dirDay4);

            string dirDay5 = Path.Combine(baseDir, "Day5.txt");
            Day5(dirDay5);

            Console.ReadKey();
        }

        private static void Day1(string dir)
        {
            var lines = File.ReadAllLines(dir);

            string[] threeMostCommonValues = lines.GroupBy(n => n).OrderByDescending(g => g.Count()).Select(n => n.Key).Take(3).ToArray();
            int threeMostCommonMultiplication = 1;
            foreach (var commonValue in threeMostCommonValues)
            {
                threeMostCommonMultiplication = threeMostCommonMultiplication * int.Parse(commonValue);
            }
            Console.WriteLine("3 Most Common multiplied: " + threeMostCommonMultiplication);

            string[] threeLeastCommonValues = lines.GroupBy(n => n).OrderBy(g => g.Count()).Select(n => n.Key).Take(3).ToArray();
            int threeLeastCommonMultiplication = 1;
            foreach (var commonValue in threeLeastCommonValues)
            {
                threeLeastCommonMultiplication = threeLeastCommonMultiplication * int.Parse(commonValue);
            }
            Console.WriteLine("3 Least Common multiplied: " + threeLeastCommonMultiplication);
        }

        private static void Day2(string dir)
        {
            // Distance travelled in preset list
            var lines = File.ReadAllLines(dir);
            char[] distances = lines[0].ToCharArray();

            string normal = "roygbv";
            List<char> normalValues = normal.ToCharArray().ToList();

            char previousPosition = 'r';
            int finalDistance = 0;
            foreach (var distance in distances)
            {
                
                int currentIndex = normalValues.IndexOf(previousPosition);

                int nextIndex = normalValues.IndexOf(distance);

                finalDistance += nextIndex < currentIndex ? 6 - currentIndex + nextIndex : nextIndex == currentIndex ? 6 : nextIndex - currentIndex;
                previousPosition = distance;
            }

            Console.WriteLine("Final distance travelled: " + finalDistance);

            // Furthest distance travelled if you can rearrange the list as needed
            char nextCharToSearch = previousPosition;
            List<char> distancesList = distances.ToList();
            HashSet<char> removedValues = new HashSet<char>();
            int finalDistanceLongest = 0;

            while (distancesList.Count() > 0)
            {
                int? indexForFurthestChar = distancesList.IndexOf(nextCharToSearch);

                if (indexForFurthestChar > -1)
                {
                    // Add the maximum distance to the total calculation
                    int currentIndex = normalValues.IndexOf(previousPosition);

                    int nextIndex = normalValues.IndexOf(nextCharToSearch);

                    finalDistanceLongest += nextIndex < currentIndex ? 6 - currentIndex + nextIndex : nextIndex == currentIndex ? 6 : nextIndex - currentIndex;
                    previousPosition = distancesList[(int)indexForFurthestChar];
                    distancesList.RemoveAt((int)indexForFurthestChar);
                }
                else
                {
                    // Find the next closest value
                    removedValues.Add(nextCharToSearch);
                    int currentIndex = normalValues.Select((item, index) => new { item, index }).FirstOrDefault(x => x.item.Equals(previousPosition)).index;
                    int newFurthest = 5;

                    while (removedValues.Contains(nextCharToSearch))
                    {
                        int newIndexOfFurthest = currentIndex + newFurthest < normalValues.Count() ? currentIndex + newFurthest : currentIndex + newFurthest - 6;
                        nextCharToSearch = normalValues[newIndexOfFurthest];
                        newFurthest--;
                    }
                }
                    
            }

            Console.WriteLine("Final distance travelled for max: " + finalDistanceLongest);
        }

        private static void Day3(string dir)
        {
            var lines = File.ReadAllLines(dir);

            int smallestAxis = Math.Min(lines[0].Length, lines.Count());

            long squareCount = 0;

            for (int i = 0; i < lines.Count(); i++)
            {
                for (int j = 0; j < lines[0].Length; j++)
                {
                    if (lines[i][j] == '#')
                    {
                        for (int k = 1;  k < smallestAxis - Math.Max(i,j); k++)
                        {
                            int[] adjacentValue = { i + k, j + k };
                            if (lines[adjacentValue[0]][adjacentValue[1]] == '#')
                            {
                                if (lines[i][adjacentValue[1]] == '#' && lines[adjacentValue[0]][j] == '#')
                                {
                                    squareCount++;
                                }
                            }
                        }
                    }
                    
                }
            }

            Console.WriteLine("Square Count: " + squareCount);

            // Count includes rotated squares
            for (int i = 0; i < lines.Count(); i++)
            {
                for (int j = 0; j < lines[0].Length; j++)
                {
                    if (lines[i][j] == '#')
                    {
                        for (int rotationIntensity = 1; rotationIntensity < Math.Min(lines[0].Length, lines.Count()); rotationIntensity++)
                        {
                            // Change loop sometime
                            for (int k = 1; k < smallestAxis + rotationIntensity - Math.Max(i, j); k++)
                            {
                                int[] adjacentValue = { i + k, j + k };

                                if (adjacentValue[0] + rotationIntensity < Math.Min(lines.Count(), lines[0].Length) && adjacentValue[1] - rotationIntensity >= 0)
                                {
                                    int[] adjacentRotated = { adjacentValue[0] + rotationIntensity, adjacentValue[1] - rotationIntensity };
                                    if (lines[adjacentRotated[0]][adjacentRotated[1]] == '#')
                                    {
                                        if (adjacentRotated[0] - rotationIntensity >= 0 && j - rotationIntensity >= 0 && i + rotationIntensity < lines.Count() && adjacentRotated[1] + rotationIntensity < lines.Count())
                                        {
                                            if (lines[adjacentRotated[0] - rotationIntensity][j - rotationIntensity] == '#' && lines[i + rotationIntensity][adjacentRotated[1] + rotationIntensity] == '#')
                                            {
                                                squareCount++;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }

            Console.WriteLine("New Square Count: " + squareCount);
        }

        private static void Day4(string dir)
        {
            string[] lines = File.ReadAllLines(dir);
            int total = 0;

            // Convert to a single string
            //string singleLine = String.Join("", lines);
            //lines = new string[] { singleLine };

            foreach (var l in lines) 
            {
                string line = l.Trim();
                int minInstructions = line.Length;

                // Start from the least amount of instructions required which would be a character for eacg section
                for (int s = 1; s < line.Length; s++) 
                {
                    // Construct a list of equal sections.
                    decimal sectionCount = decimal.Divide(line.Length, s);
                    int roundedSectionCount = int.Parse(Math.Ceiling(sectionCount).ToString());

                    // Populate a list of sections
                    string tempLine = line;
                    List<string> sections = new List<string>();
                    for (int i = 1; i <= roundedSectionCount; i++)
                    {
                        // Append if not an equal amount of sections
                        if (tempLine.Length - s < 0)
                        {
                            tempLine = tempLine + new string('?', Math.Abs(tempLine.Length - s));
                        }
                        sections.Add(tempLine.Substring(0, s));
                        tempLine = tempLine.Remove(0, s);
                    }

                    // Construct a 2D char structure to compare values
                    List<char[]> sectionCharList = new List<char[]>();
                    foreach(string section in sections)
                    {
                        sectionCharList.Add(section.ToCharArray());
                    }

                    char[] placeHolder = (new string('?', s)).ToCharArray();

                    // Scan for ? values and check if it's already assigned
                    foreach(char[] sectionCharArray in sectionCharList)
                    {
                        for(int j = 0; j < sectionCharArray.Count(); j++)
                        {
                            if(sectionCharArray[j] != '?')
                            {
                                if (placeHolder[j] != '?' && placeHolder[j] != sectionCharArray[j])
                                {
                                    placeHolder[j] = '*';
                                    break;
                                }
                                else
                                {
                                    placeHolder[j] = sectionCharArray[j];
                                }
                            }
                        }
                    }

                    if (!placeHolder.Contains('*'))
                    {
                        //output = (new string(placeHolder)).Replace('?', 'r');
                        minInstructions = placeHolder.Length;
                        break;
                    }
                }
                total += minInstructions;
            }

            Console.WriteLine("Total instructions required: " + total);
        }

        private static void Day5(string dir)
        {
            string[] lines = File.ReadAllLines(dir);
        }

    }
}
