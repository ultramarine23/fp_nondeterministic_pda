namespace Automata;

public class NPDA
{
	public State[] States 		  { get; }
	public string[] InputAlphabet { get; }
	public int StartState 		  { get; } // index of the start state in States
	public string InitialSymbol	  { get; }
	public int[] AcceptingStates  { get; } // indices of the accepting states in States
	public TransitionFunction[] Transitions { get; }
	public record Configuration(int State, Stack Stack);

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
		Reset();


		if (input.Length == 0)
		{
			return AcceptingStates.Contains(StartState);
		}

		var configurations = new List<Configuration>
		{
			new Configuration(CurrentState, CurrentStack.Clone())
		};

		configurations = ApplyEpsilonClosure(configurations);

		foreach (string c in input)
		{                          
			if (!InputAlphabet.Contains(c))
			{
				throw new NotInAlphabetException();
			}

			var nextConfigurations = new List<Configuration>();

			foreach (Configuration configuration in configurations)
			{
				foreach (TransitionFunction delta in Transitions)
				{
					string? stackTop = configuration.Stack.Top();
					if (stackTop is null)
						continue;

					TransitionOutput? transOutput =
						delta.TryTransition(
							configuration.State,
							c,
							stackTop
						);

					if (transOutput is null)
						continue;

					Stack branchStack = configuration.Stack.Clone();
					branchStack.Pop();
					branchStack.PushMany(transOutput.ToPush);

					nextConfigurations.Add(
						new Configuration(transOutput.Destination, branchStack)
					);
				}

			}

			configurations = ApplyEpsilonClosure(nextConfigurations);

			if (configurations.Count == 0)
			{
				return false;
			}
		}

		configurations = ApplyEpsilonClosure(configurations);
		
		return configurations.Any(configuration =>
    		AcceptingStates.Contains(configuration.State));
	}

	private List<Configuration> ApplyEpsilonClosure(
		List<Configuration> configurations)
	{
		var closure = configurations.ToList();
		var visited = new HashSet<string>();

		foreach (Configuration configuration in configurations)
		{
			visited.Add($"{configuration.State}|{StackKey(configuration.Stack)}");
		}

		bool changed = true;

		while (changed)
		{
			changed = false;

			foreach (Configuration configuration in closure.ToList())
			{
				string? stackTop = configuration.Stack.Top();
				if (stackTop is null)
					continue;

				foreach (TransitionFunction delta in Transitions)
				{
					if (delta.InputSymbol != "")
						continue;

					TransitionOutput? transOutput =
						delta.TryTransition(
							configuration.State,
							"",
							stackTop
						);

					if (transOutput is null)
						continue;

					Stack branchStack = configuration.Stack.Clone();
					branchStack.Pop();
					branchStack.PushMany(transOutput.ToPush);

					string key =
						$"{transOutput.Destination}|{StackKey(branchStack)}";

					if (!visited.Add(key))
						continue;

					closure.Add(new Configuration(
						transOutput.Destination,
						branchStack
					));
					changed = true;
				}
			}
		}

		return closure;
	}

	private static string StackKey(Stack stack)
	{
		return string.Join("|", stack.Contents);
	}

	public class NotInAlphabetException : Exception {}
}