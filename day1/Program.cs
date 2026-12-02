using System.Runtime.InteropServices;

var input = File
    .ReadAllLines("input.txt")
    .Select(int.Parse);

var dict = new Dictionary<int, int>();
foreach (var line in input) {
    ref var value = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, line, out var exists);
    value++;
}

var topThree = dict
    .OrderByDescending(kvp => kvp.Value)
    .Take(3);

var bottomThree = dict
    .OrderBy(kvp => kvp.Value)
    .Take(3);
    
var result = topThree.Aggregate(1, (current, kvp) => current * kvp.Key);
var resultBottom = bottomThree.Aggregate(1, (current, kvp) => current * kvp.Key);

Console.WriteLine(result);
Console.WriteLine(resultBottom);