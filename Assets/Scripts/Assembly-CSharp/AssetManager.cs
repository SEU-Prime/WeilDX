using System.IO;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using UnityEngine;
using Util;

public class AssetManager
{
	private AssetBundleManager assetBundleManager;

	public const string IconDummyName = "Icon/UI_Icon_000000.png";

	public const string PlateDummyName = "NamePlate/UI_Plate_000000.png";

	public const string PartnerDummyName = "Partner/UI_PartnerIcon_000000.png";

	public const string FrameDummyName = "Frame/UI_Frame_000000.png";

	public const string FrameMaskDummyName = "FrameMask/UI_FrameMask_000000.png";

	public const string FramePatternDummyName = "FramePattern/UI_FramePattern_000000.png";

	public const string FrameThumbDummyName = "Frame_S/UI_Frame_000000_S.png";

	public const string CharaDummyName = "Chara/UI_Chara_000000.png";

	public const string PartnerResultDummyName = "Partner/UI_PartnerResult_000001.png";

	public const string JacketDummyName = "Jacket/UI_Jacket_000000.png";

	public const string JacketThumbDummyName = "Jacket_S/UI_Jacket_000000_S.png";

	public const string RightDummyName = "Rights/UI_Rights_000000.png";

	public const string SilhouetDummyName = "Silhouette/UI_Silhouette_000000.png";

	public const string SilhouetBossName = "Silhouette/UI_Silhouette_000100.png";

	public const string PhotoFrameDummyName = "PhotoFrame/UI_PhotoFrame_000000.png";

	public const string CardCharaThumbDummyName = "CardChara_S/UI_CardChara_000000_S.png";

	public const string CardBaseThumbDummyName = "CardBase_S/UI_CardBase_0000000_000000_S.png";

	public const string CardFrameThumbDummyName = "CardFrame_S/UI_CardFrame_0000000_S.png";

	public const string IconRandomFileName = "Icon/UI_Icon_00000{0}.png";

	public const string PlateRandomFileName = "NamePlate/UI_Plate_00000{0}.png";

	public const string FrameRandomFileName = "Frame/UI_Frame_00000{0}.png";

	public const string FrameThumbRandomFileName = "Frame_S/UI_Frame_00000{0}_S.png";

	public const string FestaImageDummyName = "FST_Image/UI_FST_Image_000000.png";

	public const string FestaRightsDummyName = "FST_Image/UI_FST_Rights_000000.png";

	private static AssetManager _instance;

	public static void SetInstance(AssetManager asset)
	{
		_instance = asset;
	}

	public static AssetManager Instance()
	{
		return _instance;
	}

	public AssetManager(MonoBehaviour monoBehaviour)
	{
		string fullPath = Path.GetFullPath(Path.Combine(PlatformPaths.StreamingAssets, "A000/AssetBundleImages/"));
		assetBundleManager = new AssetBundleManager(fullPath, monoBehaviour);
	}

	public void Initialize()
	{
		assetBundleManager.LoadAllAssetBundle();
	}

	public bool IsDone()
	{
		return assetBundleManager.isDone;
	}

	public float GetProgress()
	{
		return assetBundleManager.GetLoadProgress();
	}

	public string[] GetAllAssetBundlePathNames()
	{
		return assetBundleManager.GetAllAssetBundlePathNames();
	}

	public T LoadAsset<T>(string dataPath) where T : Object
	{
		if (dataPath == null)
		{
			return null;
		}
		dataPath = dataPath.ToLower();
		if (dataPath == null || dataPath.Length == 0)
		{
			return null;
		}
		return assetBundleManager.LoadAsset<T>(dataPath);
	}

	public AssetBundleRequest LoadAssetAcync<T>(string dataPath) where T : Object
	{
		dataPath = dataPath.ToLower();
		return assetBundleManager.LoadAssetAsync<T>(dataPath);
	}

