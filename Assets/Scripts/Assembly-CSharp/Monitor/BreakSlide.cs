using MAI2.Util;
using Manager;
using Process;
using UnityEngine;

namespace Monitor
{
	public class BreakSlide : MonoBehaviour
	{
		[SerializeField]
		protected SpriteRenderer EffectSprite;

		public SpriteRenderer SpriteRender;

		public void SetSprite(int MonitorIndex, int NoteIndex)
		{
			SpriteRender.sprite = GameNoteImageContainer.BreakSlide[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign];
			EffectSprite.sprite = GameNoteImageContainer.BreakSlideEff[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign];
			EffectSprite.sortingOrder = -(NoteIndex * 10) + 1;
		}

		public void SetSortingOrder(int order)
		{
			SpriteRender.sortingOrder = order;
			EffectSprite.sortingOrder = order + 1;
		}

		public void UpdateBreakEffect()
		{
			float a = SpriteRender.color.a;
			if (a < 0f)
			{
				EffectSprite.color = new Color(1f, 1f, 1f, 0f);
			}
			else
			{
				EffectSprite.color = new Color(1f, 1f, 1f, Mathf.Sin(GameManager.GetGameFrame() * 0.19999501f) * 0.15f * a);
			}
		}
	}
}
