using DB;
using Monitor.Common;

namespace Monitor.Entry.Parts.Screens
{
	public class NoticeDataMigration : EntryScreen
	{
		public override void Open(params object[] args)
		{
			base.Open(args);
			OpenCommonWindow(WindowMessageID.EntryNoticeDataMigration);
			OpenOperationInformation(OperationInformationController.InformationType.Hide);
			EntryMonitor.OpenPromotion(PromotionType.None);
			CreateButton(ButtonType.Skip, delegate
			{
				EntryMonitor.ResponseYes();
			});
			ActivateButtons();
		}
	}
}
