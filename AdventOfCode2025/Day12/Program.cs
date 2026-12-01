
using AocHelper;
using System.Collections;
using System.Data.SqlTypes;
using System.Diagnostics;

Run(@"..\..\..\example.txt", true);
Run(@"..\..\..\input.txt", false);

void Run(string inputfile, bool isTest)
{
    Stopwatch stopwatch = Stopwatch.StartNew();
    long supposedanswer1 = 2;
    long supposedanswer2 = 0;

    var S = File.ReadAllLines(inputfile);
    long answer1 = 0;
    long answer2 = 0;

    var shapes = new List<(bool[,] units, int totalunits)[]>();

    int i = 0;
    while (!S[i].Contains('x'))
    {
        var newshape = new string[3];
        newshape[0] = S[i + 1];
        newshape[1] = S[i + 2];
        newshape[2] = S[i + 3];
        i += 5;

        var binShapes = new bool[8, 3, 3];
        binShapes[0, 0, 0] = binShapes[1, 2, 0] = binShapes[2, 2, 2] = binShapes[3, 0, 2] = (newshape[0][0] == '#');
        binShapes[0, 1, 0] = binShapes[1, 2, 1] = binShapes[2, 1, 2] = binShapes[3, 0, 1] = (newshape[0][1] == '#');
        binShapes[0, 2, 0] = binShapes[1, 2, 2] = binShapes[2, 0, 2] = binShapes[3, 0, 0] = (newshape[0][2] == '#');
        binShapes[0, 0, 1] = binShapes[1, 1, 0] = binShapes[2, 2, 1] = binShapes[3, 1, 2] = (newshape[1][0] == '#');
        binShapes[0, 1, 1] = binShapes[1, 1, 1] = binShapes[2, 1, 1] = binShapes[3, 1, 1] = (newshape[1][1] == '#');
        binShapes[0, 2, 1] = binShapes[1, 1, 2] = binShapes[2, 0, 1] = binShapes[3, 1, 0] = (newshape[1][2] == '#');
        binShapes[0, 0, 2] = binShapes[1, 0, 0] = binShapes[2, 2, 0] = binShapes[3, 2, 2] = (newshape[2][0] == '#');
        binShapes[0, 1, 2] = binShapes[1, 0, 1] = binShapes[2, 1, 0] = binShapes[3, 2, 1] = (newshape[2][1] == '#');
        binShapes[0, 2, 2] = binShapes[1, 0, 2] = binShapes[2, 0, 0] = binShapes[3, 2, 0] = (newshape[2][2] == '#');
        for (int ori = 0; ori < 4; ori++)
        {
            binShapes[ori + 4, 0, 0] = binShapes[ori, 2, 0];
            binShapes[ori + 4, 0, 1] = binShapes[ori, 2, 1];
            binShapes[ori + 4, 0, 2] = binShapes[ori, 2, 2];
            binShapes[ori + 4, 1, 0] = binShapes[ori, 1, 0];
            binShapes[ori + 4, 1, 1] = binShapes[ori, 1, 1];
            binShapes[ori + 4, 1, 2] = binShapes[ori, 1, 2];
            binShapes[ori + 4, 2, 0] = binShapes[ori, 0, 0];
            binShapes[ori + 4, 2, 1] = binShapes[ori, 0, 1];
            binShapes[ori + 4, 2, 2] = binShapes[ori, 0, 2];
        }

        var optimizes = new Dictionary<string, (bool[,] units, int totalunits)>();
        for (int ori = 0; ori < 8; ori++)
        {
            int totalunits = 0;
            var crs = new char[9];
            for (int x = 0; x < 3; x++)
                for (int y = 0; y < 3; y++)
                    if (binShapes[ori, x, y])
                    {
                        totalunits++;
                        crs[x + 3 * y] = '#';
                    }
                    else crs[x + 3 * y] = '.';
            var s3 = new string(crs);
            if (!optimizes.ContainsKey(s3))
            {
                var b1 = new bool[3, 3];
                for (int x = 0; x < 3; x++)
                    for (int y = 0; y < 3; y++)
                        b1[x, y] = binShapes[ori, x, y];
                optimizes[s3] = (b1, totalunits);
            }
        }
        shapes.Add(optimizes.Values.ToArray());
    }
    

    while (i < S.Length)
    {
        var s1 = S[i].Split(": ");
        var size = s1[0].Split('x').Select(int.Parse).ToArray(); 
        var fitshapes = s1[1].Split(' ').Select(int.Parse).ToArray();
        if (ShapesFit(size, fitshapes, shapes)) answer1++;
        i++;
    }

    Aoc.w(1, answer1, supposedanswer1, isTest);
    Aoc.w(2, answer2, supposedanswer2, isTest);
    Console.WriteLine("Duration: " + stopwatch.ElapsedMilliseconds.ToString() + " miliseconds.");
}

