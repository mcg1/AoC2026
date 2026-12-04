
using System.Collections;
using System.Diagnostics;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;


//var lines = GetInput();
var lines = InputMaster.InputText.Split(Environment.NewLine);
if (lines.Length == 0) return;
if (!ParseLines(lines, out var grid))
{
    Console.WriteLine("Failed to parse grid");
    return;
}
HashSet<ulong> quads = new();
Console.WriteLine();
Console.WriteLine();
var totalSquares = Search(grid, true);
Console.WriteLine($"Contains {totalSquares} squares total");

Console.ReadKey();

int KernelSearchHorridRotate(Grid grid, int kernelSize)
{

    var check = (int x, int y) => (x > -1) && (y > -1) && (x < grid.Width) && (y < grid.Height);
    int count = 0;

    for (int y = 0; y < grid.Height; y++)
    {
        for (int x = 0; x < grid.Width; x++)
        {

            //Misses some..
            //for (double a = 0; a < 90; a += 1)
            //{
            //double xd = kernelSize * Math.Cos(a * Math.PI / 180);
            //double yd = kernelSize * Math.Sin(a * Math.PI / 180);
            //int xdi = (int)Math.Round(xd, 0);
            //int ydi = (int)Math.Round(yd, 0);
            for (int xdi = 0; xdi < kernelSize; xdi++)
            {
                int ydi = kernelSize - xdi;

                if (!grid[x, y]) continue;
                var p1 = x + grid.Width * y;
                //tr
                var nx = x + xdi;
                var ny = y + ydi;
                if (!check(nx, ny)) continue;
                if (!grid[nx, ny]) continue;
                var p2 = nx + grid.Width * ny;
                //bl
                nx = x - ydi;
                ny = y + xdi;
                if (!check(nx, ny)) continue;
                if (!grid[nx, ny]) continue;
                var p3 = nx + grid.Width * ny;

                //br
                nx += xdi;
                ny += ydi;
                if (!check(nx, ny)) continue;
                if (!grid[nx, ny]) continue;
                var p4 = nx + grid.Width * ny;
                var q = GetHash(p1, p2, p3, p4);
                if (quads.Contains(q))
                    continue;
                count++;
                quads.Add(q);
            }

        }
    }
    return count;
}

int Search(Grid grid, bool rotate = false)
{
    var kernelMaxSize = Math.Min(grid.Width, grid.Height);
    int count = 0;
    for (int i = 1; i <= kernelMaxSize; i++)
    {
        var num = rotate ? KernelSearchHorridRotate(grid, i) : KernelSearch(grid, i);
        count += num;
        Console.WriteLine($"Contains {num} squares at size {i}x{i}");
    }
    return count;
}

int KernelSearch(Grid grid, int kernelSize)
{
    var maxX = grid.Width - kernelSize;
    var maxY = grid.Height - kernelSize;
    int count = 0;
    for (int y = 0; y < maxY; y++)
    {
        for (int x = 0; x < maxX; x++)
        {
            if (grid[x, y] && grid[x + kernelSize, y] && grid[x, y + kernelSize] && grid[x + kernelSize, y + kernelSize])
                count++;
        }
    }
    return count;
}

bool ParseLines(string[] lines, out Grid grid)
{
    grid = new Grid(0, 0);

    if (lines[0].Length == 0)
        return false;
    var len = lines[0].Length;
    grid = new Grid(len, lines.Length);
    int y = 0;
    foreach (var line in lines)
    {
        if (line.Length != len)
            return false;
        for (int i = 0; i < len; i++)
            grid[i, y] = line[i] == '#';
        y++;
    }
    return true;
}


string[] GetInput()
{
    List<string> lines = new List<string>();
    Console.WriteLine("Paste Input:");
    while (true)
    {
        var line = Console.ReadLine().Trim();
        if (string.IsNullOrEmpty(line)) break;
        lines.Add(line);
    }
    return lines.ToArray();
}

ulong GetHash(int v1, int v2, int v3, int v4)
{
    int[] values = [v1, v2, v3, v4];
    values.Sort();
    ulong hash = 0;
    for (int i = 0; i < 4; i++)
    {
        hash <<= 31;
        hash |= (ulong)values[i];
    }
    return hash;
}

class Grid
{
    bool[] gridData = Array.Empty<bool>();

    public int Width { get; }
    public int Height { get; }

    public bool this[int x, int y]
    {
        get => gridData[x + y * Width];
        set => gridData[x + y * Width] = value;
    }

    public Grid(int width, int height)
    {
        Width = width;
        Height = height;
        gridData = new bool[width * height];
    }
}


