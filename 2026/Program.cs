using _2026;
using _2026.Problems;

Console.WriteLine("Advent of Code 2026");

Console.WriteLine("\n_____Day 01_____");
Console.WriteLine(Day01.GetThreeMostCommonIDs(FileHelper.ReadLines("day01-1.txt"))); // Answer is 186276
Console.WriteLine(Day01.GetThreeMostCommonIDs(FileHelper.ReadLines("day01-input.txt"))); // Answer for me is 273992372
Console.WriteLine(Day01.GetThreeLeastCommonIDs(FileHelper.ReadLines("day01-1.txt"))); // Answer is 193050
Console.WriteLine(Day01.GetThreeLeastCommonIDs(FileHelper.ReadLines("day01-input.txt"))); // Answer for me is 100606968
