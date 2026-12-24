using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using MAI2.Util;
using Manager;
using UnityEngine;

[ProjectPrefs("AssetBundleRootDirectory", "アセットバンドルの対象となるルートディレクトリへのPath", "AssetBundle", typeof(string))]
public class AssetBundleManager
{
	public const string ASSETBUNDLE_ROOT_DIRECTORY = "AssetBundleRootDirectory";

	private const int threadCount = 16;

	public bool isDone;

	private MonoBehaviour coroutineObject;

	private Dictionary<string, AssetBundle> cacheAssetBundleDic;

	private AssetBundleManifest manifest;

	private Queue<string> queue;

	private string directoryPath;

	private int totalNumber;

	private float progress;

	public AssetBundleManager(string assetbundleDirectoryPath, MonoBehaviour coroutineObject)
	{
		this.coroutineObject = coroutineObject;
		cacheAssetBundleDic = new Dictionary<string, AssetBundle>();
		string assetBundlePath = Singleton<OptionDataManager>.Instance.GetAssetBundlePath("AssetBundleImages");
		if (File.Exists(assetBundlePath))
		{
			AssetBundle assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
			manifest = assetBundle.LoadAsset<AssetBundleManifest>("assetbundlemanifest");
		}
	}

	public float GetLoadProgress()
	{
		return progress;
	}

	public string[] GetAllAssetBundlePathNames()
	{
		if (manifest != null)
		{
			return manifest.GetAllAssetBundles();
		}
		return null;
	}

	public void LoadAllAssetBundle()
	{
		if (manifest != null)
		{
			// Loading all 46k+ image bundles before the entry screen makes startup
			// take many minutes (and can stall on a single delayed request). Keep
			// the manifest only and load each bundle on first use instead.
			queue = new Queue<string>();
			totalNumber = 0;
			progress = 1f;
			isDone = true;
			return;
		}
		throw new Exception("Manifestが存在していません");
	}

	private IEnumerator CheckAllLoadEnded(Queue<string> queue)
	{
		yield return new WaitWhile(delegate
		{
			progress = 1f - (float)queue.Count / (float)totalNumber;
			return queue.Count > 0;
		});
		isDone = true;
	}

	private IEnumerator LoadAssetBundleAsync(Queue<string> queue, Action<string, AssetBundle> onSucess)
	{
		while (queue.Count > 0)
		{
			string path = queue.Dequeue();
			AssetBundleCreateRequest requeset = AssetBundle.LoadFromFileAsync(Singleton<OptionDataManager>.Instance.GetAssetBundlePath(path));
			yield return new WaitWhile(() => !requeset.isDone);
			OnSucess(path, requeset.assetBundle);
		}
	}

	private void OnSucess(string name, AssetBundle loadedAssetBundle)
	{
		try
		{
			string text = name.ToLower();
			string extension = Path.GetExtension(text);
			cacheAssetBundleDic.Add(text.Replace(extension, string.Empty), loadedAssetBundle);
		}
		catch
		{
		}
	}

	private AssetBundle LoadIndexedBundle(string bundleName)
    {
        if (cacheAssetBundleDic.TryGetValue(bundleName, out var cached) && cached != null)
            return cached;
        string path = Singleton<OptionDataManager>.Instance.GetAssetBundlePath(bundleName);
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
        var loaded = AssetBundle.LoadFromFile(path);
        if (loaded != null) cacheAssetBundleDic[bundleName] = loaded;
        return loaded;
    }

    private AssetBundle GetOrLoadAssetBundle(string assetPath)
    {
        // The index and manifest use .ab; the internal object keeps its original extension.
        string key = Path.ChangeExtension(assetPath.Replace((char)92,'/'), ".ab").ToLowerInvariant();
        if (cacheAssetBundleDic.TryGetValue(key, out var cached) && cached != null)
            return cached;
        if (manifest != null)
        {
            foreach (string dependency in manifest.GetAllDependencies(key))
                if (LoadIndexedBundle(dependency) == null)
                    Debug.LogWarning("[Weil] Missing dependency: " + dependency);
        }
        var result = LoadIndexedBundle(key);
        if (result == null) result = LoadIndexedBundle(assetPath + ".ab");
        if (result == null) Debug.LogWarning("[Weil] Missing bundle: " + key);
        return result;
    }

    public T LoadAsset<T>(string assetPath) where T : UnityEngine.Object
	{
		string name = "Assets/" + ProjectPrefs.GetString("AssetBundleRootDirectory") + assetPath;
		AssetBundle bundle = GetOrLoadAssetBundle(assetPath);
		if (bundle == null)
		{
			return null;
		}
		T result = bundle.LoadAsset<T>(name);
		if (result == null)
		{
			foreach (string assetName in bundle.GetAllAssetNames())
			{
				if (string.Equals(assetName, name, System.StringComparison.OrdinalIgnoreCase))
				{
					result = bundle.LoadAsset<T>(assetName);
					UnityEngine.Debug.Log("[SDGBDEBUG] ABCASE " + name + " -> " + assetName + " result=" + (result != null));
					break;
				}
			}
		}
		return result;
	}

	public AssetBundleRequest LoadAssetAsync<T>(string assetPath) where T : UnityEngine.Object
	{
		string name = "Assets/" + ProjectPrefs.GetString("AssetBundleRootDirectory") + assetPath;
		AssetBundle bundle = GetOrLoadAssetBundle(assetPath);
		if (bundle == null)
		{
			return null;
		}
		return bundle.LoadAssetAsync<T>(name);
	}
}
