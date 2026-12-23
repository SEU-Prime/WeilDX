using DB;
using IO;
using Mai2.Mai2Cue;
using Monitor.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.Entry.Parts.Screens
{
	public class DisplayFelicaSiteAndQR : EntryScreen
	{
		[SerializeField]
		private RawImage _rawImage;

		[SerializeField]
		private TextMeshProUGUI _title;

		[SerializeField]
		private TextMeshProUGUI _message;

		public override void Open(params object[] args)
		{
			_ = (string)args[0];
			_title.text = CommonMessageID.Entry_FelicaSiteAndQR_Title.GetName();
			_message.text = CommonMessageID.Entry_FelicaSiteAndQR.GetName();
			base.Open(args);
			OpenOperationInformation(OperationInformationController.InformationType.Hide);
			EntryMonitor.OpenPromotion(PromotionType.None);
			PlaySE(Cue.SE_ENTRY_AIME_CODE);
			if (_rawImage.texture != null)
			{
				Object.Destroy(_rawImage.texture);
			}
			_rawImage.texture = QRImage.encode("https://lng-tgk-aime-gw.am-all.net/common_auth/login?site_id=maimaidxex&redirect_url=https://maimaidx-eng.com/maimai-mobile/&back_url=https://maimai.sega.com/", 5, 4, 1, 9);
			CreateButton(ButtonType.Skip, delegate
			{
				EntryMonitor.ResponseYes();
			});
			ActivateButtons();
		}

		protected override void OnDestroy()
		{
			if (_rawImage.texture != null)
			{
				Object.Destroy(_rawImage.texture);
			}
			base.OnDestroy();
		}
	}
}
