namespace AdventureGame;

public class GoCommand : ICommand
{
	public string Verb => ICommand.GO;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 2)
		{
			message = string.Empty;
			return true;
		}

		message = $"Use {Verb} followed by one direction.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		bool moved = player.TryMove(target, out string message, out bool fatalEncounter);
		Console.WriteLine(message);

		if (moved)
		{
			Program.ShowRoom(player);

			if (Program.HasLight(player))
			{
				string? firstVisitText = player.CurrentRoom.ConsumeFirstVisitText();

				if (firstVisitText is not null)
				{
					Console.WriteLine(firstVisitText);
				}
			}
		}
		else if (!fatalEncounter)
		{
			Console.WriteLine($"You remain in {player.CurrentRoom.Name}.");
		}
	}

	public string DescribeInterruptedAttempt()
	{
		return "You rush blindly ahead and stumble upon an angry woken-up beast.";
	}
}
