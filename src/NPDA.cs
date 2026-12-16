namespace Automata;

public enum Mode
{
	BY_FINAL_STATE,
	BY_EMPTY_STACK
}

public class NPDA
{
	public record Configuration(string State, Stack Stack);
	
	private static readonly string[] DefaultSigma = ["0", "1"];
	private static readonly string[] DefaultGamma = ["Z0", "W", "X", "Y"];
	private const string DefaultZ0 = "Z0";

	private Mode AcceptanceMode = Mode.BY_FINAL_STATE;
	public State[] Q 		  { get; } // list of all states
	public string[] F  		  { get; } // names of accepting states in Q
	public string[] Sigma	  { get; } // input alphabet

	public string Q0		  { get; } // starting state
	public string Z0		  { get; } // initial stack symbol

	// runtime values
	public Stack Stack 	 	  { get; }
	public string State 	  { get; set; }

	// private helper method to get the state from Q, if it exists {g}
	private static State? FindState(State[] q, string name)
	{
		var index = Array.FindIndex(q, s => s.Name == name);
		if (index == -1) return null;
		else return q[index];
	}

	private static string FindDefaultQ0(State[] q)
	{
		var q0Exists = Array.Exists(q, s => s.Name.ToLower() == "q0");
		return q0Exists ? "q0" : q[0].Name;
	}


	// overload constructor with default sigma, gamma, z0 and q0 {b}
	public NPDA(State[] q, string[] f)
	: this(q, f, DefaultSigma, DefaultGamma, FindDefaultQ0(q), DefaultZ0)
	{}

	// overload constructor with default gamma, z0 and q0
	public NPDA(State[] q, string[] f, string[] sigma)
	: this(q, f, sigma, DefaultGamma, FindDefaultQ0(q), DefaultZ0)
	{}

	/*
	full constructor follows the 7-tuple definition of an NPDA, but with
	transition functions (delta) baked into q itself
	*/
	public NPDA(
		State[] q,		// all states
		string[] f,		// final states
		string[] sigma,	// input alphabet
		string[] gamma,	// stack alphabet
		string q0,		// initial state
		string z0		// initial stack value
	)
	{
		if (q.Length == 0) { throw new ArgumentException("Must have at least one state."); }
		if (sigma.Length == 0) { throw new ArgumentException("Must have at least one symbol in Sigma."); }
		if (gamma.Length == 0) { throw new ArgumentException("Must have at least one symbol in Gamma."); }

		// check if q0 and f are in q
		if (f.Any(s => FindState(q, s) == null))
		{
			throw new ArgumentException("All final states must be in Q.");
		}

		if (FindState(q, q0) == null)
		{
			throw new ArgumentException("Q0 must be in Q.");
		}

		// constructor proper
		Q = q;
		F = f;
		Sigma = sigma;
		Q0 = q0;
		Z0 = z0;

		State = Q0;
		Stack = new(gamma);
		Reset();
	}


	public void Reset()
	{
		State = Q0;
		Stack.Clear();
		Stack.Push(Z0);
	}


	public bool DeltaHat(string[] input)
	{
		Reset();

		foreach (string symbol in input)
		{
			if (!Sigma.Contains(symbol))
			{
				throw new NotInAlphabetException();
			}
		}

		var configurations = new List<Configuration>
		{
			new Configuration(State, Stack.Duplicate())
		};

		configurations = ApplyEpsilonClosure(configurations);

		foreach (string symbol in input)
		{
			var nextConfigurations = new List<Configuration>();

			foreach (Configuration configuration in configurations)
			{
				string? stackTop = configuration.Stack.Top();
				if (stackTop is null)
				{
					continue;
				}

				State state = FindState(Q, configuration.State)
					?? throw new InvalidOperationException(
						$"Configuration references unknown state '{configuration.State}'.");

				var inputKey = new State.DeltaInput(symbol, stackTop);
				if (!state.Next.TryGetValue(inputKey, out List<State.DeltaOutput>? outputs))
				{
					continue;
				}

				foreach (State.DeltaOutput output in outputs)
				{
					nextConfigurations.Add(ApplyTransition(configuration, output));
				}
			}

			configurations = ApplyEpsilonClosure(nextConfigurations);

			if (configurations.Count == 0)
			{
				return false;
			}
		}

		// Check acceptance based on the specified mode {r}
		if (AcceptanceMode == Mode.BY_FINAL_STATE)
		{
			return configurations.Any(config => F.Contains(config.State));
		}
		else if (AcceptanceMode == Mode.BY_EMPTY_STACK)
		{
			return configurations.Any(config => config.Stack.Size() == 0);
		}

		throw new InvalidOperationException("Invalid acceptance mode.");

		
	}

	private List<Configuration> ApplyEpsilonClosure(
		List<Configuration> configurations)
	{
		var closure = new List<Configuration>();
		var pending = new Queue<Configuration>();
		var visited = new HashSet<(string State, string Stack)>();

		foreach (Configuration configuration in configurations)
		{
			if (visited.Add(ConfigurationKey(configuration)))
			{
				closure.Add(configuration);
				pending.Enqueue(configuration);
			}
		}

		while (pending.Count > 0)
		{
			Configuration configuration = pending.Dequeue();
			string? stackTop = configuration.Stack.Top();
			if (stackTop is null)
			{
				continue;
			}

			State state = FindState(Q, configuration.State)
				?? throw new InvalidOperationException(
					$"Configuration references unknown state '{configuration.State}'.");

			var epsilonKey = new State.DeltaInput("", stackTop);
			if (!state.Next.TryGetValue(epsilonKey, out List<State.DeltaOutput>? outputs))
			{
				continue;
			}

			foreach (State.DeltaOutput output in outputs)
			{
				Configuration next = ApplyTransition(configuration, output);
				if (!visited.Add(ConfigurationKey(next)))
				{
					continue;
				}

				closure.Add(next);
				pending.Enqueue(next);
			}
		}

		return closure;
	}

	private static Configuration ApplyTransition(
		Configuration configuration,
		State.DeltaOutput output)
	{
		Stack stack = configuration.Stack.Duplicate();
		stack.Pop();
		stack.PushMany(output.ToPush);
		return new Configuration(output.Destination.Name, stack);
	}

	private static (string State, string Stack) ConfigurationKey(
		Configuration configuration)
	{
		string stackKey = string.Concat(
			configuration.Stack.Contents.Select(symbol => $"{symbol.Length}:{symbol}"));
		return (configuration.State, stackKey);
	}

	public class NotInAlphabetException : Exception {}
}