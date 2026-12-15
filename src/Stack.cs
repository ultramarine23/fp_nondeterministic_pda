namespace Automata;

public class Stack
{
	public string[] Alphabet { get; set; }
	public LinkedList<string> Contents { get; set; }
	

	public Stack(string[] alphabet)
	{
		Alphabet = alphabet;
		Contents = new();
	}


	public void Push(string input)
	{
		if (!Alphabet.Contains(input))
		{
			throw new NotInAlphabetException(input);
		}

		Contents.AddLast(input);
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
		//Reverse because the last pushed symbol becomes the top
		foreach(string symbol in symbols.Reverse())
		{
			Push(symbol);
		}
	}

	public string? Pop()
	{
		if (Contents.Last != null)
		{
			var lastVal = Contents.Last.Value;
			Contents.RemoveLast();
			return lastVal;
		}
		else
		{
			return null;
		}
	}


	public void Clear()
	{
		Contents.Clear();
	}

	public string? Top()
	{

		return Contents.Last?.Value;
	}

	public Stack Clone()
	{
		var copy = new Stack(Alphabet);

		foreach (string symbol in Contents)
		{
			copy.Push(symbol);
		}

		return copy;
	}
}