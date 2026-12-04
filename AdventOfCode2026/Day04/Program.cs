using AocHelper;
using System.Diagnostics;
using System.Text;

Run(@"..\..\..\example.txt", true, 1);
Run(@"..\..\..\example2.txt", true, 2);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest, int checkpart = 0)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    long supposedanswer1 = 16;
    long supposedanswer2 = 16;

    var S = File.ReadAllLines(inputfile).ToList();
    long answer1 = 0;
    long answer2 = 0;

    bool CanBePrinted(string instr, string barcode)
    {
        int icnt = 0;
        var instrarr = instr.ToCharArray();
        foreach (char c in barcode)
        {
            if (c != '?')
            {
                if (instrarr[icnt] == '?') instrarr[icnt] = c;
                else if (c != instrarr[icnt]) return false;
            }
            icnt++;
            if (icnt == instr.Length) icnt = 0;
        }
        return true;
    }


    string GetInstruction(string barcode)
    {
        for (int size = 1; size <= barcode.Length; size++)
        {
            string instr = barcode[0..size];
            var newWork = new List<string>();
            if (CanBePrinted(instr, barcode)) return instr;
        }
        return "";
    }

    var sb = new StringBuilder();
    foreach (var s in S)
    {
        answer1 += GetInstruction(s).Length;
        sb.Append(s);
    }
    answer2 = GetInstruction(sb.ToString()).Length;

    Aoc.w(1, answer1, supposedanswer1, checkpart == 1);
    Aoc.w(2, answer2, supposedanswer2, checkpart == 2);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