bool ShapesFit(int[] size, int[] fitshapes, List<(bool[,] units, int totalunits)[]> shapes)
{
    // var work = new PriorityQueue<(BitArray area, int x, int y, int shapetofit, int orientation, int[] shapesleft), int>();
    var work = new Stack<(BitArray area, int x, int y, int shapetofit, int orientation, int[] shapesleft)>();
    int X = size[0];
    int Y = size[1];
    work.Push((new BitArray(X * Y), 0, 0, 0, 0, fitshapes));
    //work.Enqueue((new BitArray(X * Y), 0, 0, 0, 0, fitshapes),0);
    bool first = true;
    while (work.Count > 0)
    {
        //var cur = work.Dequeue();
        var cur = work.Pop();
        var x = cur.x;
        var y = cur.y;
        var newShapesleft = cur.shapesleft.ToArray();
        var area = cur.area;
        if (!first)
        {
            area = new BitArray(X * Y);
            for (int i = 0; i < area.Length; i++)
            {
                area[i] = cur.area[i];
            }

            if (cur.shapetofit >= 0)
            {
                newShapesleft[cur.shapetofit]--;
                var shape = shapes[cur.shapetofit][cur.orientation];
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                    {
                        var (x1, y1) = (x + i, y + j);
                        if (shape.units[i, j])
                            if (x1 < X && y1 < Y)
                                area[x1 + X * y1] = true;
                    }
            }

            x++;
            if (x == X - 2)
            {
                x = 0;
                y++;
            }
        }
        //DisplayShape(area, X, Y, "x:" + x + ",y:" + y + ",shape:" + cur.shapetofit);
        if (newShapesleft.Sum() == 0) return true;
        first = false;
        int spaceleft = (Y - y) * X + X - x;
        int unitsleft = newShapesleft.Zip(shapes).Select(a => a.First * a.Second[0].totalunits).Sum();
        if (y < Y - 2 && spaceleft > unitsleft)
        {
            //work.Enqueue((area, x, y, -1, 0, newShapesleft) , unitsleft + unitsleft - spaceleft);
            bool ready = true;
            bool somethingfitted = false;
            if (!somethingfitted) work.Push((area, x, y, -1, 0, newShapesleft));
            for (int nextShape = 0; nextShape < newShapesleft.Length; nextShape++)
            {
                if (newShapesleft[nextShape] > 0)
                {
                    ready = false;

                    var nextshapeAppear = shapes[nextShape];
                    for (int orientation = 0; orientation < nextshapeAppear.Length; orientation++)
                    {
                        bool fits = somethingfitted = true;
                        for (int i = 0; i < 3; i++)
                            for (int j = 0; j < 3; j++)
                            {
                                var (x1, y1) = (x + i, y + j);
                                if (nextshapeAppear[orientation].units[i, j] &&
                                    (x1 >= X || y1 >= Y || area[x1 + X * y1])) fits = false;
                            }
                        //if (fits) work.Enqueue((area, x, y, nextShape, orientation, newShapesleft), unitsleft + unitsleft - spaceleft);
                        if (fits)
                        {
                            work.Push((area, x, y, nextShape, orientation, newShapesleft));
                            somethingfitted = true;
                        }
                    }
                }
            }
            if (ready) return true;
         
        }
    }
    return false;
}

void DisplayShape(BitArray shape, int X, int Y, string title)
{
    Console.WriteLine("----------------[ " + title + " ]--------------------");
    int idx = 0;
    for (int y = 0; y < Y; y++)
    {
        for (int x = 0; x < X; x++)
        {
            if (shape[idx]) Console.Write('#');
            else Console.Write('.');
            idx++;
        }
        Console.WriteLine();
    }
    Console.WriteLine("-----------------------------------------------------");

}