using AocHelper;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.IO.Pipes;
using System.Security.Cryptography.X509Certificates;
using System.Text;

Run(@"..\..\..\example.txt", true);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    long supposedanswer1 = 6;
    long supposedanswer2 = 0;

    var S = File.ReadAllLines(inputfile);
    long answer1 = 0;
    long answer2 = 0;

    var myGrid = new Dictionary<long, HashSet<long>>();

    foreach (var s in S)
    {
        var s1 = s.Split('-');
        var n1 = long.Parse(s1[0]);
        HashSet<long> l1;
        if (!myGrid.TryGetValue(n1, out l1))
        {
            myGrid[n1] = l1 = new HashSet<long>();
        }
        foreach (var s2 in s1[1].Split(','))
        {
            var n2 = long.Parse(s2);
            l1.Add(n2);
            HashSet<long> l2;
            if (!myGrid.TryGetValue(n2, out l2))
            {
                myGrid[n2] = l2 = new HashSet<long>();
            }
            l2.Add(n1);
        }
    }

    long d(long xa, long ya, long xb, long yb)
    {
        return long.Abs(xa - xb) + long.Abs(ya - yb);
    }


    // make a distance table
    string coords = "<not set>";
    long middle = -1;
    long shortdist = 0;
    foreach (var n in myGrid.Keys)
    {
        var distances = new Dictionary<long, long>();
        var visited = new HashSet<long>();
        var work = new PriorityQueue<long, long>();
        work.Enqueue(n, 0);
        while (work.Count != 0)
        {
            var cur = work.Dequeue();
            if (!visited.Contains(cur))
            {
                visited.Add(cur);
                var neigh = myGrid[cur];
                var dist = cur == n ? 1 : distances[cur] + 1;
                foreach (var nb in neigh)
                {
                    if (!visited.Contains(nb))
                    {
                        if (!distances.ContainsKey(nb) || distances[nb] > dist)
                        {
                            distances[nb] = dist;
                            work.Enqueue(nb, dist);
                        }
                    }
                }
            }
        }
        long maxdist = distances.Values.Max();
        if (middle == -1 || maxdist < shortdist)
        {
            middle = n;
            shortdist = maxdist;
        }
    }

    Console.WriteLine("Duration Part I: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
    stopwatch.Reset();
    stopwatch.Start();

    var realGridA = new Dictionary<long, (long x, long y)>();
    var realGridB = new Dictionary<(long x, long y), long>();

    if (myGrid.ContainsKey(2026))
    {
        var options = new Dictionary<long, HashSet<(long x, long y)>>();
        options[1] = new HashSet<(long x, long y)>(new[] { (47L, 30L) });
        options[2] = new HashSet<(long x, long y)>(new[] { (29L, 59L) });
        options[3] = new HashSet<(long x, long y)>(new[] { (56L, 35L) });
        var work1 = new HashSet<long>(new[] { 1L, 2L, 3L });
        while (work1.Count > 0)
        {
            var work2 = new HashSet<long>();
            foreach (var cur in work1)
            {
                if (options.TryGetValue(cur, out var opts))
                {
                    if (opts.Count == 1)
                    {
                        var o = opts.First();
                        realGridA.Add(cur, o);
                        realGridB.Add(o, cur);
                        options.Remove(cur);
                        foreach (var n1 in options.Keys.ToArray())
                            if (options[n1].Contains(o))
                            {
                                options[n1].Remove(o);
                                work2.Add(n1);
                            }
                    }
                    // discover subnodes
                    foreach (long n in myGrid[cur])
                    {
                        if (realGridA.ContainsKey(n))
                        {
                            if (opts.Count > 1)
                            {
                                var pos = realGridA[n];
                                var opts1 = opts.ToHashSet();
                                foreach (var opt in opts)
                                {
                                    if (d(opt.x, opt.y, pos.x, pos.y) != 1 || realGridB.ContainsKey(opt)) opts1.Remove(opt);
                                }
                                if (opts1.Count < opts.Count)
                                {
                                    options[cur] = opts1;
                                    work2.Add(cur);
                                }

                            }
                        }
                        else
                        {
                            if (!options.TryGetValue(n, out var opts1))
                            {
                                opts1 = new HashSet<(long x, long y)>();
                                foreach (var opt in opts)
                                {
                                    void AddOpt(long x, long y)
                                    {
                                        if (!realGridB.ContainsKey((x, y))) opts1.Add((x, y));
                                    }
                                    AddOpt(opt.x + 1, opt.y);
                                    AddOpt(opt.x - 1, opt.y);
                                    AddOpt(opt.x, opt.y + 1);
                                    AddOpt(opt.x, opt.y - 1);
                                }
                                options.Add(n, opts1);
                                work2.Add(n);
                            }
                            else
                            {
                                var opts2 = new HashSet<(long x, long y)>();
                                var opts3 = new HashSet<(long x, long y)>();
                                foreach (var opt in opts)
                                {
                                    foreach (var opt1 in opts1)
                                    {
                                        if (d(opt.x, opt.y, opt1.x, opt1.y) == 1)
                                        {
                                            if (!realGridB.ContainsKey(opt)) opts3.Add(opt);
                                            if (!realGridB.ContainsKey(opt1)) opts2.Add(opt1);
                                        }
                                    }
                                }
                                if (opts1.Count > opts2.Count)
                                {
                                    options[n] = opts2;
                                    work2.Add(n);
                                }
                                if (opts.Count > opts3.Count && opts3.Count != 0)
                                {
                                    options[cur] = opts3;
                                    work2.Add(cur);
                                }
                            }
                        }
                    }
                }
                if (work2.Count == 0 && myGrid.Count != realGridA.Count)
                {
                    foreach (var n1 in options.Keys.ToArray())
                        foreach (var pos in realGridA.Values)
                            if (options[n1].Contains(pos))
                            {
                                options[n1].Remove(pos);
                                work2.Add(n1);
                            }
                }
                work1 = work2;
            }
        }
        coords = realGridA[2026].x.ToString() + "," + realGridA[2026].y.ToString();
    }
    // centre is the part with the shortes max distance
    answer1 = middle;
    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, coords, "<not set>", isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

