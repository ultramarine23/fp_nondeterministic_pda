namespace Automata;


public class NPDA
{
	public State[] States 		 { get; }
	public char[] InputAlphabet  { get; }
	public int StartState 		 { get; }
	public char[] InitialStack 	 { get; }
	public int[] AcceptingStates { get; }

	public Stack Storage 		 { get; }
	public int CurrentState 	 { get; set; }
	
	public NPDA(
		State[] states,
		char[] inputAlphabet,
		char[] stackAlphabet,
		int startState,
		char[] initialStack,
		int[] acceptingStates
	)
	{
		States = states;
		InputAlphabet = inputAlphabet;
		StartState = startState;
		Storage = new(stackAlphabet);
		InitialStack = initialStack;
		AcceptingStates = acceptingStates;

		Reset();
	}


	public void Reset()
	{
		CurrentState = StartState;
		Storage.Clear();
		foreach (char c in InitialStack)
		{
			Storage.Push(c);
		}
	}


	public bool AcceptString(string input)
	{
		foreach (char c in input)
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