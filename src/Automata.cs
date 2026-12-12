namespace Automata;


public class NPDA
{
	public State[] States { get; set; }
	
	public NPDA(State[] states)
	{
		States = states;
	}

	public bool AcceptString(string input)
	{
		throw new NotImplementedException();
	}
}