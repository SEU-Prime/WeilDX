using DB;
using Mai2.Voice_000001;
using Monitor.Common;

namespace Monitor.Entry.Parts.Screens
{
	public class ConfirmGuest : EntryScreen
	{
		protected bool UpdateOperationInformation;

		public override void Open(params object[] args)
		{
			base.Open(args);
			OpenCommonWindow(WindowMessageID.EntryConfirmGuest);
			EntryMonitor.OpenPromotion(PromotionType.None);
			OpenOperationInformation(OperationInformationController.InformationType.Hide);
			PlayVoice(Cue.VO_000009);
			CreateButton(ButtonType.Entry, delegate
			{
				EntryMonitor.ResponseYes();
			}, () => true);
			CreateButton(ButtonType.No, delegate
			{
				EntryMonitor.ResponseNo();
			});
			ActivateButtons();
			Delay.StartDelay(0.35f, delegate
			{
				UpdateOperationInformation = true;
			});
		}

		protected override void StateUpdate(float deltaTime)
		{
			if (UpdateOperationInformation)
			{
				OpenOperationInformation(isAimeUser: true, isFreedom: false);
			}
		}

		public override void Close()
		{
			base.Close();
			UpdateOperationInformation = false;
			Delay.Stop();
		}
	}
}
