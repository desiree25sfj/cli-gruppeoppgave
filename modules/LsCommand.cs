public class LsCommand : ICommand
{
	public void Execute(string[] args)
	{
		string targetDir = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();

		if (!Directory.Exists(targetDir))
		{
			Console.WriteLine($"Directory not found: {targetDir}");
			return;
		}

		try
		{
			string[] dirs = Directory.GetDirectories(targetDir);
			string[] files = Directory.GetFiles(targetDir);

			Console.WriteLine($"/nListing for: {targetDir}/n");

			foreach (var dir in dirs)
			{
				Console.WriteLine($"[DIR] {Path.GetFileName(dir)}");
			}

			foreach (var file in files)
			{
				Console.WriteLine($" {Path.GetFileName(file)}");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error reading directory: {ex.Message}");
		}
	}
}