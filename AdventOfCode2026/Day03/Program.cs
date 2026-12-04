using AocHelper;
using System.Diagnostics;

Run(@"..\..\..\example.txt", true);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    long supposedanswer1 = 2;
    long supposedanswer2 = 000;

    var S = File.ReadAllLines(inputfile).ToList(); ;
    long answer1 = 0;
    long answer2 = 0;
    var X = S[0].Length;
    var Y = S.Count;

    bool HasSpot(int y1, int x1)
    {
        if (y1 < 0 || x1 < 0 || y1 >= Y || x1 >= X) return false;
        return S[y1][x1] == '#';
    }

    for (int x = 0; x < X - 1; x++)
    {
        for (int y = 0; y < Y - 1; y++)
        {
            if (HasSpot(y, x))
            {
                int dmax = int.Min(Y - 1 - y, X - 1 - x);
                for (int d = 1; d <= dmax; d++)
                {
                    int dmax2 = int.Min(Y - y, x);
                    for (int d2 = 0; d2 <= dmax2; d2++)
                    {
                        if (HasSpot(y + d2, x + d) && HasSpot(y + d2 + d, x + d - d2) && HasSpot(y + d, x - d2))
                        {
                            answer2++;
                            if (d2 == 0) answer1++;
                        }
                    }
                }
            }
        }
    }

    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, supposedanswer2, isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

