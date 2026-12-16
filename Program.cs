using Automata;

State[] states =
[
    new("q0"),
    new("q1"),
    new("qf")
];

string[] inputAlphabet = ["0", "1"];
string[] stackAlphabet = ["Z0", "X"];

states[0].AddNext("0", "Z0", states[0], ["X", "Z0"]);
states[0].AddNext("0", "Z0", states[0], ["Z0"]);
states[0].AddNext("1", "X", states[1], []);
states[0].AddNext("0", "X", states[0], ["X", "X"]);
states[0].AddNext("0", "X", states[0], ["X"]);
states[1].AddNext("1", "X", states[1], []);
states[1].AddNext("", "Z0", states[2], []);

NPDA pda = new(
    states,
    ["qf"],
    inputAlphabet,
    stackAlphabet,
    "q0",
    "Z0"
);


while (true)
{
    Console.Write("Enter the input string (enter / ctrl+C to exit): ");
    string? line = Console.ReadLine();
    if (line == "" || line is null)
    {
        return;
    }

    string[] input = line
        .Trim()
        .Select(character => character.ToString())
        .ToArray();

    Console.WriteLine(pda.DeltaHat(input));
}