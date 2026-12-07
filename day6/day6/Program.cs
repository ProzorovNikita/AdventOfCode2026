using System.Xml.XPath;

var input = Parse(File.ReadAllLines("input.txt"));

var topLeftAngle = input.First(x => x.Value.Count == 2).Key;

var topEdge = new List<int> { topLeftAngle, input[topLeftAngle].First(x => input[x].Count == 3) };
var leftEdge = new List<int> { topLeftAngle, input[topLeftAngle].Skip(1).First(x => input[x].Count == 3) };

FilLEdge(topEdge);
FilLEdge(leftEdge);

var bottomEdge = new List<int> {leftEdge.Last(), input[leftEdge.Last()].First(x => !leftEdge.Contains(x)) };
FilLEdge(bottomEdge);

var rightEdge = new List<int> { bottomEdge.Last(), input[bottomEdge.Last()].First(x => !bottomEdge.Contains(x)) };
FilLEdge(rightEdge);

var grid = new int[41][];
for (var i = 0; i < grid.Length; i++) {
    grid[i] = new int[41];
}

grid[0] = [.. topEdge];
grid[^1] = [.. bottomEdge];
for (int i = 1; i < 41; i++) {
    grid[i][0] = leftEdge[i];
}

for (int i = 0; i < 41; i++) {
    grid[i][40] = rightEdge[i];
}

var allocatedInGrid = leftEdge.Concat(bottomEdge).Concat(rightEdge).Concat(topEdge).ToHashSet();

for (int i = 1; i < 40; i++) {
    for (int j = 1; j < 40; j++) {
        var found = FindInGridByNeighbour(grid[i - 1][j], grid[i][j - 1]);
        grid[i][j] = found;
        allocatedInGrid.Add(found);
    }
}

 // grid = RotateGrid(RotateGrid(grid));

var distanceToBorders1 = GetDistanceToBorders([1], []);
var distanceToBorders2 = GetDistanceToBorders([2], []);
var distanceToBorders3 = GetDistanceToBorders([3], []);
var distanceToBorders2026 = GetDistanceToBorders([2026], []);

var loc1 = FindInGrid(1);
Console.WriteLine($"1 in grid: {loc1.i} {loc1.j}");
var loc2 = FindInGrid(2);
Console.WriteLine($"2 in grid: {loc2.i} {loc2.j}");
var loc3 = FindInGrid(3);
Console.WriteLine($"3 in grid: {loc3.i} {loc3.j}");
var loc2026 = FindInGrid(2026);
Console.WriteLine($"2026 in grid: {loc2026.i} {loc2026.j}");

Console.WriteLine($"Distance to border from 1: {distanceToBorders1.distance} ({distanceToBorders1.node})");
Console.WriteLine($"Distance to border from 2: {distanceToBorders2.distance} ({distanceToBorders2.node})");
Console.WriteLine($"Distance to border from 3: {distanceToBorders3.distance} ({distanceToBorders3.node})");
Console.WriteLine($"Distance to border from 2026: {distanceToBorders2026.distance} ({distanceToBorders2026.node})");

Console.WriteLine($"Distannce from angle 1 to 2: {GetDistance([1], [], 315)}");
Console.WriteLine($"Distannce from angle 2 to 2: {GetDistance([1], [], 1346)}");
Console.WriteLine($"Distannce from angle 3 to 2: {GetDistance([1], [], 1543)}");
Console.WriteLine($"Distannce from angle 4 to 2: {GetDistance([1], [], 1388)}");


Console.WriteLine($"Distance from 1 to 2026: {GetDistance([2026], [], 1)}");
Console.WriteLine($"Distance from 2 to 2026: {GetDistance([2026], [], 2)}");
Console.WriteLine($"Distance from 3 to 2026: {GetDistance([2026], [], 3)}");

Console.WriteLine($"Distance from 1 to 2: {GetDistance([2], [], 1)}");
Console.WriteLine($"Distance from 2026 to 1616: {GetDistance([2026], [], 1616)}");

