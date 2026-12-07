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
    var positions = equations.
        Select(eq => (eq.factors.First(), eq.x, eq.y)).
        Select(eq1 => (eq1.Item1.Key, Value: (x: eq1.x / eq1.Item1.Value, y: eq1.y / eq1.Item1.Value))).
        ToDictionary();


    var shov1 = positions["SHOVEL"];
    answer1 = shov1.x.ToString() + ',' + shov1.y.ToString();

    if (positions.ContainsKey("X"))
    {
        var x1 = positions["X"];
        answer2 = x1.x.ToString() + ',' + x1.y.ToString();
    }

    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, "", isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

