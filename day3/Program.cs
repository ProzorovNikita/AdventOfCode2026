var input = File.ReadAllLines("input.txt");

var width = input[0].Length;
var height = input.Length;

var squaresCounter = 0;

for (var i = 0; i < input.Length - 1; i++) {
    for (var j = 0; j < input[i].Length - 1; j++) {

        for (int size = 1; size < Math.Min(width - j, height - i); size++) {
            for (int rotateAngle = 0; rotateAngle < size; rotateAngle++) {
                if (IsRotatedSquare(input, i, j, size, rotateAngle)) {
                    squaresCounter++;
                }
            }
        }
    }
}

Console.WriteLine(squaresCounter);


static bool IsRotatedSquare(string[] input, int i, int j, int squareSize, int rotateAngle) {
    return input[i][j + rotateAngle] is '#'
           && input[i + rotateAngle][j + squareSize] is '#'
           && input[i + squareSize][j + squareSize - rotateAngle] is '#'
           && input[i + squareSize - rotateAngle][j] is '#';
}

static bool IsSquare(string[] input, int i, int j, int squareSize) {
    return input[i][j] is '#'
        && input[i + squareSize][j] is '#'
        && input[i][j + squareSize] is '#'
        && input[i + squareSize][j + squareSize] is '#';
}