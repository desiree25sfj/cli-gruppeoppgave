using System.Windows.Input;

public class CatCommand : ICommand
{
	public void Execute(string[] args)
	{
		if (args.Length == 0)
		{
			Console.WriteLine("Usage: cat <filename>");
			return;
		}

		string filePath = args[0];
		if (!File.Exists(filePath))
		{
			Console.WriteLine($"File not found: {filePath}");
			return;
		}

		try
		{
			string content = File.ReadAllText(filePath);
			Console.WriteLine(content);
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error reading file: {ex.Message}");
		}
	}
}