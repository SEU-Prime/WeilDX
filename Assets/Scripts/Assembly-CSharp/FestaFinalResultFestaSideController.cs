using DB;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class FestaFinalResultFestaSideController : MonoBehaviour
{
	public enum RankSpriteType
	{
		First,
		Second,
		Third,
		Max
	}

	[SerializeField]
	private Image festaSideColor;

	[SerializeField]
	private TextMeshProUGUI festaSideName;

	[SerializeField]
	private MultipleImage rank;

	[SerializeField]
	private TextMeshProUGUI festaSideRate;

	[SerializeField]
	private Image winImage;

	[SerializeField]
	private Image yourTeam;

	public void SetFestaSideColor(Color color)
	{
		festaSideColor.color = color;
	}

	public void SetFestaSideName(string text)
	{
		festaSideName.SetText(text);
	}

	public void ChangeRankSprite(RankSpriteType spriteType)
	{
		if (spriteType >= RankSpriteType.First && (int)spriteType < rank.MultiSprites.Count)
		{
			rank.ChangeSprite((int)spriteType);
		}
	}

	public void SetFestaSideRate(int num)
	{
		string text = string.Format(CirclefestaID.FinalRateFestaSideRate.GetName(), num.ToString());
		festaSideRate.SetText(text);
	}

	public void SetWinImageVisable(bool visable)
	{
		winImage.gameObject.SetActive(visable);
	}

	public void SetYourTeamVisable(bool visable)
	{
		yourTeam.gameObject.SetActive(visable);
	}

	public static RankSpriteType ConvertRankToRankSpriteType(int num)
	{
		RankSpriteType result = RankSpriteType.First;
		num--;
		if (num >= 0 && num < 3)
		{
			result = (RankSpriteType)num;
		}
		return result;
	}
}
