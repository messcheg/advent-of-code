using AocHelper;
using System.Diagnostics;

Run(@"..\..\..\example.txt", true);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    long supposedanswer1 = 186276;
    long supposedanswer2 = 193050;

    var S = File.ReadAllLines(inputfile).Select(long.Parse).ToList();
    long answer1 = 0;
    long answer2 = 0;

    var dict = new Dictionary<long, long>();

    foreach (var s in S)
    {
        if (dict.ContainsKey(s)) dict[s] += 1;
        else dict[s] = 1;
    }

    var result1 = dict.OrderByDescending(x => x.Value).ToList();
    answer1 = result1[0].Key * result1[1].Key * result1[2].Key;
    answer2 = result1[^1].Key * result1[^2].Key * result1[^3].Key;

    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, supposedanswer2, isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

