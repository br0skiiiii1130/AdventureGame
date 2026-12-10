using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class FirstVisitTextTests
{
	[Fact]
	public void Room_FirstVisitTextIsReturnedOnceThenCleared()
	{
		Room hall = new Room("Inner Hall", "A lit hall.");

		Assert.False(hall.HasFirstVisitText);
		Assert.Null(hall.ConsumeFirstVisitText());

		hall.SetFirstVisitText("Something flickers and is gone.");
		Assert.True(hall.HasFirstVisitText);
		Assert.Equal("Something flickers and is gone.", hall.ConsumeFirstVisitText());
		Assert.False(hall.HasFirstVisitText);
		Assert.Null(hall.ConsumeFirstVisitText());
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public void Room_RejectsBlankFirstVisitText(string? text)
	{
		Room hall = new Room("Inner Hall", "A lit hall.");

		Assert.Throws<ArgumentException>(() => hall.SetFirstVisitText(text!));
		Assert.False(hall.HasFirstVisitText);
	}

	[Fact]
	public void GoCommand_ShowsTextOnFirstLitEntryOnly()
	{
		Room start = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		start.Connect(Room.EAST, hall);
		hall.SetFirstVisitText("Something flickers and is gone.");
		Player player = new Player(start);
		GoCommand go = new GoCommand();

		string first = Capture(() => go.Execute(player, Room.EAST));
		string back = Capture(() => go.Execute(player, Room.WEST));
		string second = Capture(() => go.Execute(player, Room.EAST));
		string look = Capture(() => new LookCommand().Execute(player, string.Empty));

		Assert.Contains("Something flickers and is gone.", first);
		Assert.DoesNotContain("Something flickers", back);
		Assert.DoesNotContain("Something flickers", second);
		Assert.DoesNotContain("Something flickers", look);
	}

	[Fact]
	public void GoCommand_DarkEntryDoesNotUseUpTheText()
	{
		Room start = new Room("Gallery", "A lit gallery.");
		Room vault = new Room("Vault", "A sealed vault.", false);
		start.Connect(Room.NORTH, vault);
		vault.SetFirstVisitText("Something flickers and is gone.");
		Player player = new Player(start);

		string dark = Capture(() => new GoCommand().Execute(player, Room.NORTH));

		Assert.Contains("It is dark", dark);
		Assert.DoesNotContain("Something flickers", dark);
		Assert.True(vault.HasFirstVisitText);
	}

	private static string Capture(Action action)
	{
		TextWriter original = Console.Out;
		using StringWriter output = new StringWriter();

		try
		{
			Console.SetOut(output);
			action();
		}
		finally
		{
			Console.SetOut(original);
		}

		return output.ToString();
	}
}
