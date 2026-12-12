namespace Automata;

public class Stack
{
	public char[] Alphabet { get; set; }
	public LinkedList<char> Storage { get; set; }
	
	public Stack(char[] alphabet)
	{
		Alphabet = alphabet;
		Storage = new();
	}

	public void Push(char input)
	{
		if (Alphabet.Contains(input))
		{
			Storage.AddLast(input);
		}
	}

	public char? Pop()
	{
		if (Storage.Last != null)
		{
			var lastVal = Storage.Last.Value;
			Storage.RemoveLast();
			return lastVal;
		}
		else
		{
			return null;
		}
	}
}