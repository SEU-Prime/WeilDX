using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor
{
	public class MapStockController : MonoBehaviour
	{
		public class CommonNumber
		{
			public Sprite[] texSign = new Sprite[2];

			public Sprite[] texNumber = new Sprite[10];

			public void Load(string file)
			{
				Sprite[] array = Resources.LoadAll<Sprite>(file);
				texSign[0] = Object.Instantiate(array[10]);
				texSign[1] = Object.Instantiate(array[11]);
				for (int i = 0; i < 10; i++)
				{
					texNumber[i] = Object.Instantiate(array[i]);
				}
			}

			private string GetBasePath()
			{
				return "Common/Sprites/Number";
			}

			public string GetSpritePath(string file)
			{
				return GetBasePath() + "/" + file;
			}
		}

		public class StockOdometerNumber
		{
			public CommonNumber _texNumber = new CommonNumber();

			public Image[] digits = new Image[3];

			public StockOdometerNumber(GameObject obj)
			{
				Transform transform = obj.transform;
				digits[2] = transform.GetChild(0).gameObject.GetComponent<Image>();
				digits[1] = transform.GetChild(1).gameObject.GetComponent<Image>();
				digits[0] = transform.GetChild(2).gameObject.GetComponent<Image>();
				string spritePath = _texNumber.GetSpritePath("UI_CHR_Num_Distance_02");
				_texNumber.Load(spritePath);
			}

			private void SetDigits(int i, int num)
			{
				digits[i].sprite = _texNumber.texNumber[num];
				digits[i].gameObject.SetActive(value: true);
			}

			public void SetNumber(uint d)
			{
				if (d > 999000)
				{
					d = 999000u;
				}
				string text = (d / 1000).ToString();
				for (int i = text.Length; i < digits.Count(); i++)
				{
					SetDigits(i, 0);
					digits[i].gameObject.SetActive(value: false);
				}
				for (int j = 0; j < text.Length; j++)
				{
					int num = text.Length - 1 - j;
					if (num < 0)
					{
						num = 0;
					}
					string s = text.Substring(j, 1);
					SetDigits(num, int.Parse(s));
				}
			}
		}

		private StockOdometerNumber _stockMeter;

		[SerializeField]
		public GameObject _downArrow;

		[SerializeField]
		public GameObject _meterParent;

		[SerializeField]
		public Animator _stockAnime;

		public void Init()
		{
			_stockMeter = new StockOdometerNumber(_meterParent);
		}

		public void SetNumber(uint d)
		{
			if (_stockMeter == null)
			{
				Init();
			}
			_stockMeter.SetNumber(d);
		}

		public void SetDownArrowActive(bool active)
		{
			_downArrow.SetActive(active);
		}

		public void SetLoopAnime()
		{
		}
	}
}
