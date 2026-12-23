using UnityEngine;

public class MessageCharactorInfomationData
{
	public int Index { get; private set; }

	public Texture2D Character { get; private set; }

	public uint Level { get; private set; }

	public uint Awakening { get; private set; }

	public float AwakeRate { get; private set; }

	public Color RegionColor { get; private set; }

	public int MapKey { get; private set; }

	public uint Reincarnation { get; private set; }

	public MessageCharactorInfomationData(int index, int mapKey, Texture2D character, uint level, uint awakening, float awakeRate, Color regionColor, uint reincarnation)
	{
		SetData(index, mapKey, character, level, awakening, awakeRate, regionColor, reincarnation);
	}

	public void SetData(int index, int mapKey, Texture2D character, uint level, uint awakening, float awakeRate, Color regionColor, uint reincarnation)
	{
		Index = index;
		Character = character;
		Level = level;
		Awakening = awakening;
		AwakeRate = awakeRate;
		MapKey = mapKey;
		RegionColor = regionColor;
		Reincarnation = reincarnation;
	}
}
