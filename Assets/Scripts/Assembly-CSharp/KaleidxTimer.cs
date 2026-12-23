using Manager;

public class KaleidxTimer : SpecialEffectBase
{
	public override void initialize(SpecialEffectManager.EffectType effectType, SpecialEffectObjBase effect, int monitorIndex)
	{
		base.initialize(effectType, effect, monitorIndex);
	}

	public override void AddEffect(SpecialEffectObjBase effect, int monitorIndex)
	{
		base.AddEffect(effect, monitorIndex);
		effect.Initialize();
	}

	public override void DeleteEffect()
	{
		base.DeleteEffect();
	}

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
	}

	public override bool IsEnd()
	{
		return base.IsEnd();
	}
}
