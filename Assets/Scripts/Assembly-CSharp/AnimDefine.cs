using UnityEngine;

public static class AnimDefine
{
	private static int animIdleHash;

	private static int animInHash;

	private static int animOutHash;

	private static int animInOutHash;

	private static int animLoopHash;

	public const string AnimIdleName = "Idle";

	public const string AnimInName = "In";

	public const string AnimOutName = "Out";

	public const string AnimInOutName = "InOut";

	public const string AnimLoopName = "Loop";

	public static int AnimIdleHash => animIdleHash;

	public static int AnimInHash => animInHash;

	public static int AnimOutHash => animOutHash;

	public static int AnimInOutHash => animInOutHash;

	public static int AnimLoopHash => animLoopHash;

	public static void Initialize()
	{
		animIdleHash = Animator.StringToHash("Idle");
		animInHash = Animator.StringToHash("In");
		animOutHash = Animator.StringToHash("Out");
		animInOutHash = Animator.StringToHash("InOut");
		animLoopHash = Animator.StringToHash("Loop");
	}
}
