namespace Automata;

public class Stack
{
	// note: i switched the alphabet type here from char
	// to string to support stuff like "z0"
	public string[] Gamma 		{ get; set; } // stack alphabet
	public List<string> Contents 	{ get; set; } // current content of stack


	public Stack(string[] gamma)
	{
		Gamma = gamma;
		Contents = new();
	}


	public void Push(string input)
	{
		if (!Gamma.Contains(input))
		{
			throw new NotInAlphabetException(input);
		}
		else
		{
			Contents.Add(input);
		}
	}

	public class NotInAlphabetException : Exception
	{
		public NotInAlphabetException(string symbol)
			: base($"'{symbol}' is not in the stack alphabet.")
		{
		}
	}

	public void PushMany(string[] symbols)
	{
		// Reverse because the last pushed symbol becomes the top
		foreach(string symbol in symbols.Reverse())
		{
			Push(symbol);
		}
	}

	public string? Pop()
	{
		if (Contents.Count == 0)
		{
			return null;
		}

		string lastValue = Contents[^1];
		Contents.RemoveAt(Contents.Count - 1);
		return lastValue;
	}


	public void Clear()
	{
		Contents.Clear();
	}

	public string? Top()
	{
		if (Contents.Count > 0) return Contents.Last();
		else return null;
	}

	public int Size()
	{
		return Contents.Count;
	}

	// List of Utility Methods {r}
	// stuff like duplicate, stringify, etc.
	// print is for debugging

	public Stack Duplicate()
	{
		// push every symbol on the cur stack to the new stack
		// use the same alphabet
		var copy = new Stack(Gamma);
		Contents.ForEach(sym => copy.Push(sym));
		return copy;
	}

	public void Print()
	{
		var printified = "top -> " + string.Join(" | ", Contents);
		Console.WriteLine(printified);
	}
}