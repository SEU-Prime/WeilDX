using UnityEngine;
using UnityEngine.UI;

public class DebugNGDownLoadMusicList : MonoBehaviour
{
	[SerializeField]
	private GameObject UIObject;

	[SerializeField]
	private Text text;

	public bool hasNGMusic { get; private set; }

	public void SearchNGDLMusic()
	{
	}

	public void SetVisable(bool visable)
	{
		if (!(UIObject == null) && (!visable || hasNGMusic))
		{
			UIObject.SetActive(visable);
		}
	}
}
