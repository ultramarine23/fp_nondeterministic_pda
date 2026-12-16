using Automata;

State[] states =
[
    new("q0"),
    new("q1")
];

string[] inputAlphabet = ["0", "1"];
string[] stackAlphabet = ["Z0", "0"];

states[0].AddNext("0", "Z0", states[0], ["0", "Z0"]);
states[0].AddNext("0", "0", states[0], ["0", "0"]);
states[0].AddNext("1", "0", states[1], []);

NPDA pda = new(
    states,
    ["q1"],
    inputAlphabet,
    stackAlphabet,
    "q0",
    "Z0"
);

Console.Write("Enter the input string: ");
string? line = Console.ReadLine();
if (line is null)
{
    return;
}

string[] input = line
    .Trim()
    .Select(character => character.ToString())
    .ToArray();

Console.WriteLine(pda.DeltaHat(input));