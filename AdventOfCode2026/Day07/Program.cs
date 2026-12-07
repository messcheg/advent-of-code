using AocHelper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design.Serialization;
using System.Diagnostics;
using System.IO.Pipes;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;

Run(@"..\..\..\example.txt", true);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    string supposedanswer1 = "10185,13797";
    string supposedanswer2 = "0,0";

    var S = File.ReadAllLines(inputfile).ToList();
    string answer1 = "";
    string answer2 = "";

    var rules = new List<(string node, char op, long x, long y, string from, string to)>();
    var positions = new Dictionary<string, (long x, long y)>();
    foreach (var s in S)
    {
        var s1 = s.Split(' ');
        string node = s1[0];
        switch (s1.Length)
        {
            case 4: // at
                var l1 = s1[3].Split(',').Select(long.Parse).ToArray();
                // rules.Add((node, 'a', l1[0], l1[1], "", ""));
                positions.Add(node, (l1[0], l1[1]));
                break;
            case 5: // from
                l1 = s1[2].Split(',').Select(long.Parse).ToArray();
                rules.Add((node, 'f', l1[0], l1[1], s1[4], ""));
                break;
            case 6: // between
                rules.Add((node, 'b', 0, 0, s1[3], s1[5]));
                break;
            default:
                break;
        }
    }

    var rules1 = rules.ToList();
    bool changed = true;
    while (rules1.Count > 0 && changed)
    {
        changed = false;
        var rules2 = rules1.GetRange(0, 0);
        foreach (var s in rules1)
        {
            if (s.op == 'f')
            {
                if (positions.TryGetValue(s.from, out var l))
                {
                    positions.Add(s.node, (l.x + s.x, l.y + s.y));
                    changed = true;
                }
                else rules2.Add(s);
            }
            else if (s.op == 'b')
            {
                if (positions.TryGetValue(s.from, out var lf) && positions.TryGetValue(s.to, out var lt))
                {
                    positions.Add(s.node, ((lf.x + lt.x) / 2, (lf.y + lt.y) / 2));
                    changed = true;
                }
                else rules2.Add(s);
            }
        }
        rules1 = rules2;
    }
    var shov = positions["SHOVEL"];
    answer1 = shov.x.ToString() + ',' + shov.y.ToString();

    // try to write it into functionns for x and for y
    // A is at x,y            =>     1*A              = (x,y)
    // A is x,y from B        =>     1*A + -1*B       = (x,y)
    // A is between B and C   =>    -2*A +  1*B + 1*C = (0,0)
    var equations = new List<(int number, Dictionary<string, double> factors, double x, double y)>();
    int rulenumber = 0;
    foreach (var s in S)
    {
        var s1 = s.Split(' ');
        string node = s1[0];
        switch (s1.Length)
        {
            case 4: // at
                var l1 = s1[3].Split(',').Select(long.Parse).ToArray();
                equations.Add((rulenumber, new Dictionary<string, double> { { node, 1L } }, l1[0], l1[1]));
                break;
            case 5: // from
                l1 = s1[2].Split(',').Select(long.Parse).ToArray();
                equations.Add((rulenumber, new Dictionary<string, double> { { node, 1L }, { s1[4], -1L } }, l1[0], l1[1]));
                break;
            case 6: // between
                equations.Add((rulenumber, new Dictionary<string, double> { { node, -2L }, { s1[3], 1L }, { s1[5], 1L } }, 0, 0));
                break;
            default:
                break;
        }
        rulenumber++;
    }

    (long x, long y) Solve(string node)
    {
        var usedequations = new HashSet<int>();

        var equationcandidates = equations.Where(eq => eq.factors.ContainsKey(node)).OrderBy(eq => eq.factors.Count).ToArray();
        if (equationcandidates.Length == 0) return (0, 0);
        var myEq = equationcandidates[0];
        usedequations.Add(myEq.number);
        var workFactors = myEq.factors.Select(x => (x.Key, (double)x.Value)).ToDictionary();
        double nodeVal = workFactors[node];
        workFactors.Remove(node);
        double xVal = myEq.x;
        double yVal = myEq.y;
        while (workFactors.Count > 0)
        {
            var nextFactor = workFactors.First();
            equationcandidates = equations
                .Where(eq => eq.factors.ContainsKey(nextFactor.Key) && !usedequations.Contains(eq.number))
                .OrderBy(eq => eq.factors.Count)
                .ToArray();
            var newEq = equationcandidates[0];
            usedequations.Add(newEq.number);
            var corr = -nextFactor.Value / newEq.factors[nextFactor.Key];
            xVal += corr * newEq.x;
            yVal += corr * newEq.y;
            foreach (var fac in newEq.factors)
            {
                if (workFactors.ContainsKey(fac.Key))
                {
                    workFactors[fac.Key] += corr * fac.Value;
                    if (workFactors[fac.Key] == 0) workFactors.Remove(fac.Key);
                }
                else
                {
                    workFactors.Add(fac.Key, corr * fac.Value);
                }
            }
            for (int i = 1; i < equationcandidates.Length; i++)
            {
                var corEq = equationcandidates[i];
            }
        }
        xVal = xVal / nodeVal;
        yVal = yVal / nodeVal;
        return ((long)xVal, (long)yVal);
    }

    void SolveAll()
    {
        var usedequations = new HashSet<int>();

        var equationcandidates = equations
                .Where(eq => !usedequations.Contains(eq.number))
                .OrderBy(eq => eq.factors.Count)
                .ToArray();
        while (equationcandidates.Length > 0)
        {
            var useEq = equationcandidates[0];
            usedequations.Add(useEq.number);
            var useFactors = useEq.factors.Select(x => (x.Key, (double)x.Value)).ToDictionary();
            var usefactor = useFactors.First();
            var equationstocorrect = equations
                    .Where(eq => eq.factors.ContainsKey(usefactor.Key) && eq.number != useEq.number)
                    .OrderBy(eq => eq.factors.Count)
                    .ToArray();

            foreach (var corEq in equationstocorrect)
            {
                var corFactors = corEq.factors;
                var corFactor = corFactors[usefactor.Key];
                var corr = -corFactor / usefactor.Value;
                var xVal = corEq.x + corr * useEq.x;
                var yVal = corEq.y + corr * useEq.y;
                foreach (var fac in useEq.factors)
                {
                    if (corFactors.ContainsKey(fac.Key))
                    {
                        corFactors[fac.Key] += corr * fac.Value;
                        if (corFactors[fac.Key] == 0) corFactors.Remove(fac.Key);
                    }
                    else
                    {
                        corFactors.Add(fac.Key, corr * fac.Value);
                    }
                }
                equations[corEq.number] = (corEq.number, corFactors, xVal, yVal);
            }
            equationcandidates = equations
                .Where(eq => !usedequations.Contains(eq.number))
                .OrderBy(eq => eq.factors.Count)
                .ToArray();
        }
        return;
    }
    SolveAll();

    var shov1 = Solve("SHOVEL");
    answer1 = shov1.x.ToString() + ',' + shov1.y.ToString();
    var x1 = Solve("X");
    answer2 = x1.x.ToString() + ',' + x1.y.ToString();


    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, supposedanswer2, isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

