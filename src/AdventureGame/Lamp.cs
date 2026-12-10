namespace AdventureGame;

public class Lamp : Item
{
	public bool IsLit { get; private set; }

	public Lamp(string name, string description, bool isLit = false)
		: base(name, description)
	{
		IsLit = isLit;
	}

	public bool TurnOn(out string message)
	{
		if (IsLit)
		{
			message = $"The {Name} is already lit.";
			return false;
		}

		IsLit = true;
		message = $"You turn on the {Name}.";
		return true;
	}

	public bool TurnOff(out string message)
	{
		if (!IsLit)
		{
			message = $"The {Name} is already off.";
			return false;
		}

		IsLit = false;
		message = $"You turn off the {Name}.";
		return true;
	}
}
