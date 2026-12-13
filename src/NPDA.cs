namespace Automata;


public class NPDA
{
	public State[] States 		  { get; }
	public string[] InputAlphabet { get; }
	public int StartState 		  { get; } // index of the start state in States
	public string InitialSymbol	  { get; }
	public int[] AcceptingStates  { get; } // indices of the accepting states in States
	public TransitionFunction[] Transitions { get; }

	public Stack CurrentStack 	  { get; }
	public int CurrentState 	  { get; set; }
	
	public NPDA(
		State[] states,
		string[] inputAlphabet,
		string[] stackAlphabet,
		int startState,
		string initialSymbol,
		int[] acceptingStates,
		TransitionFunction[] transitions
	)
	{
		States = states;
		InputAlphabet = inputAlphabet;
		StartState = startState;
		CurrentStack = new(stackAlphabet);
		InitialSymbol = initialSymbol;
		AcceptingStates = acceptingStates;
		Transitions = transitions;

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
				throw new NotInAlphabetException();
			}

			foreach (TransitionFunction delta in Transitions)
			{
				var transOutput = delta.TryTransition(CurrentState, c, CurrentStack.Top());
				if (transOutput == null)
				{
					continue;
				}
			}
		}
		
		return true;
	}




	public class NotInAlphabetException : Exception {}
}