using MAI2.Util;
using Manager;

public class KaleidxExTrack : SpecialEffectBase
{
	public override void initialize(SpecialEffectManager.EffectType effectType, SpecialEffectObjBase effect, int monitorIndex)
	{
		base.initialize(effectType, effect, monitorIndex);
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
		KaleidxExTrackObject obj = effect as KaleidxExTrackObject;
		obj.SetIsEntry(userData.IsEntry);
		obj.SetActive(isActive: true);
		Singleton<GamePlayManager>.Instance.SetWaitStartGame(flag: true);
		Singleton<SpecialEffectManager>.Instance.SetEffectSequenceType(SpecialEffectManager.EffectSequenceType.ExTrack);
	}

	public override void AddEffect(SpecialEffectObjBase effect, int monitorIndex)
	{
		KaleidxExTrackObject kaleidxExTrackObject = effect as KaleidxExTrackObject;
		if (kaleidxExTrackObject != null)
		{
			kaleidxExTrackObject.Initialize();
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			((KaleidxExTrackObject)effect).SetIsEntry(userData.IsEntry);
			kaleidxExTrackObject.SetActive(isActive: true);
		}
		base.AddEffect(effect, monitorIndex);
	}

	public override bool IsEnd()
	{
		bool result = true;
		SpecialEffectObjBase[] effect = GetEffect();
		for (int i = 0; i < effect.Length; i++)
		{
			if (effect[i] != null && (effect[i] as KaleidxExTrackObject).IsEntry && !effect[i].IsEnd)
			{
				result = false;
			}
		}
		return result;
	}
}
