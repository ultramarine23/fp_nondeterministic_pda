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
		if (Alphabet.Contains(input))
		{
			Contents.AddLast(input);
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

	public string Top()
	{
		return Contents.Last();
	}
}