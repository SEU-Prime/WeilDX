using UnityEngine;

[CreateAssetMenu(menuName = "Mai2Data/NotesColorTable", fileName = "ParameterTable")]
public class NotesEffectColorTable : ScriptableObject
{
	[SerializeField]
	[Header("ノーツエフェクト色")]
	private Color tap_color;

	[SerializeField]
	private Color each_color;

	[SerializeField]
	private Color star_color;

	[SerializeField]
	private Color break_color;

	[SerializeField]
	private Color beat04_color;

	[SerializeField]
	private Color beat08_color;

	[SerializeField]
	private Color beat16_color;

	[SerializeField]
	private Color beat24_color;

	[SerializeField]
	private Color beatOther_color;

	public Color TapColor
	{
		get
		{
			return tap_color;
		}
		private set
		{
		}
	}

	public Color EachColor
	{
		get
		{
			return each_color;
		}
		private set
		{
		}
	}

	public Color StarColor
	{
		get
		{
			return star_color;
		}
		private set
		{
		}
	}

	public Color BreakColor
	{
		get
		{
			return break_color;
		}
		private set
		{
		}
	}

	public Color Beat04Color
	{
		get
		{
			return beat04_color;
		}
		private set
		{
		}
	}

	public Color Beat08Color
	{
		get
		{
			return beat08_color;
		}
		private set
		{
		}
	}

	public Color Beat16Color
	{
		get
		{
			return beat16_color;
		}
		private set
		{
		}
	}

	public Color Beat24Color
	{
		get
		{
			return beat24_color;
		}
		private set
		{
		}
	}

	public Color BeatOtherColor
	{
		get
		{
			return beatOther_color;
		}
		private set
		{
		}
	}
}
