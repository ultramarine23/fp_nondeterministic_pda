namespace Automata;

public class State
{
	public record DeltaInput(string InputSymbol, string ToPop);
	public record DeltaOutput(State Destination, string[] ToPush);

	public string Name { get; }
	public Dictionary<DeltaInput, List<DeltaOutput>> Next { get; set; } // transition table row

	public State(string name)
	{
		Name = name;
		Next = [];
	}


	public void AddNext(string inputSymbol, string toPop, State next, string[] toPush)
	{
		var input = new DeltaInput(inputSymbol, toPop);
		var output = new DeltaOutput(next, toPush);
		if (!Next.ContainsKey(input))
		{
			Next[input] = [];
		}
		Next[input].Add(output);
	}

	public void SetNext(string inputSymbol, string toPop, State next, string[] toPush)
	{
		var input = new DeltaInput(inputSymbol, toPop);
		var output = new DeltaOutput(next, toPush);
		Next[input] = [output];
	}
}