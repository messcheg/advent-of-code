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
    string supposedanswer1 = "dceacbed";
    string supposedanswer2 = "edebcaac";

    var S = File.ReadAllLines(inputfile).ToList();
    string answer1 = "";
    string answer2 = "";

    string seed = S[0].Split(' ')[1];
    long pass_start = long.Parse(S[1].Split(' ')[2]);
    int pass_len = int.Parse(S[2].Split(' ')[2]);

    char GetCaracterAt(long index)
    {
        int offset = seed.Length;

        if (index < offset)
        {
            return seed[(int)index];
        }
        else
        {
            long blocksize = 1;
            long totalsize = offset;
            while (totalsize + blocksize <= index)
            {
                totalsize += blocksize;
                blocksize++;
            }
            long copiedfrom = blocksize + blocksize - 2 - (index - totalsize);
            return GetCaracterAt(copiedfrom);
        }
    }

    string test = "";
    for (int i = 0; i < 70; i++)
    {
        test += GetCaracterAt(i);
    }
    Console.WriteLine(test);

    for (int i = 0; i < pass_len; i++)
    {
        answer1 += GetCaracterAt(pass_start - 1 + i);
    }

    long additionforpart2 = 100000000000000;
    for (int i = 0; i < pass_len; i++)
    {
        answer2 += GetCaracterAt(pass_start + additionforpart2 - 1 + i);
    }

    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, supposedanswer2, isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}


