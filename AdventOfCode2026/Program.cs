using System.Diagnostics;

var lines = File.ReadAllLines("input.txt");

ISolvable<long> day = new Day11();
var start = Stopwatch.GetTimestamp();
var res1 = await day.SolvePart1Async(lines);
var elapsed = Stopwatch.GetElapsedTime(start);
Console.WriteLine($"Part 1: '{res1}', Elapsed: {elapsed.TotalMilliseconds:F3} ms");

start = Stopwatch.GetTimestamp();
var res2 = await day.SolvePart2Async(lines);
elapsed = Stopwatch.GetElapsedTime(start);
Console.WriteLine($"Part 2: '{res2}', Elapsed: {elapsed.TotalMilliseconds:F3} ms");