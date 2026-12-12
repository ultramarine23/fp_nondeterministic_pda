namespace Automata;


public class NPDA
{
	public State[] States 		  { get; }
	public string[] InputAlphabet { get; }
	public int StartState 		  { get; }
	public string InitialSymbol	  { get; }
	public int[] AcceptingStates  { get; }

	public Stack CurrentStack 	  { get; }
	public int CurrentState 	  { get; set; }
	
	public NPDA(
		State[] states,
		string[] inputAlphabet,
		string[] stackAlphabet,
		int startState,
		string initialSymbol,
		int[] acceptingStates
	)
	{
		States = states;
		InputAlphabet = inputAlphabet;
		StartState = startState;
		CurrentStack = new(stackAlphabet);
		InitialSymbol = initialSymbol;
		AcceptingStates = acceptingStates;

		Reset();
	}


	public void Reset()
	{
		CurrentState = StartState;
		CurrentStack.Clear();
		CurrentStack.Push(InitialSymbol);
	}


	public bool AcceptString(string[] input)
	{
		foreach (string c in input)
		{
			if (!InputAlphabet.Contains(c))
			{
				throw new OutOfAlphabetException();
			}
		}

		return true;
	}


	public class OutOfAlphabetException : Exception {}
}