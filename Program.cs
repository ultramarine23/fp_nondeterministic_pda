using Automata;

State[] states =
[
    new("q0"),
    new("q1")
];

string[] inputAlphabet = ["0", "1"];
string[] stackAlphabet = ["Z0", "0"];

TransitionFunction[] transitions =
[
    new(0, "0", "Z0", 0, ["0", "Z0"]),
    new(0, "0", "0", 0, ["0", "0"]),
    new(0, "1", "0", 1, [])
];

NPDA pda = new(
    states,
    inputAlphabet,
    stackAlphabet,
    0,
    "Z0",
    [1],
    transitions
);

Console.Write("Enter the input string: ");
string? line = Console.ReadLine();

string[] input = line
    .Trim()
    .Select(character => character.ToString())
    .ToArray();

Console.WriteLine(pda.AcceptString(input));