using System;

const bool useSampleInput = false;

var lines = System.IO.File.ReadAllLines(useSampleInput ? "InputSample.txt" : "Input.txt");
Dictionary<int, ItemValueCount> numberCounts = new();

foreach (var line in lines)
{
    var lineClean = line.Trim();
    if (string.IsNullOrEmpty(lineClean))
        continue;
    if (!int.TryParse(lineClean, out var lineValue))
    {
        Console.WriteLine($"Failed to decode line with text {line}");
        continue;
    }
    if (!numberCounts.TryGetValue(lineValue, out var itemCounter))
        numberCounts[lineValue] = itemCounter = new ItemValueCount(lineValue,0);
    itemCounter.Count++;
}

var countsList = numberCounts.Values.ToArray();
countsList.Sort((vc1,vc2)=>vc2.Count.CompareTo(vc1.Count));

Console.WriteLine("Most Counts:");
long multiple = 1;
for(int i=0;i<3;i++)
{
    var t = countsList[i];
    Console.WriteLine($"Number = {t.Number}, Count = {t.Count}");
    multiple *= t.Number;
}
Console.WriteLine();
Console.WriteLine($"Mutiple of highest = {multiple}");

Console.WriteLine("Least Counts:");
multiple = 1;
for(int i=0;i<3;i++)
{
    var t = countsList[countsList.Length-1-i];
    Console.WriteLine($"Number = {t.Number}, Count = {t.Count}");
    multiple *= t.Number;
}
Console.WriteLine();
Console.WriteLine($"Mutiple of lowest = {multiple}");

Console.ReadKey();



class ItemValueCount (int Number, int Count)
{
    public int Number = Number;
    public int Count = Count; 
}