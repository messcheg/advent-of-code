using AocHelper;
using System.Diagnostics;
using System.IO.Pipes;
using System.Security.Cryptography.X509Certificates;
using System.Text;

Run(@"..\..\..\example.txt", true);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    long supposedanswer1 = 4268;
    long supposedanswer2 = 35332647;

    var S = File.ReadAllText(inputfile).Split(' ').ToList();
    long answer1 = 0;
    long answer2 = 0;

    int GetVal(char v)
    {
        return (v - '0');
    }

    long ExecuteSingle(long previous, string instr)
    {
        switch (instr[1])
        {
            case 'b': // backspace
                return previous / 10;
            case 'o': // octal
                return long.Parse(Convert.ToString(previous, 8));
            case '*': // times
                return previous * GetVal(instr[2]);
            case '/': // div
                return previous / GetVal(instr[2]);
            default: // + or ->
                if (instr.Length == 6)
                {
                    return long.Parse(previous.ToString().Replace(instr[1], instr[4]));
                }
                else return long.Parse(previous.ToString() + instr[1].ToString());
        }
    }

    var work = new Queue<(long display, string instruction, int level)>();
    var foundNumbers2 = new HashSet<long>();
    foundNumbers2.Add(0);
    var foundNumbers1 = new HashSet<long>();
    foundNumbers1.Add(0);

    for (int i = 0; i < S.Count; i++) work.Enqueue((0, S[i], 0));
    while (work.Count > 0)
    {
        var s = work.Dequeue();
        var res1 = ExecuteSingle(s.display, s.instruction);
        if (res1 < 10000 && !foundNumbers2.Contains(res1))
        {
            for (int i = 0; i < S.Count; i++) work.Enqueue((res1, S[i], s.level + 1));
            foundNumbers2.Add(res1);
            if (s.level < 3) foundNumbers1.Add(res1);
        }
    }

    answer1 = foundNumbers1.Sum();
    answer2 = foundNumbers2.Sum();

    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, supposedanswer2, isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

