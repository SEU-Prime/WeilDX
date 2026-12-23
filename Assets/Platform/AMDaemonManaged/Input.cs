namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.InputId. Constructed from a name string.
	/// </summary>
	public class InputId
	{
		public InputId(string name)
		{
			Name = name;
		}

		public string Name { get; private set; }
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.OutputId. A value type (default(OutputId)).
	/// </summary>
	public struct OutputId
	{
		public OutputId(string name)
		{
			Name = name;
		}

		public string Name { get; private set; }
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.SwitchInput. Reports all switches off.
	/// </summary>
	public class SwitchInput
	{
		public bool IsOn
		{
			get { return false; }
		}

		public bool HasOnNow
		{
			get { return false; }
		}

		public bool HasOffNow
		{
			get { return false; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.SwitchOutput. Set is a no-op.
	/// </summary>
	public class SwitchOutput
	{
		public void Set(int index, bool on)
		{
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.InputPlayer (element of Input.Players).
	/// </summary>
	public class InputPlayer
	{
		public SwitchInput GetSwitch(InputId inputId)
		{
			return new SwitchInput();
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.SystemInput (Input.System).
	/// </summary>
	public class SystemInput
	{
		public SwitchInput GetSwitch(InputId inputId)
		{
			return new SwitchInput();
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.UsbIO static facade. Reports no nodes.
	/// </summary>
	public static class UsbIO
	{
		public static int NodeCount
		{
			get { return 0; }
		}

		public static LazyCollection<UsbIONode> Nodes
		{
			get { return LazyCollection<UsbIONode>.Empty; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.UsbIONode.
	/// </summary>
	public class UsbIONode
	{
		public UsbIOUniqueOutput UniqueOutput
		{
			get { return null; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.UsbIOUniqueOutput.
	/// </summary>
	public class UsbIOUniqueOutput
	{
		public void Set(int command, byte[] data)
		{
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.SystemOutput (Output.System).
	/// </summary>
	public class SystemOutput
	{
		public SwitchOutput GetSwitch(OutputId outputId)
		{
			return new SwitchOutput();
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Input static facade. Reports no players.
	/// </summary>
	public static class Input
	{
		public static int PlayerCount
		{
			get { return 2; }
		}

		public static LazyCollection<InputPlayer> Players
		{
			get { return new LazyCollection<InputPlayer>(new InputPlayer[2] { new InputPlayer(), new InputPlayer() }); }
		}

		public static SystemInput System
		{
			get { return new SystemInput(); }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Output static facade.
	/// </summary>
	public static class Output
	{
		public static SystemOutput System
		{
			get { return new SystemOutput(); }
		}
	}
}
