using AocHelper;
using System.Diagnostics;

Run(@"..\..\..\example.txt", true);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    long supposedanswer1 = 16;
    long supposedanswer2 = 000;

    var S = File.ReadAllLines(inputfile).ToList();
    long answer1 = 0;
    long answer2 = 0;

    bool CanBePrinted(string instr, string barcode)
    {
        int icnt = 0;
        foreach (char c in barcode)
        {
            if (c != '?' && c != instr[icnt]) return false;
            icnt++;
            if (icnt == instr.Length) icnt = 0;
        }
        return true;
    }


    foreach (var s in S)
    {
        var work = new string[] { "" }.ToList();
        bool ready = false;
        for (int size = 0; size < s.Length; size++)
        {
            string color = s[size].ToString();
            if (color == "?") color = "roygbv";

            var newWork = new List<string>();
            foreach (var w in work)
            {
                foreach (char c in color)
                {
                    string nw = w + c;
                    if (CanBePrinted(nw, s))
                    {
                        ready = true; break;
                    }
                    newWork.Add(nw);
                }
                if (ready) break;
            }
            if (ready)
            {
                answer1 += size + 1;
                break;
            }
            work = newWork;
        }
    }

    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, supposedanswer2, isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

