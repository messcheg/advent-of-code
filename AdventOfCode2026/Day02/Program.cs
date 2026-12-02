using AocHelper;
using System.Diagnostics;

Run(@"..\..\..\example.txt", true);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    long supposedanswer1 = 16;
    long supposedanswer2 = 0;

    var S = File.ReadAllText(inputfile);
    long answer1 = 0;
    long answer2 = 0;

    var waypoints = "roygbv";
    int pos = 0;
    int len = waypoints.Length;
    var dict = new Dictionary<char, int>();
    for (int i = 0; i < waypoints.Length; i++) dict[waypoints[i]] = i;

    foreach (var c in S)
    {
        var newpos = dict[c];
        int dist = newpos - pos;
        if (dist <= 0) dist += len;
        answer1 += dist;
        pos = newpos;
    }

    var bestorder = "rvbgyo";
    var dict1 = new Dictionary<char, int>();

    foreach (var c in S)
    {
        if (dict1.ContainsKey(c)) dict1[c] += 1; else dict1[c] = 0;
    }

    pos = 0;
    foreach (var c in bestorder)
    {
        if (dict1.ContainsKey(c))
        {
            var newpos = dict[c];
            int dist = newpos - pos;
            if (dist <= 0) dist += len;
            answer2 += dist + len * dict1[c];
            pos = newpos;
        }
    }
    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, supposedanswer2, isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

