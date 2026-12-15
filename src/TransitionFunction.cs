namespace Automata;


public record TransitionOutput(string[] ToPush, int Destination);


// mostly a data container currently; NPDA object is the one that runs these funcs
public class TransitionFunction
{
	public int StartState	  	{ get; }
	public string InputSymbol 	{ get; }
	public string ToPop  		{ get; }
	private int EndState		{ get; }
	private string[] ToPush 	{ get; }

	private TransitionOutput Output => new TransitionOutput(ToPush, EndState);

	public TransitionFunction(
		int startState, 
		string inputSymbol, 
		string toPop,
		int endState,
		string[] toPush
	)
	{
		StartState = startState;
		InputSymbol = inputSymbol;
		ToPop = toPop;
		EndState = endState;
		ToPush = toPush;
	}


	public bool CanTransition(int startState, string inputSymbol, string toPop)
	{
		return StartState == startState && InputSymbol == inputSymbol && ToPop == toPop;
	}

	public TransitionOutput? TryTransition(
		int startState, 
		string inputSymbol, 
		string toPop
	)	
	{
		if (CanTransition(startState, inputSymbol, toPop)) return new TransitionOutput(ToPush, EndState);
		else return null;
	}
}