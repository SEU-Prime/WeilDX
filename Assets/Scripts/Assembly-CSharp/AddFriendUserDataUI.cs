using Manager;
using Manager.UserDatas;
using Process;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class AddFriendUserDataUI : MonoBehaviour
{
	[SerializeField]
	private RawImage _playerIcon;

	[SerializeField]
	private TextMeshProUGUI _playerName;

	[SerializeField]
	private Image _playerRatingBase;

	[SerializeField]
	private SpriteCounter _playerRating;

	[SerializeField]
	private Image _playerClass;

	[SerializeField]
	private Image _playerUdemae;

	[SerializeField]
	private MultipleImage _playerBaseImage;

	[SerializeField]
	private MultipleImage _playerImage;

	[SerializeField]
	private GameObject[] _decideObject;

	public void Initialize(Texture2D userIcon, UserDetail userData, int playerIndex, bool isMyMonitor)
	{
		UdemaeID classRank = (UdemaeID)userData.ClassRank;
		uint courseRank = userData.CourseRank;
		_playerIcon.texture = userIcon;
		_playerName.SetText(userData.UserName);
		_playerRating.ChangeText(userData.Rating.ToString().PadLeft(5));
		_playerRatingBase.sprite = Resources.Load<Sprite>("Common/Sprites/DXRating/UI_CMN_DXRating_S_" + ResultProcess.GetRatePlate(userData.Rating));
		_playerClass.sprite = Resources.Load<Sprite>($"Common/Sprites/Class/UI_CMN_Class_S_{classRank.GetEnumValue():00}");
		_playerUdemae.sprite = Resources.Load<Sprite>("Process/Course/Sprites/DaniPlate/UI_DNM_DaniPlate_" + courseRank.ToString("00"));
		_playerImage.ChangeSprite(playerIndex);
		_playerImage.gameObject.SetActive(isMyMonitor);
		_playerBaseImage.ChangeSprite(playerIndex);
	}

	public void SetActiveDecideObject(int playerIndex, bool isActive)
	{
		_decideObject[playerIndex].SetActive(isActive);
	}
}
