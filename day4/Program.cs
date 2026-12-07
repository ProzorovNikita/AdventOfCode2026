var input = File.ReadAllText("input.txt")
    .Where(c => !char.IsWhiteSpace(c))
    .Select(c => c switch {
        '?' => Code.Any,
        'r' => Code.Red,
        'o' => Code.Orange,
        'y' => Code.Yellow,
        'g' => Code.Green,
        'b' => Code.Blue,
        'v' => Code.Violet,
        _ => throw new InvalidDataException(),
    })
    .ToArray();

var result = 0;

var minimumInstructionLength = input.Length;
for (var i = 1; i < input.Length; i++) {
    if (CanBePrinted(input, i)) {
        minimumInstructionLength = i;
        break;
    }
}

result += minimumInstructionLength;

Console.WriteLine(result);

return;


static bool CanBePrinted(Code[] input, int length) {
    var currentBuffer = Enumerable.Repeat(Code.Any, length).ToArray();
    for (var i = 0; i < input.Length; i += length) {
        for (var j = 0; j < length; j++) {
            if (i + j >= input.Length) {
                break;
            }
            currentBuffer[j] &= input[i + j];
            if (currentBuffer[j] is Code.None) {
                return false;
            }
        }
    }

    return true;
}

[Flags]
public enum Code {
    None = 0,
    Any = 0b111111,
    Red = 0b100000,
    Orange = 0b010000,
    Yellow = 0b001000,
    Green = 0b000100,
    Blue = 0b000010,
    Violet = 0b000001,
}