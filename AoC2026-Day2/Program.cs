using System.Runtime.CompilerServices;

Console.WriteLine("Hello, World!");

const bool UseSample = false;
const string WaypointOrder = "roygbv";

var instructionSets = System.IO.File.ReadAllLines(UseSample ? "SampleInput.txt" : "input.txt");

Dictionary<char, int> waypointPositions = new();
for (int i = 0; i < WaypointOrder.Length; i++)
    waypointPositions[WaypointOrder[i]] = i;


foreach(var instruction in instructionSets)
{
    var instructionTrimmed = instruction.Trim();
    var count = EvaluateSequence(instructionTrimmed);
    if (UseSample)
        Console.WriteLine($"Instruction {instructionTrimmed} = {count}");
    else
        Console.WriteLine($"Travel Distance = {count}");
}

Console.ReadKey();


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