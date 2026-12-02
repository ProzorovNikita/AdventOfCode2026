var input = File.ReadAllText("input.txt")
    .Prepend('r') // robot always start at red waypoint 
    .Select(c => c switch {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new ArgumentOutOfRangeException(),
    })
    .ToList();

var lengthCounter = GetProgramLength(input);

Console.WriteLine($"source program length: {lengthCounter}");

var waypointsCounter = input
    .CountBy(x => x)
    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

long circlesLength = waypointsCounter.Sum(kvp => kvp.Value - 1) * 6;

var programWithoutCircles = waypointsCounter
    .Select(kvp => kvp.Key)
    .OrderBy(x => x switch {
        0 => 0,
        1 => 5,
        2 => 4,
        3 => 3,
        4 => 2,
        5 => 1,
        _ => 0,
    })
    .ToList();

var resultRearranged = GetProgramLength(programWithoutCircles) + circlesLength;

Console.WriteLine($"rearranged program length: {resultRearranged}");

return;


long GetProgramLength(List<int> program) {
    var result = 0L;
    var currentPosition = -1;
    foreach (var next in program) {
        if (currentPosition == -1) {
            currentPosition = next;
            continue;
        }
        result += GetDistance(currentPosition, next);
        currentPosition = next;
    }

    return result;
}

int GetDistance(int from, int to) {
    var result = to - from;
    if (result <= 0) {
        result += 6;
    }
    
    return result;
}