	public Texture2D GetJacketTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetMusic(id) == null)
		{
			return GetJacketTexture2D("Jacket/UI_Jacket_000000.png");
		}
		return GetJacketTexture2D(Singleton<DataManager>.Instance.GetMusic(id).jacketFile);
	}

	public Texture2D GetJacketTexture2D(string filename)
	{
		filename = Singleton<DataManager>.Instance.ReplaceIfDresscode(filename);
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Jacket/UI_Jacket_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetJacketThumbTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetMusic(id) == null)
		{
			return GetJacketThumbTexture2D("Jacket_S/UI_Jacket_000000_S.png");
		}
		return GetJacketThumbTexture2D(Singleton<DataManager>.Instance.GetMusic(id).thumbnailName);
	}

	public Texture2D GetJacketThumbTexture2D(string filename)
	{
		filename = Singleton<DataManager>.Instance.ReplaceIfDresscode(filename);
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Jacket_S/UI_Jacket_000000_S.png");
		}
		return texture2D;
	}

	public Texture2D GetIconTexture2D(int playerIndex, int id)
	{
		if (id == 10 && playerIndex < 2 && playerIndex >= 0 && null != GameManager.FaceIconTexture[playerIndex])
		{
			return GameManager.FaceIconTexture[playerIndex];
		}
		if (Singleton<DataManager>.Instance.GetIcon(id) == null)
		{
			if (!GameCommonSetting.IsRandom(id))
			{
				return GetIconTexture2D("Icon/UI_Icon_000000.png");
			}
			return GetIconTexture2D($"Icon/UI_Icon_00000{id}.png");
		}
		return GetIconTexture2D(Singleton<DataManager>.Instance.GetIcon(id).fileName);
	}

	private Texture2D GetIconTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Icon/UI_Icon_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetPlateTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetPlate(id) == null)
		{
			if (!GameCommonSetting.IsRandom(id))
			{
				return GetPlateTexture2D("NamePlate/UI_Plate_000000.png");
			}
			return GetIconTexture2D($"NamePlate/UI_Plate_00000{id}.png");
		}
		return GetPlateTexture2D(Singleton<DataManager>.Instance.GetPlate(id).fileName);
	}

	public Texture2D GetPlateTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("NamePlate/UI_Plate_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetPartnerTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetPartner(id) == null)
		{
			return GetPartnerTexture2D("Partner/UI_PartnerIcon_000000.png");
		}
		return GetPartnerTexture2D(Singleton<DataManager>.Instance.GetPartner(id).fileName);
	}

	public Texture2D GetPartnerTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Partner/UI_PartnerIcon_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetFrameTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetFrame(id) == null)
		{
			if (!GameCommonSetting.IsRandom(id))
			{
				return GetFrameTexture2D("Frame/UI_Frame_000000.png");
			}
			return GetIconTexture2D($"Frame/UI_Frame_00000{id}.png");
		}
		return GetFrameTexture2D(Singleton<DataManager>.Instance.GetFrame(id).fileName);
	}

	public Texture2D GetFrameTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Frame/UI_Frame_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetFrameMaskTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetFrame(id) == null)
		{
			return GetFrameMaskTexture2D("FrameMask/UI_FrameMask_000000.png");
		}
		return GetFrameMaskTexture2D(Singleton<DataManager>.Instance.GetFrame(id).maskName);
	}

	public Texture2D GetFrameMaskTexture2D(string filename)
	{
		Texture2D texture2D = null;
		if (filename.Length > 0)
		{
			texture2D = LoadAsset<Texture2D>(filename);
		}
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("FrameMask/UI_FrameMask_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetFramePatternTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetFrame(id) == null)
		{
			return GetFramePatternTexture2D("FramePattern/UI_FramePattern_000000.png");
		}
		return GetFramePatternTexture2D(Singleton<DataManager>.Instance.GetFrame(id).patternName);
	}

	public Texture2D GetFramePatternTexture2D(string filename)
	{
		Texture2D texture2D = null;
		if (filename.Length > 0)
		{
			texture2D = LoadAsset<Texture2D>(filename);
		}
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("FramePattern/UI_FramePattern_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetFrameThumbTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetFrame(id) == null)
		{
			if (!GameCommonSetting.IsRandom(id))
			{
				return GetFrameThumbTexture2D("Frame_S/UI_Frame_000000_S.png");
			}
			return GetIconTexture2D($"Frame_S/UI_Frame_00000{id}_S.png");
		}
		return GetFrameThumbTexture2D(Singleton<DataManager>.Instance.GetFrame(id).thumbnailName);
	}

	public Texture2D GetFrameThumbTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Frame_S/UI_Frame_000000_S.png");
		}
		return texture2D;
	}

	public Texture2D GetCharacterTexture2D(int id)
	{
		if (Singleton<DataManager>.Instance.GetChara(id) == null)
		{
			return GetCharacterTexture2D("Chara/UI_Chara_000000.png");
		}
		return GetCharacterTexture2D(Singleton<DataManager>.Instance.GetChara(id).imageFile);
	}

	public Texture2D GetCharacterTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Chara/UI_Chara_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetPartnerResultTexture2D(int id)
	{
		string dataPath = "Partner/UI_PartnerResult_" + id.ToString("000000") + ".png";
		Texture2D texture2D = LoadAsset<Texture2D>(dataPath);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Partner/UI_PartnerResult_000001.png");
		}
		return texture2D;
	}

	public Texture2D GetPhotoFrameTexture2D(int id)
	{
		PhotoFrameData photoFrame = Singleton<DataManager>.Instance.GetPhotoFrame(id);
		if (photoFrame != null)
		{
			return GetPhotoFrameTexture2D(photoFrame.imageFile);
		}
		return null;
	}

	public Texture2D GetPhotoFrameTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("PhotoFrame/UI_PhotoFrame_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetRightTexture2D(int id)
	{
		return GetRightTexture2D(Singleton<DataManager>.Instance.GetMusic(id).rightFile);
	}

	public Texture2D GetRightTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Rights/UI_Rights_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetSilhouetteTexture2D(int id)
	{
		MapSilhouetteData mapSilhouetteData = Singleton<DataManager>.Instance.GetMapSilhouetteData(id);
		if (mapSilhouetteData != null)
		{
			return GetSilhouetteTexture2D(mapSilhouetteData.fileName);
		}
		return null;
	}

	public Texture2D GetSilhouetteTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Silhouette/UI_Silhouette_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetCardCharaTexture2D(int id)
	{
		return GetCardCharaTexture2D(Singleton<DataManager>.Instance.GetCardChara(id).thumbnailName);
	}

	public Texture2D GetCardCharaTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("CardChara_S/UI_CardChara_000000_S.png");
		}
		return texture2D;
	}

	public Texture2D GetCardBaseTexture2D(int id, int effectId)
	{
		string filename = "CardBase_S/UI_CardBase_" + $"{id:D7}_" + $"{effectId:D6}" + "_S.png";
		return GetCardBaseTexture2D(filename);
	}

	private Texture2D GetCardBaseTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("CardBase_S/UI_CardBase_0000000_000000_S.png");
		}
		return texture2D;
	}

	public Texture2D GetCardFrameTexture2D(int id)
	{
		return GetCardFrameTexture2D(Singleton<DataManager>.Instance.GetCardType(id).frameThumbnailName);
	}

	public Texture2D GetCardFrameTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("CardFrame_S/UI_CardFrame_0000000_S.png");
		}
		return texture2D;
	}

	public Texture2D GetScoreRankingTexture2D(int id)
	{
		return GetScoreRankingTexture2D(Singleton<DataManager>.Instance.GetScoreRanking(id)?.FileName);
	}

	public Texture2D GetScoreRankingTexture2D(string filename)
	{
		Texture2D texture2D = null;
		if (filename != null)
		{
			texture2D = LoadAsset<Texture2D>(filename);
		}
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("Frame_S/UI_Frame_000000_S.png");
		}
		return texture2D;
	}

	public GameObject GetIslandPrefab(int id)
	{
		string dataPath = "Map/Prefab/Island/UI_" + $"{id:D6}" + ".prefab";
		GameObject gameObject = LoadAsset<GameObject>(dataPath);
		if (gameObject == null)
		{
			id = 1;
			dataPath = "Map/Prefab/Island/UI_" + $"{id:D6}" + ".prefab";
			gameObject = LoadAsset<GameObject>(dataPath);
		}
		return gameObject;
	}

	public GameObject GetIslandPrefab(string _filename)
	{
		string dataPath = "Map/Prefab/Island/" + _filename + ".prefab";
		GameObject gameObject = LoadAsset<GameObject>(dataPath);
		_ = gameObject == null;
		return gameObject;
	}

	public Texture2D GetIslandBgTexture(string filename)
	{
		string dataPath = "Map/Sprite/BG" + filename + ".png";
		Texture2D texture2D = LoadAsset<Texture2D>(dataPath);
		_ = texture2D == null;
		return texture2D;
	}

	public GameObject GetNaviCharaPrefab(int id)
	{
		string dataPath = "NaviChara/Prefab/UI_Navichara_" + $"{id:D2}" + ".prefab";
		GameObject gameObject = LoadAsset<GameObject>(dataPath);
		if (gameObject == null)
		{
			id = 1;
			dataPath = "NaviChara/Prefab/UI_Navichara_" + $"{id:D2}" + ".prefab";
			gameObject = LoadAsset<GameObject>(dataPath);
		}
		return gameObject;
	}

	public Texture2D GetNaviCharaIcon(int id)
	{
		string dataPath = "NaviChara/Icon/UI_CMN_NaviChara_Icon_" + $"{id:D2}" + ".png";
		Texture2D texture2D = LoadAsset<Texture2D>(dataPath);
		if (texture2D == null)
		{
			id = 1;
			dataPath = "NaviChara/Icon/UI_CMN_NaviChara_Icon_" + $"{id:D2}" + ".png";
			texture2D = LoadAsset<Texture2D>(dataPath);
		}
		return texture2D;
	}

	public Sprite GetMapBgSprite(int mapId, string filename)
	{
		string dataPath = "Map/Sprite/BG/" + mapId.ToString("000000") + "/" + filename + ".png";
		Sprite sprite = LoadAsset<Sprite>(dataPath);
		if (sprite == null)
		{
			mapId = (Singleton<MapMaster>.Instance.IsCollaboMap(mapId) ? 990001 : 999999);
			dataPath = "Map/Sprite/BG/" + mapId.ToString("000000") + "/" + filename + ".png";
			sprite = LoadAsset<Sprite>(dataPath);
		}
		return sprite;
	}

	public Texture2D GetMapBgTexture2D(int mapId, string filename)
	{
		string dataPath = "Map/Sprite/BG/" + mapId.ToString("000000") + "/" + filename + ".png";
		Texture2D texture2D = LoadAsset<Texture2D>(dataPath);
		if (texture2D == null)
		{
			mapId = 1;
			dataPath = "Map/Sprite/BG/" + mapId.ToString("000000") + "/" + filename + ".png";
			texture2D = LoadAsset<Texture2D>(dataPath);
		}
		return texture2D;
	}

	public Sprite GetTabTitleSprite(string filename)
	{
		string path = SelectorTab.CategoryTabImagePath + filename;
		Sprite sprite = Resources.Load<Sprite>(path);
		if (sprite == null)
		{
			path = "TabTitle/" + filename + ".png";
			sprite = LoadAsset<Sprite>(path);
			_ = sprite == null;
		}
		return sprite;
	}

	public Texture2D GetTabTitleTexture2D(string filename)
	{
		string path = SelectorTab.CategoryTabImagePath + filename;
		Texture2D texture2D = Resources.Load<Texture2D>(path);
		if (texture2D == null)
		{
			path = "TabTitle/" + filename + ".png";
			texture2D = LoadAsset<Texture2D>(path);
			_ = texture2D == null;
		}
		return texture2D;
	}

	public GameObject GetSpecialEffectPrefab(string _filename)
	{
		string dataPath = "SpecialEffect/Prefab/" + _filename + ".prefab";
		GameObject gameObject = LoadAsset<GameObject>(dataPath);
		_ = gameObject == null;
		return gameObject;
	}

	public Texture2D GetFestaTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("FST_Image/UI_FST_Image_000000.png");
		}
		return texture2D;
	}

	public Texture2D GetFestaRightsTexture2D(string filename)
	{
		Texture2D texture2D = LoadAsset<Texture2D>(filename);
		if (texture2D == null)
		{
			texture2D = LoadAsset<Texture2D>("FST_Image/UI_FST_Rights_000000.png");
		}
		return texture2D;
	}
}
