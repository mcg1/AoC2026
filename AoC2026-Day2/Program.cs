using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

Console.WriteLine("Hello, World!");

const bool UseSample = false;
const string WaypointOrder = "roygbv";

var instructionSets = System.IO.File.ReadAllLines(UseSample ? "SampleInput.txt" : "input.txt");

Dictionary<char, int> waypointPositions = new();
for (int i = 0; i < WaypointOrder.Length; i++)
    waypointPositions[WaypointOrder[i]] = i;


foreach (var instruction in instructionSets)
{
    var instructionTrimmed = instruction.Trim();
    var count = EvaluateSequence(instructionTrimmed);
    if (UseSample)
        Console.WriteLine($"Instruction {instructionTrimmed} = {count}");
    else
        Console.WriteLine($"Travel Distance = {count}");
}

Console.ReadKey();

Console.WriteLine("Pt 2");

foreach (var instruction in instructionSets)
{
    var instructionTrimmed = instruction.Trim();
    var reordered = GroupSequence(instructionTrimmed);
    var count = EvaluateSequence(reordered);
    if (UseSample)
        Console.WriteLine($"Instruction {instructionTrimmed} = {reordered} = {count}");
    else
        Console.WriteLine($"Travel Distance = {count}");
}

Console.ReadKey();

string GroupSequence(string sequence)
{
    Dictionary<char, int> waypointCount = new();
    for (int i = 0; i < WaypointOrder.Length; i++)
        waypointCount[WaypointOrder[i]] = 0;
    foreach (var c in sequence)
        waypointCount[c]++;
    var seq = WaypointOrder[1..];
    string order = "r";
    char lastChar = 'r';
    for (int i = 0; i < WaypointOrder.Length; i++)
    {
        var cindex = waypointPositions[lastChar];
        char mChar = ' ';
        int dMax = 0;
        foreach (var d in waypointCount)
        {
            if (d.Key == lastChar) continue;
            if (d.Value == 0) continue;
            var dist = waypointPositions[d.Key];
            if (dist <= cindex)
                dist = WaypointOrder.Length - (cindex - dist);
            else
                dist =  dist - cindex;
            if (dist <= dMax) continue;
            if (order.Contains(d.Key)) continue;
            dMax = dist;
            mChar = d.Key;
        }
        if (mChar == ' ') continue;
        order += mChar;
        lastChar = mChar;
    }
    StringBuilder sb = new StringBuilder();
    foreach (var c in order)
        sb.Append(c, waypointCount[c]);
    return sb.ToString();
}


int EvaluateSequence(string sequence)
{
    int position = 0;
    int travelDist = 0;
    foreach (var instruction in sequence)
    {
        var nextPos = waypointPositions[instruction];
        if (nextPos <= position)
            travelDist += WaypointOrder.Length - (position - nextPos);
        else
            travelDist += nextPos - position;
        position = nextPos;
    }
    return travelDist;
}