var gridTxt = "";
for (int i = 0; i < grid.Length; i++) {
    for (int j = 0; j < grid[0].Length; j++) {
        gridTxt += grid[i][j] + "\t\t";
    }

    gridTxt += "\n";
}
File.WriteAllText("grid.txt", gridTxt);

return;

(int i, int j) FindInGrid(int id) {
    for (var i = 0; i < grid.Length; i++) {
        for (var j = 0; j < grid[i].Length; j++) {
            if (grid[i][j] == id) {
                return (i, j);
            }
        }
    }

    return (0, 0);
}

int FindInGridByNeighbour(int topNeighbor, int leftNeighbor) {
    return input.Single(x =>
        x.Value.Contains(topNeighbor)
        && x.Value.Contains(leftNeighbor)
        && !allocatedInGrid.Contains(x.Key)
    ).Key;
}

static int[][] RotateGrid(int[][] grid) {
    var newGrid = new int[grid.Length][];
    for (int i = 0; i < grid.Length; i++) {
        newGrid[i] = new int[grid.Length];
    }
    
    for (int i = 0; i < grid.Length; i++) {
        for (int j = 0; j < grid[0].Length; j++) {
            newGrid[i][j] = grid[j][i];
        }

        newGrid[i] = newGrid[i].Reverse().ToArray();
    }

    return newGrid;
} 

void FilLEdge(List<int> start) {
    while (true) {
        var next = GetNextOnEdge(start[^2], start[^1]);
        start.Add(next);
        if (input[next].Count == 2) {
            break;
        }
    }
}

int GetNextOnEdge (int prev, int current) {
    return input[current].FirstOrDefault(x => x != prev && input[x].Count != 4);
}

(int distance, int node) GetDistanceToBorders(HashSet<int> currentBorder, HashSet<int> visited) {
    var newBorder = currentBorder
        .SelectMany(x => input[x].Where(y => !visited.Contains(y)))
        .Where(x => !visited.Contains(x))
        .ToHashSet();
    
    var neighboursNearEdge = newBorder.Count(x => input[x].Count != 4);

    visited.UnionWith(currentBorder);
    
    if (neighboursNearEdge is not 0) {
        return (currentBorder.Count / 4, newBorder.First(x => input[x].Count != 4));
    }

    return GetDistanceToBorders(newBorder, visited);
}
    
int GetDistance(HashSet<int> currentBorder, HashSet<int> visited, int node, int acc = 0) {
    if (currentBorder.Contains(node)) {
        return acc;
    }
    
    visited.UnionWith(currentBorder);
    
    var newBorder = currentBorder
        .SelectMany(x => input[x].Where(y => !visited.Contains(y)))
        .Where(x => !visited.Contains(x))
        .ToHashSet();

    return GetDistance(newBorder, visited, node, acc + 1);
}


bool IsCenter(HashSet<int> currentBorder, HashSet<int> visited) {
    var newBorder = currentBorder
        .SelectMany(x => input[x].Where(y => !visited.Contains(y)))
        .Where(x => !visited.Contains(x))
        .ToHashSet();
    
    var neighboursNearEdge = newBorder.Count(x => input[x].Count != 4);

    if (neighboursNearEdge is 4) {
        return true;
    }
    
    if (neighboursNearEdge is not 0) {
        return false;
    }
    
    visited.UnionWith(currentBorder);

    return IsCenter(newBorder, visited);
}


static Dictionary<int, HashSet<int>> Parse(string[] input) {
    var dict = new Dictionary<int, HashSet<int>>();
    foreach (var line in input) {
        var inputSplitted = line.Split('-', ',');
        var key = int.Parse(inputSplitted[0]);
        var links = inputSplitted.Skip(1).Select(int.Parse).ToHashSet();

        SafeAdd(dict, key, links);
        foreach (var link in links) {
            SafeAdd(dict, link, [key]);
        }
    }

    return dict;
}

static void SafeAdd(Dictionary<int, HashSet<int>> dict, int key, HashSet<int> value) {
    if (!dict.TryAdd(key, [.. value])) {
        dict[key].UnionWith(value);
    }
}