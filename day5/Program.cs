using System.Collections.Immutable;
using System.Diagnostics;
using System.Text.RegularExpressions;

var inputText = File.ReadAllText("input.txt");

var inputOperations = inputText.Split(' ')
    .Select(ParseOperation)
    .ToList();

HashSet<(string input, MicrowaveOperation operation)> memory = [];

ImmutableHashSet<string> result = ["0"];
for (;;) {
    var newResult = EvaluateAllButtons(inputOperations, result,memory);
    if (result.IsSubsetOf(newResult) && result.IsSupersetOf(newResult)) {
        break;
    }
    result = newResult;
}

var sum = result.Select(long.Parse).Sum();

Console.WriteLine(sum);
return;


static ImmutableHashSet<string> EvaluateAllButtons(
    List<MicrowaveOperation> inputOperations, 
    ImmutableHashSet<string> currentBuffer,
    HashSet<(string input, MicrowaveOperation operation)> memory) {
    
    ImmutableHashSet<string> result = [.. currentBuffer];
    foreach (var buffer in currentBuffer) {
        foreach (var op in inputOperations) {
            if (memory.Contains((buffer, op))) {
                continue;
            }
            var evaluateResult = Evaluate(buffer, op);
            memory.Add((buffer, op));
            if (evaluateResult.Length > 4) {
                continue;
            }
            
            result = result.Add(evaluateResult);
        }
    }
    
    return result;
}

static string Evaluate(string input, MicrowaveOperation operation) {
    return operation switch {
        MicrowaveOperationAdd add => input == "0"
            ? add.Number.ToString()
            : input + add.Number,
        MicrowaveOperationMultiply multi => (int.Parse(input) * multi.Number).ToString(),
        MicrowaveOperationDivide div => (int.Parse(input) / div.Number).ToString(),
        MicrowaveOperationMorph morph => input.Replace(morph.NumberFrom, morph.NumberTo),
        MicrowaveOperationOct oct => Convert.ToString(int.Parse(input), 8),
        MicrowaveOperationDelete delete => input.Length == 1 ? "0" : input[..^1],
    };
}

static MicrowaveOperation ParseOperation(string input) {
    var addMatch = MicrowaveOperationAdd.GetRegex.Match(input);
    if (addMatch.Success) {
        return new MicrowaveOperationAdd(int.Parse(addMatch.Groups[1].Value));
    }
    
    var multiplyMatch = MicrowaveOperationMultiply.GetRegex.Match(input);
    if (multiplyMatch.Success) {
        return new MicrowaveOperationMultiply(int.Parse(multiplyMatch.Groups[1].Value));
    }
    
    var divideMatch = MicrowaveOperationDivide.GetRegex.Match(input);
    if (divideMatch.Success) {
        return new MicrowaveOperationDivide(int.Parse(divideMatch.Groups[1].Value));
    }
    
    var morphMatch = MicrowaveOperationMorph.GetRegex.Match(input);
    if (morphMatch.Success) {
        return new MicrowaveOperationMorph(morphMatch.Groups[1].Value[0], morphMatch.Groups[2].Value[0]);
    }
    
    var octMatch = MicrowaveOperationOct.GetRegex.Match(input);
    if (octMatch.Success) {
        return new MicrowaveOperationOct();
    }
    
    var deleteMatch = MicrowaveOperationDelete.GetRegex.Match(input);
    if (deleteMatch.Success) {
        return new MicrowaveOperationDelete();
    }

    throw new UnreachableException();
}


public union MicrowaveOperation(
    MicrowaveOperationAdd,
    MicrowaveOperationMultiply,
    MicrowaveOperationDivide,
    MicrowaveOperationMorph,
    MicrowaveOperationOct,
    MicrowaveOperationDelete
);

public record MicrowaveOperationAdd(int Number) {
    public static Regex GetRegex => new Regex(@"^\[(\d)\]$");
}

public record MicrowaveOperationMultiply(int Number) {
    public static Regex GetRegex => new Regex(@"^\[\*(\d)\]$");
}

public record MicrowaveOperationDivide(int Number) {
    public static Regex GetRegex => new Regex(@"^\[/(\d)\]$");
}

public record MicrowaveOperationMorph(char NumberFrom, char NumberTo) {
    public static Regex GetRegex => new Regex(@"^\[(\d)->(\d)\]$");
}

public record MicrowaveOperationOct() {
    public static Regex GetRegex => new Regex(@"^\[oct\]$");
}

public record MicrowaveOperationDelete {
    public static Regex GetRegex => new Regex(@"^\[bksp\]$");
};