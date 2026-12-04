
using System.Diagnostics;
using System.Runtime.CompilerServices;


var lines = GetInput();
if (lines.Length == 0) return;
if (!ParseLines(lines, out var grid))
{
    Console.WriteLine("Failed to parse grid");
    return;
}

Console.WriteLine();
Console.WriteLine();
var totalSquares = Search(grid);
Console.WriteLine($"Contains {totalSquares} squares total");

Console.ReadKey();

int Search(Grid grid)
{
    var kernelMaxSize = Math.Min(grid.Width, grid.Height);
    int count = 0;
    for (int i=1;i<=kernelMaxSize;i++)
    {
        var num = KernelSearch(grid,i);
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
    for (int y=0;y<maxY;y++)
    {
        for (int x=0;x<maxX;x++)
        {
            if (grid[x,y] && grid[x+kernelSize,y] && grid[x,y+kernelSize] && grid[x+kernelSize,y+kernelSize])
                count++;
        }
    }
    return count;
}

bool ParseLines(string[] lines, out Grid grid)
{
    grid = new Grid(0,0);

    if (lines[0].Length == 0)
        return false;
    var len = lines[0].Length;    
    grid = new Grid(len, lines.Length);
    int y=0;
    foreach(var line in lines)
    {
        if (line.Length != len)
            return false;                
        for (int i=0;i<len;i++)
            grid[i,y] = line[i] == '#';                    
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

class Grid
{
    bool[] gridData = Array.Empty<bool>();

    public int Width {get;}
    public int Height {get;}

    public bool this[int x, int y]
    {
        get=> gridData[x + y * Width];
        set => gridData[x + y * Width]=value;
    }

    public Grid(int width, int height)
    {
        Width = width;
        Height = height;
        gridData = new bool[width * height];
    }
}
