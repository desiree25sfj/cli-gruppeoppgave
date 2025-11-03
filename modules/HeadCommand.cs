public class HeadCommand : ICommand
{
	public void Execute(string[] args)
	{
		if (args.Length == 0)
		{
			Console.WriteLine("Usage: head [-n <lines>] <filename>");
			return;
		}

		int linesToShow = 10;
		string? filepath = null;

		for (int i = 0; i < args.Length; i++)
		{
			if (args[i] == "-n" && i + 1 < args.Length)
			{
				if (int.TryParse(args[i + 1], out int n))
				{
					linesToShow = n;
					i++;
				}
				else
				{
					Console.WriteLine("Invalid number after -n.");
					return;
				}
			}
			else
			{
				filepath = args[i];
			}
		}

		if (filepath == null)
		{
			Console.WriteLine("Please provide a file to read.");
			return;
		}

		if (!File.Exists(filepath))
		{
			Console.WriteLine($"File not found: {filepath}");
			return;
		}

		try
		{
			var lines = File.ReadLines(filepath).Take(linesToShow);
			foreach (var line in lines)
			{
				Console.WriteLine(line);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error reading file: {ex.Message}");
		}
	}
}