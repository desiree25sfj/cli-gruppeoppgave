using System.IO.Compression;
using System.Windows.Input;

Console.WriteLine("Hello, World!");
if (args.Length == 0)
{
	Console.WriteLine("Which command would you like to execute?");
	return;
}

string commandName = args[0].ToLower();
string[] commandArgs = args.Skip(1).ToArray();

ICommand? command = commandName switch
{
	"cat" => new CatCommand(),
	"ls" => new LsComman(),
	"head" => HeadComman(),
};

if (command == null)
{
	Console.WriteLine($"Unknown command: {commandName}");
	return;
}

command.Execute(commandArgs);