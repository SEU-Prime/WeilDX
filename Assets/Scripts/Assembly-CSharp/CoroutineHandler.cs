using System.Collections;
using UnityEngine;

public class CoroutineHandler : MonoBehaviour
{
	protected static CoroutineHandler m_Instance;

	public static CoroutineHandler instance
	{
		get
		{
			if (m_Instance == null)
			{
				GameObject obj = new GameObject("CoroutineHandler");
				Object.DontDestroyOnLoad(obj);
				m_Instance = obj.AddComponent<CoroutineHandler>();
			}
			return m_Instance;
		}
	}

	public static Coroutine StartStaticCoroutine(IEnumerator coroutine)
	{
		return instance.StartCoroutine(coroutine);
	}

	public static void StopStaticCoroutine(Coroutine coroutine)
	{
		instance.StopCoroutine(coroutine);
		Object.Destroy(m_Instance.gameObject);
		m_Instance = null;
	}
}
