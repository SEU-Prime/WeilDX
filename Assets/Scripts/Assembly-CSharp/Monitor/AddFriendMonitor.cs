using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Process;
using TMPro;
using UnityEngine;

namespace Monitor
{
	public class AddFriendMonitor : MonitorBase
	{
		public enum InputStatus
		{
			None,
			Yes,
			No
		}

		[SerializeField]
		private AddFriendButtonController _buttonController;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private AddFriendUserDataUI[] _userDataUIs;

		[SerializeField]
		private TextMeshProUGUI _dialogText;

		[SerializeField]
		private TextMeshProUGUI _dialogTextCaution;

		private AssetManager _assetManager;

		private InputStatus _inputStatus;

		private string _multiUserName = "";

		private AddFriendProcess.AddFriendSequence _state;

		public bool IsEndAnimation()
		{
			return _animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
		}

		public bool IsInputStateNone()
		{
			return _inputStatus == InputStatus.None;
		}

		public bool IsAddFriendCancel()
		{
			return _inputStatus == InputStatus.No;
		}

		public bool IsAddFriend()
		{
			return _inputStatus == InputStatus.Yes;
		}

		public void SetState(AddFriendProcess.AddFriendSequence state)
		{
			_state = state;
		}

		public override void Initialize(int playerIndex, bool isActive)
		{
			base.Initialize(playerIndex, isActive);
			_buttonController.Initialize(playerIndex);
			_inputStatus = InputStatus.None;
			for (int i = 0; i < 2; i++)
			{
				bool flag = monitorIndex == i;
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!flag)
				{
					_multiUserName = userData.Detail.UserName;
				}
				Texture2D iconTexture2D = _assetManager.GetIconTexture2D(flag ? monitorIndex : i, userData.Detail.ViewIconID);
				_userDataUIs[i].Initialize(iconTexture2D, userData.Detail, i, flag);
			}
			_animator.SetTrigger("In");
			string text = string.Format(AddFriendTextID.FriendInfo.GetName(), _multiUserName);
			_dialogText.SetText(text);
			_dialogTextCaution.SetText(AddFriendTextID.AddFriendCaution.GetName());
		}

		public void SetAssetManager(AssetManager asset)
		{
			_assetManager = asset;
		}

		public void PressedButton(InputManager.ButtonSetting button)
		{
			switch (button)
			{
			case InputManager.ButtonSetting.Button04:
				_inputStatus = InputStatus.Yes;
				break;
			case InputManager.ButtonSetting.Button05:
				_inputStatus = InputStatus.No;
				break;
			}
			_buttonController.SetAnimationActive((int)button);
		}

		public void SetActiveButton(bool isActive)
		{
			_buttonController.SetVisible(isActive, InputManager.ButtonSetting.Button04, InputManager.ButtonSetting.Button05);
		}

		public void SetActiveDecideObject(int playerIndex, bool isActive)
		{
			_userDataUIs[playerIndex].SetActiveDecideObject(playerIndex, isActive);
		}

		public void UpdateDialogText()
		{
			_animator.SetTrigger("Enabled");
			SoundManager.PlaySE(Cue.SE_ENTRY_BESTFRIEND, base.MonitorIndex);
			string text = string.Format(AddFriendTextID.AddFriend.GetName(), _multiUserName);
			_dialogText.SetText(text);
		}

		public override void ViewUpdate()
		{
		}
	}
}
