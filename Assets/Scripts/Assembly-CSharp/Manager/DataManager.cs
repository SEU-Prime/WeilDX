using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using AMDaemon;
using AMDaemon.Allnet;
using MAI2.Util;
using MAI2System;
using Manager.MaiStudio;
using Manager.MaiStudio.Serialize;
using Manager.UserDatas;
using Net.VO.Mai2;
using UnityEngine;
using Util;

namespace Manager
{
	public class DataManager : Singleton<DataManager>
	{
		private const string _dataDirSearchName = "A???";

		private const string _dataDirSearchNameIsL = "A???";

		private bool _isSuccessSetupConfig;

		private Manager.MaiStudio.Config _config = new Manager.MaiStudio.Config();

		private List<Thread> _threads;

		private int _threaEndCount;

		private int _errorCount;

		private List<string> _targetDirs = new List<string>();

		private static string _defaultPath;

		private static string _optionPath;

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaData> _charas = CreateDummyTable<Manager.MaiStudio.CharaData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaAwakeData> _charaAwakes = CreateDummyTable<Manager.MaiStudio.CharaAwakeData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaGenreData> _charaGenres = CreateDummyTable<Manager.MaiStudio.CharaGenreData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.EventData> _events = CreateDummyTable<Manager.MaiStudio.EventData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicData> _musics = CreateDummyTable<Manager.MaiStudio.MusicData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGenreData> _musicGenres = CreateDummyTable<Manager.MaiStudio.MusicGenreData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGroupData> _musicGroups = CreateDummyTable<Manager.MaiStudio.MusicGroupData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicVersionData> _musicVersions = CreateDummyTable<Manager.MaiStudio.MusicVersionData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicNameSortData> _musicNameSorts = CreateDummyTable<Manager.MaiStudio.MusicNameSortData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicClearRankData> _musicClearRanks = CreateDummyTable<Manager.MaiStudio.MusicClearRankData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicDifficultyData> _musicDifficultys = CreateDummyTable<Manager.MaiStudio.MusicDifficultyData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicLevelData> _musicLevels = CreateDummyTable<Manager.MaiStudio.MusicLevelData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.OldMusicScoreData> _oldMusicScores = CreateDummyTable<Manager.MaiStudio.OldMusicScoreData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ScoreRankingData> _tournamentMusics = CreateDummyTable<Manager.MaiStudio.ScoreRankingData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseData> _courses = CreateDummyTable<Manager.MaiStudio.CourseData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseModeData> _courseModes = CreateDummyTable<Manager.MaiStudio.CourseModeData>();

		private GameRanking[] _musicOffRanking;

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.LoginBonusData> _loginBonuses = CreateDummyTable<Manager.MaiStudio.LoginBonusData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapData> _maps = CreateDummyTable<Manager.MaiStudio.MapData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapColorData> _mapColors = CreateDummyTable<Manager.MaiStudio.MapColorData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTreasureData> _mapTreasures = CreateDummyTable<Manager.MaiStudio.MapTreasureData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapBonusMusicData> _mapBonusMusics = CreateDummyTable<Manager.MaiStudio.MapBonusMusicData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapOtomodachiData> _mapOtomodachis = CreateDummyTable<Manager.MaiStudio.MapOtomodachiData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapSilhouetteData> _mapSilhouettes = CreateDummyTable<Manager.MaiStudio.MapSilhouetteData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTitleData> _mapTitles = CreateDummyTable<Manager.MaiStudio.MapTitleData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ItemMusicData> _itemMusics = CreateDummyTable<Manager.MaiStudio.ItemMusicData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.IconData> _icons = CreateDummyTable<Manager.MaiStudio.IconData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PlateData> _plates = CreateDummyTable<Manager.MaiStudio.PlateData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TitleData> _titles = CreateDummyTable<Manager.MaiStudio.TitleData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerData> _partners = CreateDummyTable<Manager.MaiStudio.PartnerData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FrameData> _frames = CreateDummyTable<Manager.MaiStudio.FrameData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TicketData> _tickets = CreateDummyTable<Manager.MaiStudio.TicketData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionTypeData> _collectionTypes = CreateDummyTable<Manager.MaiStudio.CollectionTypeData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionGenreData> _collectionGenres = CreateDummyTable<Manager.MaiStudio.CollectionGenreData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PhotoFrameData> _photoFrames = CreateDummyTable<Manager.MaiStudio.PhotoFrameData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.InformationData> _infomations = CreateDummyTable<Manager.MaiStudio.InformationData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeData> _udemaes = CreateDummyTable<Manager.MaiStudio.UdemaeData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ClassData> _classes = CreateDummyTable<Manager.MaiStudio.ClassData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeBossData> _udemaeBosses = CreateDummyTable<Manager.MaiStudio.UdemaeBossData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonEventData> _udemaeSeasonEvents = CreateDummyTable<Manager.MaiStudio.UdemaeSeasonEventData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonRewardData> _udemaeSeasonRewards = CreateDummyTable<Manager.MaiStudio.UdemaeSeasonRewardData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardData> _cards = CreateDummyTable<Manager.MaiStudio.CardData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardCharaData> _cardCharas = CreateDummyTable<Manager.MaiStudio.CardCharaData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardTypeData> _cardTypes = CreateDummyTable<Manager.MaiStudio.CardTypeData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.HolidayData> _weekdayBonuses = CreateDummyTable<Manager.MaiStudio.HolidayData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerClosenessData> _partnerCloseness = CreateDummyTable<Manager.MaiStudio.PartnerClosenessData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemCategoryData> _shopItemCategories = CreateDummyTable<Manager.MaiStudio.ShopItemCategoryData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemData> _shopItems = CreateDummyTable<Manager.MaiStudio.ShopItemData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ChallengeData> _challenges = CreateDummyTable<Manager.MaiStudio.ChallengeData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MissionData> _missions = CreateDummyTable<Manager.MaiStudio.MissionData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MissionMusicConditionData> _missionMusicConditions = CreateDummyTable<Manager.MaiStudio.MissionMusicConditionData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateData> _kareidxScopeGates = CreateDummyTable<Manager.MaiStudio.KaleidxScopeGateData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeKeyData> _kareidxScopeKeys = CreateDummyTable<Manager.MaiStudio.KaleidxScopeKeyData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeMusicGroupData> _kareidxScopeMusicGroups = CreateDummyTable<Manager.MaiStudio.KaleidxScopeMusicGroupData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGatePhaseData> _kareidxScopeGatePhases = CreateDummyTable<Manager.MaiStudio.KaleidxScopeGatePhaseData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateExLifePhaseData> _kareidxScopeGateExLifePhases = CreateDummyTable<Manager.MaiStudio.KaleidxScopeGateExLifePhaseData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeCourseData> _kareidxScopeCourses = CreateDummyTable<Manager.MaiStudio.KaleidxScopeCourseData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointEventData> _circlePointEvents = CreateDummyTable<Manager.MaiStudio.CirclePointEventData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointRewardData> _circlePointRewards = CreateDummyTable<Manager.MaiStudio.CirclePointRewardData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaData> _festas = CreateDummyTable<Manager.MaiStudio.FestaData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaSideData> _festaSides = CreateDummyTable<Manager.MaiStudio.FestaSideData>();

		private Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaRankingRewardData> _festaRankingRewards = CreateDummyTable<Manager.MaiStudio.FestaRankingRewardData>();

		private const int InvalidId = -1;

		public void SetDirs(string dataPath, string optionPath)
		{
			_defaultPath = dataPath;
			_optionPath = optionPath;
		}

		public void SetupConfig()
		{
			Manager.MaiStudio.RomConfig romConfig = null;
			Manager.MaiStudio.DataConfig dataConfig = null;
			Manager.MaiStudio.SupportConfig support = null;
			if (Deserialize<Manager.MaiStudio.Serialize.RomConfig>(_defaultPath + "/RomConfig.xml", out var dsr))
			{
				romConfig = (Manager.MaiStudio.RomConfig)dsr;
			}
			if (romConfig != null)
			{
				List<string> list = new List<string>();
				list.Add("DataConfig.xml");
				List<string> filePaths = new List<string>();
				GetFilePaths(_defaultPath, _optionPath, list, ref filePaths);
				foreach (string item in filePaths)
				{
					if (Deserialize<Manager.MaiStudio.Serialize.DataConfig>(item, out var dsr2))
					{
						if (dataConfig == null)
						{
							dataConfig = (Manager.MaiStudio.DataConfig)dsr2;
						}
						else if (dsr2.version.GetCode() >= dataConfig.version.GetCode())
						{
							dataConfig = (Manager.MaiStudio.DataConfig)dsr2;
						}
					}
				}
			}
			_config = new Manager.MaiStudio.Config(romConfig, dataConfig, support);
			_isSuccessSetupConfig = false;
			if (romConfig != null && dataConfig != null)
			{
				_isSuccessSetupConfig = true;
			}
		}

		public bool IsSuccessSetupConfig()
		{
			return _isSuccessSetupConfig;
		}

		public Manager.MaiStudio.Config GetConfig()
		{
			return _config;
		}

		public void Load()
		{
			if (_threads != null)
			{
				return;
			}
			_errorCount = 0;
			_threaEndCount = 0;
			if (!GetDirs(_defaultPath, _optionPath, ref _targetDirs))
			{
				return;
			}
			try
			{
				_threads = new List<Thread>();
				AddLoadTask();
				foreach (Thread thread in _threads)
				{
					thread.Start();
				}
			}
			catch
			{
				Interlocked.Increment(ref _errorCount);
			}
		}

		public bool IsLoaded()
		{
			bool result = false;
			if (_threads != null && _threaEndCount >= _threads.Count)
			{
				result = true;
			}
			return result;
		}

		public float GetLoadedTaskPer()
		{
			if (_threads != null)
			{
				return (float)_threaEndCount / (float)_threads.Count;
			}
			return 1f;
		}

		public bool IsError()
		{
			bool result = false;
			if (_errorCount > 0)
			{
				result = true;
			}
			return result;
		}

		public void GetFilePaths(string streamingAssetsDir, string optDir, List<string> targets, ref List<string> filePaths)
		{
			filePaths.Clear();
			List<string> dirs = new List<string>();
			if (!GetDirs(streamingAssetsDir, optDir, ref dirs))
			{
				return;
			}
			foreach (string item in dirs)
			{
				foreach (string target in targets)
				{
					string text = item + "/" + target;
					if (File.Exists(text))
					{
						filePaths.Add(text);
					}
				}
			}
		}

		public bool GetDirs(string streamingAssetsDir, string optDir, ref List<string> dirs)
		{
			bool flag = false;
			dirs.Clear();
			try
			{
				if (Directory.Exists(streamingAssetsDir))
				{
					string[] directories = Directory.GetDirectories(streamingAssetsDir, "A???", SearchOption.TopDirectoryOnly);
					if (directories != null)
					{
						string[] array = directories;
						for (int i = 0; i < array.Length; i++)
						{
							string text = array[i].Replace("\\", "/");
							if (IsTargetDirName(text))
							{
								dirs.Add(text);
							}
						}
						dirs.Sort();
					}
				}
				if (Directory.Exists(optDir))
				{
					string[] directories2 = Directory.GetDirectories(optDir, "A???", SearchOption.TopDirectoryOnly);
					if (directories2 != null)
					{
						List<string> list = new List<string>();
						string[] array = directories2;
						for (int i = 0; i < array.Length; i++)
						{
							string text2 = array[i].Replace("\\", "/");
							if (IsTargetDirName(text2, isOpt: true))
							{
								list.Add(text2);
							}
						}
						list.Sort();
						dirs.AddRange(list);
					}
				}
				flag = true;
			}
			catch
			{
				flag = false;
			}
			if (dirs.Count == 0)
			{
				flag = false;
			}
			return flag;
		}

		private bool IsTargetDirName(string path, bool isOpt = false)
		{
			bool result = false;
			if (Directory.Exists(path))
			{
				string fileName = System.IO.Path.GetFileName(path);
				string text = "";
				text = (Singleton<SpecialRomManager>.Instance.isTournamentRom ? "A???" : (isOpt ? "A???" : "A???"));
				if (fileName.Length >= 2 && text.Length == fileName.Length && text[0] == fileName[0] && int.TryParse(fileName.Substring(1), out var _))
				{
					result = true;
				}
			}
			return result;
		}

		private bool LoadSort(ReadOnlyCollection<string> dirs, string subDir, string fileName, ref Manager.MaiStudio.Serialize.SerializeSortData sortData)
		{
			bool flag = false;
			try
			{
				foreach (string dir in dirs)
				{
					string path = dir + "/" + subDir + "/";
					if (!Directory.Exists(path))
					{
						continue;
					}
					string[] files = Directory.GetFiles(path, fileName, SearchOption.TopDirectoryOnly);
					for (int i = 0; i < files.Length; i++)
					{
						if (Deserialize<Manager.MaiStudio.Serialize.SerializeSortData>(files[i], out var dsr))
						{
							sortData = dsr;
						}
						else
						{
							flag = true;
						}
					}
				}
			}
			catch
			{
				flag = true;
			}
			if (flag)
			{
				Interlocked.Increment(ref _errorCount);
				return false;
			}
			return true;
		}

		private bool LoadData<T>(ReadOnlyCollection<string> dirs, string subDir, string fileName, ref SortedDictionary<int, T> outSerializes) where T : SerializeBase, ISerialize, new()
		{
			bool flag = false;
			try
			{
				foreach (string dir in dirs)
				{
					string path = dir + "/" + subDir + "/";
					if (!Directory.Exists(path))
					{
						continue;
					}
					string[] files = Directory.GetFiles(path, fileName, SearchOption.AllDirectories);
					foreach (string text in files)
					{
						if (Deserialize<T>(text, out var dsr))
						{
							string directoryName = System.IO.Path.GetDirectoryName(text);
							directoryName += "/";
							dsr.AddPath(directoryName.Replace("\\", "/"));
							outSerializes[dsr.GetID()] = dsr;
						}
						else
						{
							flag = true;
						}
					}
				}
				List<int> list = new List<int>();
				foreach (KeyValuePair<int, T> outSerialize in outSerializes)
				{
					if (outSerialize.Value.IsDisable())
					{
						list.Add(outSerialize.Key);
					}
				}
				foreach (int item in list)
				{
					outSerializes.Remove(item);
				}
			}
			catch
			{
				flag = true;
			}
			if (flag)
			{
				Interlocked.Increment(ref _errorCount);
				return false;
			}
			return true;
		}

		private void SetPriority<T>(Manager.MaiStudio.Serialize.SerializeSortData sort, ref SortedDictionary<int, T> list) where T : ISerialize
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int num = 0;
			foreach (Manager.MaiStudio.Serialize.StringID sort2 in sort.SortList)
			{
				Manager.MaiStudio.StringID stringID = (Manager.MaiStudio.StringID)sort2;
				dictionary[stringID.id] = num;
				num++;
			}
			foreach (KeyValuePair<int, T> item in list)
			{
				int priority = 0;
				if (dictionary.ContainsKey(item.Key))
				{
					priority = dictionary[item.Key];
				}
				item.Value.SetPriority(priority);
			}
		}

		private static bool Deserialize<T>(string filePath, out T dsr) where T : new()
		{
			bool flag = false;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.PreserveWhitespace = true;
				xmlDocument.Load(filePath);
				if (xmlDocument.DocumentElement == null)
				{
					throw new Exception("doc.DocumentElement == null");
				}
				XmlNodeReader xmlReader = new XmlNodeReader(xmlDocument.DocumentElement);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				dsr = (T)xmlSerializer.Deserialize(xmlReader);
				return true;
			}
			catch (Exception)
			{
				dsr = new T();
				return false;
			}
		}

		private static Safe.ReadonlySortedDictionary<int, T> CreateDummyTable<T>()
		{
			return new Safe.ReadonlySortedDictionary<int, T>(new SortedDictionary<int, T>());
		}

		public void Terminate()
		{
			if (_threads == null)
			{
				return;
			}
			foreach (Thread thread in _threads)
			{
				if (thread.IsAlive)
				{
					thread.Abort();
				}
			}
		}

		public void NoteCreateLoad(int musicID, int difficultyID)
		{
			GameManager.StreamingAssetsPath = PlatformPaths.StreamingAssets;
			GetDirs(PlatformPaths.StreamingAssets, AppImage.OptionMountRootPath, ref _targetDirs);
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadMusicGenre(dirs, ref _musicGenres);
			LoadMusicSingle(dirs, ref _musics, musicID);
			LoadUdemae(dirs, ref _udemaes);
			LoadMusicClearRank(dirs, ref _musicClearRanks);
			_threads = new List<Thread>();
		}

		public void LoadMovieCheckData()
		{
			GameManager.StreamingAssetsPath = PlatformPaths.StreamingAssets;
			GetDirs(PlatformPaths.StreamingAssets, AppImage.OptionMountRootPath, ref _targetDirs);
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadMusicGenre(dirs, ref _musicGenres);
			LoadMusicSingle(dirs, ref _musics);
			_threads = new List<Thread>();
		}

		private void AddLoadTask()
		{
			_threads.Add(new Thread(LoadMusic));
			_threads.Add(new Thread(LoadMusicBase));
			_threads.Add(new Thread(LoadTaskChara));
			_threads.Add(new Thread(LoadTaskMap));
			_threads.Add(new Thread(LoadItem));
			_threads.Add(new Thread(LoadItemIcon));
			_threads.Add(new Thread(LoadItemPlate));
			_threads.Add(new Thread(LoadItemFrame));
			_threads.Add(new Thread(LoadItemTicket));
			_threads.Add(new Thread(LoadItemTitle));
			_threads.Add(new Thread(LoadEtc));
			_threads.Add(new Thread(LoadCards));
			_threads.Add(new Thread(LoadItemMission));
			_threads.Add(new Thread(LoadShopItem));
			_threads.Add(new Thread(LoadKaleidxScope));
			_threads.Add(new Thread(LoadCircle));
			_threads.Add(new Thread(LoadFesta));
		}

		private void LoadTaskChara()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadCharaGenre(dirs, ref _charaGenres);
			LoadChara(dirs, ref _charas);
			LoadCharaAwake(dirs, ref _charaAwakes);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadTaskMap()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadMaps(dirs, ref _maps);
			LoadMapColors(dirs, ref _mapColors);
			LoadMapTresures(dirs, ref _mapTreasures);
			LoadMapBonusMusics(dirs, ref _mapBonusMusics);
			LoadMapOtomodachis(dirs, ref _mapOtomodachis);
			LoadMapSilouettes(dirs, ref _mapSilhouettes);
			LoadMapTitles(dirs, ref _mapTitles);
			LoadMapChallenges(dirs, ref _challenges);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadMusic()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadMusicGenre(dirs, ref _musicGenres);
			LoadMusicVersion(dirs, ref _musicVersions);
			LoadMusicNameSort(dirs, ref _musicNameSorts);
			LoadMusicDifficulty(dirs, ref _musicDifficultys);
			LoadMusicClearRank(dirs, ref _musicClearRanks);
			LoadMusicLevel(dirs, ref _musicLevels);
			LoadScoreRanking(dirs, ref _tournamentMusics);
			LoadOfflineMusicRanking(dirs, ref _musicOffRanking);
			LoadMusicGroup(dirs, ref _musicGroups);
			LoadCourse(dirs, ref _courses);
			LoadCourseMode(dirs, ref _courseModes);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadMusicBase()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadMusic(dirs, ref _musics);
			Interlocked.Increment(ref _threaEndCount);
		}

		public void LoadDLMusicScore()
		{
			SetDLMusicScore();
		}

		private void SetDLMusicScore()
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.MusicData> music in _musics)
			{
				if (music.Value.lockType != MusicLockType.Challenge && music.Value.lockType != MusicLockType.Transmission && music.Value.lockType != MusicLockType.KaleidScope && music.Value.lockType != MusicLockType.NextGenTrans)
				{
					continue;
				}
				bool flag = music.Value.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
				for (int i = 0; i < 6; i++)
				{
					Manager.MaiStudio.Notes notes = music.Value.notesData[i];
					if (notes == null || !notes.isEnable)
					{
						continue;
					}
					string path = notes.file.path;
					ScoreType scoreType = ScoreType.Solo;
					if (flag)
					{
						if (!File.Exists(path.Replace(".ma2", "_L.ma2")))
						{
							scoreType = ScoreType.L;
							MusicScore musicScore = new MusicScore();
							musicScore.Initialize(music.Value.GetID(), i, scoreType, music.Value.eventName.id, "");
							Singleton<DLMusicScoreManager>.Instance.SetMusicScore(musicScore);
						}
						if (!File.Exists(path.Replace(".ma2", "_R.ma2")))
						{
							scoreType = ScoreType.R;
							MusicScore musicScore2 = new MusicScore();
							musicScore2.Initialize(music.Value.GetID(), i, scoreType, music.Value.eventName.id, "");
							Singleton<DLMusicScoreManager>.Instance.SetMusicScore(musicScore2);
						}
					}
					else if (!File.Exists(path))
					{
						scoreType = ScoreType.Solo;
						MusicScore musicScore3 = new MusicScore();
						musicScore3.Initialize(music.Value.GetID(), i, scoreType, music.Value.eventName.id, "");
						Singleton<DLMusicScoreManager>.Instance.SetMusicScore(musicScore3);
					}
				}
			}
		}

		private void LoadEtc()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadEvent(dirs, ref _events);
			LoadLoginBonus(dirs, ref _loginBonuses);
			LoadPhotoFrame(dirs, ref _photoFrames);
			LoadInformation(dirs, ref _infomations);
			LoadUdemae(dirs, ref _udemaes);
			LoadClass(dirs, ref _classes);
			LoadUdemaeBoss(dirs, ref _udemaeBosses);
			LoadUdemaeSeasonEvent(dirs, ref _udemaeSeasonEvents);
			LoadUdemaeSeasonReward(dirs, ref _udemaeSeasonRewards);
			LoadHoliday(dirs, ref _weekdayBonuses);
			LoadPartnerCloseness(dirs, ref _partnerCloseness);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadCards()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadCard(dirs, ref _cards);
			LoadCardChara(dirs, ref _cardCharas);
			LoadCardType(dirs, ref _cardTypes);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadItem()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadCollectionGenre(dirs, ref _collectionGenres);
			LoadCollectionType(dirs, ref _collectionTypes);
			LoadItemMusic(dirs, ref _itemMusics);
			LoadPartner(dirs, ref _partners);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadItemIcon()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadIcon(dirs, ref _icons);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadItemPlate()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadPlate(dirs, ref _plates);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadItemFrame()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadFrame(dirs, ref _frames);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadItemTicket()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadTicket(dirs, ref _tickets);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadItemTitle()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadTitle(dirs, ref _titles);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadItemMission()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadMission(dirs, ref _missions);
			LoadMissionMusicCondition(dirs, ref _missionMusicConditions);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadShopItem()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadShopCategory(dirs, ref _shopItemCategories);
			LoadShopItem(dirs, ref _shopItems);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadKaleidxScope()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadKaleidxScopeGate(dirs, ref _kareidxScopeGates);
			LoadKaleidxScopeKey(dirs, ref _kareidxScopeKeys);
			LoadKaleidxScopeMusicGroup(dirs, ref _kareidxScopeMusicGroups);
			LoadKaleidxScopeGatePhase(dirs, ref _kareidxScopeGatePhases);
			LoadKaleidxScopeGateExLifePhase(dirs, ref _kareidxScopeGateExLifePhases);
			LoadKaleidxScopeCourse(dirs, ref _kareidxScopeCourses);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadCircle()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadCirclePointEvent(dirs, ref _circlePointEvents);
			LoadCirclePointReward(dirs, ref _circlePointRewards);
			Interlocked.Increment(ref _threaEndCount);
		}

		private void LoadFesta()
		{
			ReadOnlyCollection<string> dirs = _targetDirs.AsReadOnly();
			LoadFesta(dirs, ref _festas);
			LoadFestaSide(dirs, ref _festaSides);
			LoadFestaRankingReward(dirs, ref _festaRankingRewards);
			Interlocked.Increment(ref _threaEndCount);
		}

		public Manager.MaiStudio.CharaData GetChara(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaData> charas = GetCharas();
			if (charas.ContainsKey(id))
			{
				return charas[id];
			}
			return new Manager.MaiStudio.CharaData();
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaData> GetCharas()
		{
			if (IsLoaded())
			{
				return _charas;
			}
			return CreateDummyTable<Manager.MaiStudio.CharaData>();
		}

		private void LoadChara(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaData> charas)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "chara", "CharaSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.CharaData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CharaData>();
			LoadData(dirs, "chara", "Chara.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CharaData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CharaData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CharaData> item in outSerializes)
			{
				item.Value.imageFile = "Chara/UI_Chara_" + $"{item.Value.name.id:D6}" + ".png";
				item.Value.thumbnailName = "Chara/UI_Chara_" + $"{item.Value.name.id:D6}" + "_S.png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.CharaData)item.Value;
			}
			charas = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaData>(sortedDictionary);
		}

		public Manager.MaiStudio.CharaAwakeData GetCharaAwake(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaAwakeData> charaAwakes = GetCharaAwakes();
			if (charaAwakes.ContainsKey(id))
			{
				return charaAwakes[id];
			}
			return new Manager.MaiStudio.CharaAwakeData();
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaAwakeData> GetCharaAwakes()
		{
			if (IsLoaded())
			{
				return _charaAwakes;
			}
			return CreateDummyTable<Manager.MaiStudio.CharaAwakeData>();
		}

		private void LoadCharaAwake(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaAwakeData> charaAwakes)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CharaAwakeData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CharaAwakeData>();
			LoadData(dirs, "charaAwake", "CharaAwake.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CharaAwakeData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CharaAwakeData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CharaAwakeData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.CharaAwakeData)item.Value;
			}
			charaAwakes = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaAwakeData>(sortedDictionary);
		}

		public Manager.MaiStudio.CharaGenreData GetCharaGenre(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaGenreData> charaGenres = GetCharaGenres();
			if (charaGenres.ContainsKey(id))
			{
				return charaGenres[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaGenreData> GetCharaGenres()
		{
			if (IsLoaded())
			{
				return _charaGenres;
			}
			return CreateDummyTable<Manager.MaiStudio.CharaGenreData>();
		}

		private void LoadCharaGenre(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaGenreData> genre)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "charaGenre", "CharaGenreSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.CharaGenreData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CharaGenreData>();
			LoadData(dirs, "charaGenre", "CharaGenre.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CharaGenreData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CharaGenreData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CharaGenreData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.CharaGenreData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CharaGenreData>(sortedDictionary);
		}

		public Manager.MaiStudio.MusicGenreData GetMusicGenre(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGenreData> musicGenres = GetMusicGenres();
			if (musicGenres.ContainsKey(id))
			{
				return musicGenres[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGenreData> GetMusicGenres()
		{
			if (IsLoaded())
			{
				return _musicGenres;
			}
			return CreateDummyTable<Manager.MaiStudio.MusicGenreData>();
		}

		private void LoadMusicGenre(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGenreData> genre)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicGenreData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicGenreData>();
			LoadData(dirs, "musicGenre", "MusicGenre.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicGenreData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicGenreData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicGenreData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicGenreData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGenreData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGroupData> GetMusicGroups()
		{
			if (IsLoaded())
			{
				return _musicGroups;
			}
			return CreateDummyTable<Manager.MaiStudio.MusicGroupData>();
		}

		private void LoadMusicGroup(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGroupData> group)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicGroupData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicGroupData>();
			LoadData(dirs, "musicGroup", "MusicGroup.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicGroupData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicGroupData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicGroupData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicGroupData)item.Value;
			}
			group = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicGroupData>(sortedDictionary);
		}

		public Manager.MaiStudio.MusicDifficultyData GetMusicDifficulty(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicDifficultyData> musicDifficultys = GetMusicDifficultys();
			if (musicDifficultys.ContainsKey(id))
			{
				return musicDifficultys[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicDifficultyData> GetMusicDifficultys()
		{
			if (IsLoaded())
			{
				return _musicDifficultys;
			}
			return CreateDummyTable<Manager.MaiStudio.MusicDifficultyData>();
		}

		private void LoadMusicDifficulty(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicDifficultyData> genre)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicDifficultyData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicDifficultyData>();
			LoadData(dirs, "musicDifficulty", "MusicDifficulty.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicDifficultyData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicDifficultyData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicDifficultyData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicDifficultyData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicDifficultyData>(sortedDictionary);
		}

		public Manager.MaiStudio.MusicClearRankData GetMusicClearRank(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicClearRankData> musicClearRanks = GetMusicClearRanks();
			if (musicClearRanks.ContainsKey(id))
			{
				return musicClearRanks[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicClearRankData> GetMusicClearRanks()
		{
			if (IsLoaded())
			{
				return _musicClearRanks;
			}
			return CreateDummyTable<Manager.MaiStudio.MusicClearRankData>();
		}

		private void LoadMusicClearRank(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicClearRankData> genre)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicClearRankData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicClearRankData>();
			LoadData(dirs, "musicClearRank", "MusicClearRank.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicClearRankData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicClearRankData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicClearRankData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicClearRankData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicClearRankData>(sortedDictionary);
		}

		public Manager.MaiStudio.MusicLevelData GetMusicLevel(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicLevelData> musicLevels = GetMusicLevels();
			if (musicLevels.ContainsKey(id))
			{
				return musicLevels[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicLevelData> GetMusicLevels()
		{
			if (IsLoaded())
			{
				return _musicLevels;
			}
			return CreateDummyTable<Manager.MaiStudio.MusicLevelData>();
		}

		private void LoadMusicLevel(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicLevelData> genre)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicLevelData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicLevelData>();
			LoadData(dirs, "musicLevel", "MusicLevel.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicLevelData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicLevelData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicLevelData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicLevelData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicLevelData>(sortedDictionary);
		}

		public Manager.MaiStudio.ScoreRankingData GetScoreRanking(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ScoreRankingData> scoreRankings = GetScoreRankings();
			if (scoreRankings.ContainsKey(id))
			{
				return scoreRankings[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ScoreRankingData> GetScoreRankings()
		{
			if (IsLoaded())
			{
				return _tournamentMusics;
			}
			return CreateDummyTable<Manager.MaiStudio.ScoreRankingData>();
		}

		private void LoadScoreRanking(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ScoreRankingData> genre)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.ScoreRankingData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.ScoreRankingData>();
			LoadData(dirs, "ScoreRanking", "ScoreRanking.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.ScoreRankingData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.ScoreRankingData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.ScoreRankingData> item in outSerializes)
			{
				item.Value.FileName = "ScoreRanking/" + item.Value.FileName + ".png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.ScoreRankingData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ScoreRankingData>(sortedDictionary);
		}

		public Manager.MaiStudio.MusicNameSortData GetMusicNameSort(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicNameSortData> musicNameSorts = GetMusicNameSorts();
			if (musicNameSorts.ContainsKey(id))
			{
				return musicNameSorts[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicNameSortData> GetMusicNameSorts()
		{
			if (IsLoaded())
			{
				return _musicNameSorts;
			}
			return CreateDummyTable<Manager.MaiStudio.MusicNameSortData>();
		}

		private void LoadMusicNameSort(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicNameSortData> genre)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicNameSortData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicNameSortData>();
			LoadData(dirs, "musicNameSort", "MusicNameSort.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicNameSortData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicNameSortData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicNameSortData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicNameSortData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicNameSortData>(sortedDictionary);
		}

		public Manager.MaiStudio.MusicVersionData GetMusicVersion(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicVersionData> musicVersions = GetMusicVersions();
			if (musicVersions.ContainsKey(id))
			{
				return musicVersions[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicVersionData> GetMusicVersions()
		{
			if (IsLoaded())
			{
				return _musicVersions;
			}
			return CreateDummyTable<Manager.MaiStudio.MusicVersionData>();
		}

		private void LoadMusicVersion(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicVersionData> genre)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicVersionData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicVersionData>();
			LoadData(dirs, "musicVersion", "MusicVersion.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicVersionData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicVersionData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicVersionData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicVersionData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicVersionData>(sortedDictionary);
		}

		public Manager.MaiStudio.MusicData GetMusic(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicData> musics = GetMusics();
			if (musics.ContainsKey(id))
			{
				return musics[id];
			}
			return null;
		}

		public Manager.MaiStudio.MusicData GetOtherMusic(int id)
		{
			try
			{
				int key = -1;
				if (id < 10000)
				{
					key = id + 10000;
				}
				else if (10000 < id && id < 20000)
				{
					key = id - 10000;
				}
				return GetMusics()[key];
			}
			catch
			{
				return null;
			}
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicData> GetMusics()
		{
			if (IsLoaded())
			{
				return _musics;
			}
			return CreateDummyTable<Manager.MaiStudio.MusicData>();
		}

		private void LoadMusic(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicData> musics, int id = -1)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "music", "MusicSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicData>();
			LoadDataCustom(dirs, "music", "Music.xml", ref outSerializes, id);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicData>();
			new NotesReader();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicData> item in outSerializes)
			{
				int num = item.Value.name.id;
				if (num >= 10000 && num < 20000)
				{
					num %= 10000;
				}
				else if (num >= 100000)
				{
					num %= 10000;
				}
				item.Value.jacketFile = "Jacket/UI_Jacket_" + $"{num:D6}" + ".png";
				item.Value.thumbnailName = "Jacket_S/UI_Jacket_" + $"{num:D6}" + "_s.png";
				if (item.Value.rightsInfoName.id != 0 && item.Value.rightsInfoName.id != -1)
				{
					item.Value.rightFile = "Rights/UI_Rights_" + $"{item.Value.rightsInfoName.id:D6}" + ".png";
				}
				else
				{
					item.Value.rightFile = string.Empty;
				}
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicData)item.Value;
			}
			musics = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicData>(sortedDictionary);
		}

		private void LoadMusicSingle(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicData> musics, int id = -1)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "music", "MusicSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.MusicData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MusicData>();
			LoadDataCustom(dirs, "music", "Music.xml", ref outSerializes, id);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MusicData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MusicData>();
			new NotesReader();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MusicData> item in outSerializes)
			{
				int num = item.Value.name.id;
				if (num >= 10000 && num < 20000)
				{
					num %= 10000;
				}
				item.Value.jacketFile = "Jacket/UI_Jacket_" + $"{num:D6}" + ".png";
				item.Value.thumbnailName = "Jacket_S/UI_Jacket_" + $"{num:D6}" + "_s.png";
				if (item.Value.rightsInfoName.id != 0 && item.Value.rightsInfoName.id != -1)
				{
					item.Value.rightFile = "Rights/UI_Rights_" + $"{item.Value.rightsInfoName.id:D6}" + ".png";
				}
				else
				{
					item.Value.rightFile = string.Empty;
				}
				sortedDictionary[item.Key] = (Manager.MaiStudio.MusicData)item.Value;
			}
			musics = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicData>(sortedDictionary);
		}

		public GameRanking GetMusicOffRanking(int id)
		{
			GameRanking[] musicOffRankings = GetMusicOffRankings();
			if (Array.Exists(musicOffRankings, (GameRanking s) => s.id == id))
			{
				return musicOffRankings[id];
			}
			return default(GameRanking);
		}

		public GameRanking[] GetMusicOffRankings()
		{
			if (IsLoaded())
			{
				return _musicOffRanking;
			}
			return new GameRanking[0];
		}

		private void LoadOfflineMusicRanking(ReadOnlyCollection<string> dirs, ref GameRanking[] offranking)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "music", "MusicRanking.xml", ref sortData);
			_musicOffRanking = new GameRanking[sortData.SortList.Count];
			for (int i = 0; i < sortData.SortList.Count; i++)
			{
				_musicOffRanking[i] = new GameRanking
				{
					id = sortData.SortList[i].id
				};
			}
		}

		public Manager.MaiStudio.CourseData GetCourse(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseData> courses = GetCourses();
			if (courses.ContainsKey(id))
			{
				return courses[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseData> GetCourses()
		{
			if (IsLoaded())
			{
				return _courses;
			}
			return CreateDummyTable<Manager.MaiStudio.CourseData>();
		}

		private void LoadCourse(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseData> courses, int id = -1)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CourseData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CourseData>();
			LoadDataCustom(dirs, "course", "Course.xml", ref outSerializes, id);
			SortedDictionary<int, Manager.MaiStudio.CourseData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CourseData>();
			new NotesReader();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CourseData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.CourseData)item.Value;
			}
			courses = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseData>(sortedDictionary);
		}

		public Manager.MaiStudio.CourseModeData GetCourseMode(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseModeData> courseModes = GetCourseModes();
			if (courseModes.ContainsKey(id))
			{
				return courseModes[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseModeData> GetCourseModes()
		{
			if (IsLoaded())
			{
				return _courseModes;
			}
			return CreateDummyTable<Manager.MaiStudio.CourseModeData>();
		}

		private void LoadCourseMode(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseModeData> courses, int id = -1)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CourseModeData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CourseModeData>();
			LoadDataCustom(dirs, "courseMode", "CourseMode.xml", ref outSerializes, id);
			SortedDictionary<int, Manager.MaiStudio.CourseModeData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CourseModeData>();
			new NotesReader();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CourseModeData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.CourseModeData)item.Value;
			}
			courses = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CourseModeData>(sortedDictionary);
		}

		public Manager.MaiStudio.EventData GetEvent(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.EventData> events = GetEvents();
			if (events.ContainsKey(id))
			{
				return events[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.EventData> GetEvents()
		{
			if (IsLoaded())
			{
				return _events;
			}
			return CreateDummyTable<Manager.MaiStudio.EventData>();
		}

		private void LoadEvent(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.EventData> events)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.EventData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.EventData>();
			LoadData(dirs, "event", "Event.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.EventData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.EventData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.EventData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.EventData)item.Value;
			}
			events = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.EventData>(sortedDictionary);
		}

		public Manager.MaiStudio.LoginBonusData GetLoginBonus(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.LoginBonusData> loginBonuses = GetLoginBonuses();
			if (loginBonuses.ContainsKey(id))
			{
				return loginBonuses[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.LoginBonusData> GetLoginBonuses()
		{
			if (IsLoaded())
			{
				return _loginBonuses;
			}
			return CreateDummyTable<Manager.MaiStudio.LoginBonusData>();
		}

		private void LoadLoginBonus(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.LoginBonusData> loginBonuses)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "loginBonus", "LoginBonusSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.LoginBonusData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.LoginBonusData>();
			LoadData(dirs, "loginBonus", "LoginBonus.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.LoginBonusData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.LoginBonusData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.LoginBonusData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.LoginBonusData)item.Value;
			}
			loginBonuses = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.LoginBonusData>(sortedDictionary);
		}

		public Manager.MaiStudio.ItemMusicData GetItemMusic(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ItemMusicData> itemMusics = GetItemMusics();
			if (itemMusics.ContainsKey(id))
			{
				return itemMusics[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ItemMusicData> GetItemMusics()
		{
			if (IsLoaded())
			{
				return _itemMusics;
			}
			return CreateDummyTable<Manager.MaiStudio.ItemMusicData>();
		}

		private void LoadItemMusic(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ItemMusicData> itemMusics)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.ItemMusicData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.ItemMusicData>();
			LoadData(dirs, "itemMusic", "ItemMusic.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.ItemMusicData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.ItemMusicData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.ItemMusicData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.ItemMusicData)item.Value;
			}
			itemMusics = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ItemMusicData>(sortedDictionary);
		}

		public Manager.MaiStudio.IconData GetIcon(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.IconData> icons = GetIcons();
			if (icons.ContainsKey(id))
			{
				return icons[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.IconData> GetIcons()
		{
			if (IsLoaded())
			{
				return _icons;
			}
			return CreateDummyTable<Manager.MaiStudio.IconData>();
		}

		private void LoadIcon(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.IconData> icons)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "icon", "IconSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.IconData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.IconData>();
			LoadData(dirs, "icon", "Icon.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.IconData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.IconData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.IconData> item in outSerializes)
			{
				item.Value.fileName = "Icon/UI_Icon_" + $"{item.Value.name.id:D6}" + ".png";
				item.Value.thumbnailName = "Icon/UI_Icon_" + $"{item.Value.name.id:D6}" + ".png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.IconData)item.Value;
			}
			icons = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.IconData>(sortedDictionary);
		}

		public Manager.MaiStudio.PlateData GetPlate(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PlateData> plates = GetPlates();
			if (plates.ContainsKey(id))
			{
				return plates[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PlateData> GetPlates()
		{
			if (IsLoaded())
			{
				return _plates;
			}
			return CreateDummyTable<Manager.MaiStudio.PlateData>();
		}

		private void LoadPlate(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PlateData> plates)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "plate", "PlateSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.PlateData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.PlateData>();
			LoadData(dirs, "plate", "Plate.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.PlateData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.PlateData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.PlateData> item in outSerializes)
			{
				item.Value.fileName = "NamePlate/UI_Plate_" + $"{item.Value.name.id:D6}" + ".png";
				item.Value.thumbnailName = "NamePlate/UI_Plate_" + $"{item.Value.name.id:D6}" + ".png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.PlateData)item.Value;
			}
			plates = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PlateData>(sortedDictionary);
		}

		public Manager.MaiStudio.TitleData GetTitle(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TitleData> titles = GetTitles();
			if (titles.ContainsKey(id))
			{
				return titles[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TitleData> GetTitles()
		{
			if (IsLoaded())
			{
				return _titles;
			}
			return CreateDummyTable<Manager.MaiStudio.TitleData>();
		}

		private void LoadTitle(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TitleData> titles)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "title", "TitleSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.TitleData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.TitleData>();
			LoadData(dirs, "title", "Title.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.TitleData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.TitleData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.TitleData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.TitleData)item.Value;
			}
			titles = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TitleData>(sortedDictionary);
		}

		public Manager.MaiStudio.PartnerData GetPartner(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerData> partners = GetPartners();
			if (partners.ContainsKey(id))
			{
				return partners[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerData> GetPartners()
		{
			if (IsLoaded())
			{
				return _partners;
			}
			return CreateDummyTable<Manager.MaiStudio.PartnerData>();
		}

		private void LoadPartner(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerData> partners)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "partner", "PartnerSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.PartnerData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.PartnerData>();
			LoadData(dirs, "partner", "partner.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.PartnerData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.PartnerData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.PartnerData> item in outSerializes)
			{
				item.Value.fileName = "Partner/UI_Partner_" + $"{item.Value.name.id:D6}" + ".png";
				item.Value.thumbnailName = "Partner/UI_Partner_" + $"{item.Value.name.id:D6}" + ".png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.PartnerData)item.Value;
			}
			partners = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerData>(sortedDictionary);
		}

		public Manager.MaiStudio.FrameData GetFrame(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FrameData> frames = GetFrames();
			if (frames.ContainsKey(id))
			{
				return frames[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FrameData> GetFrames()
		{
			if (IsLoaded())
			{
				return _frames;
			}
			return CreateDummyTable<Manager.MaiStudio.FrameData>();
		}

		private void LoadFrame(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FrameData> frames)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "frame", "FrameSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.FrameData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.FrameData>();
			LoadData(dirs, "frame", "Frame.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.FrameData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.FrameData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.FrameData> item in outSerializes)
			{
				item.Value.fileName = "Frame/UI_Frame_" + $"{item.Value.name.id:D6}" + ".png";
				item.Value.maskName = "FrameMask/UI_FrameMask_" + $"{item.Value.name.id:D6}" + ".png";
				item.Value.patternName = "FramePattern/UI_FramePattern_" + $"{item.Value.name.id:D6}" + ".png";
				item.Value.thumbnailName = "Frame_S/UI_Frame_" + $"{item.Value.name.id:D6}" + "_S.png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.FrameData)item.Value;
			}
			frames = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FrameData>(sortedDictionary);
		}

		public Manager.MaiStudio.TicketData GetTicket(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TicketData> tickets = GetTickets();
			if (tickets.ContainsKey(id))
			{
				return tickets[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TicketData> GetTickets()
		{
			if (IsLoaded())
			{
				return _tickets;
			}
			return CreateDummyTable<Manager.MaiStudio.TicketData>();
		}

		private void LoadTicket(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TicketData> tickets)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "ticket", "TicketSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.TicketData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.TicketData>();
			LoadData(dirs, "ticket", "Ticket.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.TicketData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.TicketData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.TicketData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.TicketData)item.Value;
			}
			tickets = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.TicketData>(sortedDictionary);
		}

		public Manager.MaiStudio.CollectionTypeData GetCollectionnType(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionTypeData> collectionnTypes = GetCollectionnTypes();
			if (collectionnTypes.ContainsKey(id))
			{
				return collectionnTypes[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionTypeData> GetCollectionnTypes()
		{
			if (IsLoaded())
			{
				return _collectionTypes;
			}
			return CreateDummyTable<Manager.MaiStudio.CollectionTypeData>();
		}

		private void LoadCollectionType(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionTypeData> genre)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CollectionTypeData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CollectionTypeData>();
			LoadData(dirs, "collectionType", "CollectionType.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CollectionTypeData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CollectionTypeData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CollectionTypeData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.CollectionTypeData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionTypeData>(sortedDictionary);
		}

		public Manager.MaiStudio.CollectionGenreData GetCollectionGenre(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionGenreData> collectionGenres = GetCollectionGenres();
			if (collectionGenres.ContainsKey(id))
			{
				return collectionGenres[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionGenreData> GetCollectionGenres()
		{
			if (IsLoaded())
			{
				return _collectionGenres;
			}
			return CreateDummyTable<Manager.MaiStudio.CollectionGenreData>();
		}

		private void LoadCollectionGenre(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionGenreData> genre)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "collectionGenre", "CollectionGenreSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.CollectionGenreData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CollectionGenreData>();
			LoadData(dirs, "collectionGenre", "CollectionGenre.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CollectionGenreData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CollectionGenreData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CollectionGenreData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.CollectionGenreData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CollectionGenreData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemCategoryData> GetShopItemCategories()
		{
			if (IsLoaded())
			{
				return _shopItemCategories;
			}
			return CreateDummyTable<Manager.MaiStudio.ShopItemCategoryData>();
		}

		private void LoadShopCategory(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemCategoryData> genre)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "shopItemCategory", "ShopItemCategorySort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.ShopItemCategoryData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.ShopItemCategoryData>();
			LoadData(dirs, "shopItemCategory", "ShopItemCategory.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.ShopItemCategoryData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.ShopItemCategoryData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.ShopItemCategoryData> item in outSerializes)
			{
				item.Value.genreNameTwoLine = item.Value.genreNameTwoLine.Replace("\\n", "\n");
				sortedDictionary[item.Key] = (Manager.MaiStudio.ShopItemCategoryData)item.Value;
			}
			genre = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemCategoryData>(sortedDictionary);
		}

		public Manager.MaiStudio.ShopItemData GetShopItem(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemData> shopItems = GetShopItems();
			if (shopItems.ContainsKey(id))
			{
				return shopItems[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemData> GetShopItems()
		{
			if (IsLoaded())
			{
				return _shopItems;
			}
			return CreateDummyTable<Manager.MaiStudio.ShopItemData>();
		}

		private void LoadShopItem(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemData> item)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "shopItem", "ShopItemSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.ShopItemData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.ShopItemData>();
			LoadData(dirs, "shopItem", "ShopItem.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.ShopItemData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.ShopItemData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.ShopItemData> item2 in outSerializes)
			{
				sortedDictionary[item2.Key] = (Manager.MaiStudio.ShopItemData)item2.Value;
			}
			item = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ShopItemData>(sortedDictionary);
		}

		public Manager.MaiStudio.MapData GetMapData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapData> mapDatas = GetMapDatas();
			if (mapDatas.ContainsKey(id))
			{
				return mapDatas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapData> GetMapDatas()
		{
			if (IsLoaded())
			{
				return _maps;
			}
			return CreateDummyTable<Manager.MaiStudio.MapData>();
		}

		private void LoadMaps(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapData> maps)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MapData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MapData>();
			LoadData(dirs, "map", "Map.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MapData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MapData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MapData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MapData)item.Value;
			}
			maps = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapData>(sortedDictionary);
		}

		public Manager.MaiStudio.MapColorData GetMapColorData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapColorData> mapColorDatas = GetMapColorDatas();
			if (mapColorDatas.ContainsKey(id))
			{
				return mapColorDatas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapColorData> GetMapColorDatas()
		{
			if (IsLoaded())
			{
				return _mapColors;
			}
			return CreateDummyTable<Manager.MaiStudio.MapColorData>();
		}

		private void LoadMapColors(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapColorData> mapcolors)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MapColorData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MapColorData>();
			LoadData(dirs, "mapColor", "MapColor.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MapColorData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MapColorData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MapColorData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MapColorData)item.Value;
			}
			mapcolors = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapColorData>(sortedDictionary);
		}

		public Manager.MaiStudio.MapTreasureData GetMapTreasureData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTreasureData> mapTreasureDatas = GetMapTreasureDatas();
			if (mapTreasureDatas.ContainsKey(id))
			{
				return mapTreasureDatas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTreasureData> GetMapTreasureDatas()
		{
			if (IsLoaded())
			{
				return _mapTreasures;
			}
			return CreateDummyTable<Manager.MaiStudio.MapTreasureData>();
		}

		private void LoadMapTresures(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTreasureData> mapTresures)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MapTreasureData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MapTreasureData>();
			LoadData(dirs, "mapTreasure", "MapTreasure.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MapTreasureData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MapTreasureData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MapTreasureData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MapTreasureData)item.Value;
			}
			mapTresures = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTreasureData>(sortedDictionary);
		}

		public Manager.MaiStudio.MapBonusMusicData GetMapBonusMusicData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapBonusMusicData> mapBonusMusicDatas = GetMapBonusMusicDatas();
			if (mapBonusMusicDatas.ContainsKey(id))
			{
				return mapBonusMusicDatas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapBonusMusicData> GetMapBonusMusicDatas()
		{
			if (IsLoaded())
			{
				return _mapBonusMusics;
			}
			return CreateDummyTable<Manager.MaiStudio.MapBonusMusicData>();
		}

		private void LoadMapBonusMusics(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapBonusMusicData> mapBonusMusics)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MapBonusMusicData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MapBonusMusicData>();
			LoadData(dirs, "mapBonusMusic", "MapBonusMusic.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MapBonusMusicData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MapBonusMusicData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MapBonusMusicData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MapBonusMusicData)item.Value;
			}
			mapBonusMusics = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapBonusMusicData>(sortedDictionary);
		}

		public Manager.MaiStudio.MapOtomodachiData GetMapOtomodachiData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapOtomodachiData> mapOtomodachiDats = GetMapOtomodachiDats();
			if (mapOtomodachiDats.ContainsKey(id))
			{
				return mapOtomodachiDats[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapOtomodachiData> GetMapOtomodachiDats()
		{
			if (IsLoaded())
			{
				return _mapOtomodachis;
			}
			return CreateDummyTable<Manager.MaiStudio.MapOtomodachiData>();
		}

		private void LoadMapOtomodachis(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapOtomodachiData> mapOtomodachis)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MapOtomodachiData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MapOtomodachiData>();
			LoadData(dirs, "mapOtomodachi", "MapOtomodachi.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MapOtomodachiData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MapOtomodachiData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MapOtomodachiData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MapOtomodachiData)item.Value;
			}
			mapOtomodachis = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapOtomodachiData>(sortedDictionary);
		}

		public Manager.MaiStudio.MapSilhouetteData GetMapSilhouetteData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapSilhouetteData> mapSilhouetteDatas = GetMapSilhouetteDatas();
			if (mapSilhouetteDatas.ContainsKey(id))
			{
				return mapSilhouetteDatas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapSilhouetteData> GetMapSilhouetteDatas()
		{
			if (IsLoaded())
			{
				return _mapSilhouettes;
			}
			return CreateDummyTable<Manager.MaiStudio.MapSilhouetteData>();
		}

		private void LoadMapSilouettes(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapSilhouetteData> mapSilhouettes)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MapSilhouetteData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MapSilhouetteData>();
			LoadData(dirs, "mapSilhouette", "MapSilhouette.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MapSilhouetteData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MapSilhouetteData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MapSilhouetteData> item in outSerializes)
			{
				item.Value.fileName = "Silhouette/UI_Silhouette_" + $"{item.Value.name.id:D6}" + ".png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.MapSilhouetteData)item.Value;
			}
			mapSilhouettes = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapSilhouetteData>(sortedDictionary);
		}

		public Manager.MaiStudio.MapTitleData GetMapTitleData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTitleData> mapTitleDatas = GetMapTitleDatas();
			if (mapTitleDatas.ContainsKey(id))
			{
				return mapTitleDatas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTitleData> GetMapTitleDatas()
		{
			if (IsLoaded())
			{
				return _mapTitles;
			}
			return CreateDummyTable<Manager.MaiStudio.MapTitleData>();
		}

		private void LoadMapTitles(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTitleData> mapTitles)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MapTitleData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MapTitleData>();
			LoadData(dirs, "mapTitle", "MapTitle.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MapTitleData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MapTitleData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MapTitleData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MapTitleData)item.Value;
			}
			mapTitles = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MapTitleData>(sortedDictionary);
		}

		public Manager.MaiStudio.ChallengeData GetChallengeData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ChallengeData> challengeDatas = GetChallengeDatas();
			if (challengeDatas.ContainsKey(id))
			{
				return challengeDatas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ChallengeData> GetChallengeDatas()
		{
			if (IsLoaded())
			{
				return _challenges;
			}
			return CreateDummyTable<Manager.MaiStudio.ChallengeData>();
		}

		private void LoadMapChallenges(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ChallengeData> challenges)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.ChallengeData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.ChallengeData>();
			LoadData(dirs, "Challenge", "Challenge.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.ChallengeData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.ChallengeData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.ChallengeData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.ChallengeData)item.Value;
			}
			challenges = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ChallengeData>(sortedDictionary);
		}

		public Manager.MaiStudio.PhotoFrameData GetPhotoFrame(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PhotoFrameData> photoFrames = GetPhotoFrames();
			if (photoFrames.ContainsKey(id))
			{
				return photoFrames[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PhotoFrameData> GetPhotoFrames()
		{
			if (IsLoaded())
			{
				return _photoFrames;
			}
			return CreateDummyTable<Manager.MaiStudio.PhotoFrameData>();
		}

		private void LoadPhotoFrame(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PhotoFrameData> photoFrames)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.PhotoFrameData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.PhotoFrameData>();
			LoadData(dirs, "photoframe", "PhotoFrame.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.PhotoFrameData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.PhotoFrameData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.PhotoFrameData> item in outSerializes)
			{
				item.Value.imageFile = "PhotoFrame/UI_PhotoFrame_" + $"{item.Value.name.id:D6}" + ".png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.PhotoFrameData)item.Value;
			}
			photoFrames = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PhotoFrameData>(sortedDictionary);
		}

		public Manager.MaiStudio.CardData GetCard(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardData> cards = GetCards();
			if (cards.ContainsKey(id))
			{
				return cards[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardData> GetCards()
		{
			if (IsLoaded())
			{
				return _cards;
			}
			return CreateDummyTable<Manager.MaiStudio.CardData>();
		}

		private void LoadCard(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardData> cards)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CardData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CardData>();
			LoadData(dirs, "card", "Card.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CardData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CardData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CardData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.CardData)item.Value;
			}
			cards = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardData>(sortedDictionary);
		}

		public Manager.MaiStudio.CardCharaData GetCardChara(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardCharaData> cardCharas = GetCardCharas();
			if (cardCharas.ContainsKey(id))
			{
				return cardCharas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardCharaData> GetCardCharas()
		{
			if (IsLoaded())
			{
				return _cardCharas;
			}
			return CreateDummyTable<Manager.MaiStudio.CardCharaData>();
		}

		private void LoadCardChara(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardCharaData> cardCharas)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CardCharaData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CardCharaData>();
			LoadData(dirs, "cardChara", "CardChara.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CardCharaData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CardCharaData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CardCharaData> item in outSerializes)
			{
				item.Value.thumbnailName = "CardChara_S/UI_CardChara_" + $"{item.Value.name.id:D6}" + "_S.png";
				item.Value.imageFile = item.Value.thumbnailName;
				sortedDictionary[item.Key] = (Manager.MaiStudio.CardCharaData)item.Value;
			}
			cardCharas = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardCharaData>(sortedDictionary);
		}

		public Manager.MaiStudio.CardTypeData GetCardType(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardTypeData> cardTypes = GetCardTypes();
			if (cardTypes.ContainsKey(id))
			{
				return cardTypes[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardTypeData> GetCardTypes()
		{
			if (IsLoaded())
			{
				return _cardTypes;
			}
			return CreateDummyTable<Manager.MaiStudio.CardTypeData>();
		}

		private void LoadCardType(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardTypeData> cardTypes)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CardTypeData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CardTypeData>();
			LoadData(dirs, "cardType", "CardType.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CardTypeData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CardTypeData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CardTypeData> item in outSerializes)
			{
				item.Value.frameThumbnailName = "CardFrame_S/UI_CardFrame_" + $"{item.Value.name.id:D7}" + "_S.png";
				item.Value.frameImageFile = item.Value.frameThumbnailName;
				sortedDictionary[item.Key] = (Manager.MaiStudio.CardTypeData)item.Value;
			}
			cardTypes = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CardTypeData>(sortedDictionary);
		}

		public Manager.MaiStudio.InformationData GetInformation(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.InformationData> informations = GetInformations();
			if (informations.ContainsKey(id))
			{
				return informations[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.InformationData> GetInformations()
		{
			if (IsLoaded())
			{
				return _infomations;
			}
			return CreateDummyTable<Manager.MaiStudio.InformationData>();
		}

		private void LoadInformation(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.InformationData> infomations)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.InformationData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.InformationData>();
			LoadData(dirs, "information", "Information.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.InformationData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.InformationData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.InformationData> item in outSerializes)
			{
				item.Value.disable = !File.Exists(item.Value.fileName.path);
				sortedDictionary[item.Key] = (Manager.MaiStudio.InformationData)item.Value;
			}
			infomations = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.InformationData>(sortedDictionary);
		}

		public Manager.MaiStudio.UdemaeData GetUdemae(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeData> udemaes = GetUdemaes();
			if (udemaes.ContainsKey(id))
			{
				return udemaes[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeData> GetUdemaes()
		{
			if (IsLoaded())
			{
				return _udemaes;
			}
			return CreateDummyTable<Manager.MaiStudio.UdemaeData>();
		}

		private void LoadUdemae(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeData> infomations)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.UdemaeData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.UdemaeData>();
			LoadData(dirs, "udemae", "Udemae.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.UdemaeData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.UdemaeData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.UdemaeData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.UdemaeData)item.Value;
			}
			infomations = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeData>(sortedDictionary);
		}

		public Manager.MaiStudio.ClassData GetClass(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ClassData> classes = GetClasses();
			if (classes.ContainsKey(id))
			{
				return classes[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ClassData> GetClasses()
		{
			if (IsLoaded())
			{
				return _classes;
			}
			return CreateDummyTable<Manager.MaiStudio.ClassData>();
		}

		private void LoadClass(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ClassData> classes)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.ClassData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.ClassData>();
			LoadData(dirs, "class", "Class.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.ClassData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.ClassData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.ClassData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.ClassData)item.Value;
			}
			classes = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.ClassData>(sortedDictionary);
		}

		public Manager.MaiStudio.UdemaeBossData GetUdemaeBoss(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeBossData> udemaeBosses = GetUdemaeBosses();
			if (udemaeBosses.ContainsKey(id))
			{
				return udemaeBosses[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeBossData> GetUdemaeBosses()
		{
			if (IsLoaded())
			{
				return _udemaeBosses;
			}
			return CreateDummyTable<Manager.MaiStudio.UdemaeBossData>();
		}

		private void LoadUdemaeBoss(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeBossData> udemaeBosses)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.UdemaeBossData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.UdemaeBossData>();
			LoadData(dirs, "udemaeBoss", "UdemaeBoss.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.UdemaeBossData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.UdemaeBossData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.UdemaeBossData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.UdemaeBossData)item.Value;
			}
			udemaeBosses = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeBossData>(sortedDictionary);
		}

		public Manager.MaiStudio.UdemaeSeasonEventData GetUdemaeSeasonEvent(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonEventData> udemaeSeasonEvents = GetUdemaeSeasonEvents();
			if (udemaeSeasonEvents.ContainsKey(id))
			{
				return udemaeSeasonEvents[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonEventData> GetUdemaeSeasonEvents()
		{
			if (IsLoaded())
			{
				return _udemaeSeasonEvents;
			}
			return CreateDummyTable<Manager.MaiStudio.UdemaeSeasonEventData>();
		}

		private void LoadUdemaeSeasonEvent(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonEventData> udemaeSeasonEvents)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.UdemaeSeasonEventData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.UdemaeSeasonEventData>();
			LoadData(dirs, "udemaeSeasonEvent", "UdemaeSeasonEvent.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.UdemaeSeasonEventData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.UdemaeSeasonEventData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.UdemaeSeasonEventData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.UdemaeSeasonEventData)item.Value;
			}
			udemaeSeasonEvents = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonEventData>(sortedDictionary);
		}

		public Manager.MaiStudio.UdemaeSeasonRewardData GetUdemaeSeasonReward(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonRewardData> udemaeSeasonRewards = GetUdemaeSeasonRewards();
			if (udemaeSeasonRewards.ContainsKey(id))
			{
				return udemaeSeasonRewards[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonRewardData> GetUdemaeSeasonRewards()
		{
			if (IsLoaded())
			{
				return _udemaeSeasonRewards;
			}
			return CreateDummyTable<Manager.MaiStudio.UdemaeSeasonRewardData>();
		}

		private void LoadUdemaeSeasonReward(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonRewardData> udemaeSeasonRewards)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.UdemaeSeasonRewardData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.UdemaeSeasonRewardData>();
			LoadData(dirs, "udemaeSeasonReward", "UdemaeSeasonReward.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.UdemaeSeasonRewardData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.UdemaeSeasonRewardData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.UdemaeSeasonRewardData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.UdemaeSeasonRewardData)item.Value;
			}
			udemaeSeasonRewards = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.UdemaeSeasonRewardData>(sortedDictionary);
		}

		public Manager.MaiStudio.PartnerClosenessData GetPartnerClosenessData(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerClosenessData> partnerClosenessDatas = GetPartnerClosenessDatas();
			if (partnerClosenessDatas.ContainsKey(id))
			{
				return partnerClosenessDatas[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerClosenessData> GetPartnerClosenessDatas()
		{
			if (IsLoaded())
			{
				return _partnerCloseness;
			}
			return CreateDummyTable<Manager.MaiStudio.PartnerClosenessData>();
		}

		private void LoadPartnerCloseness(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerClosenessData> partnerCloseness)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.PartnerClosenessData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.PartnerClosenessData>();
			LoadData(dirs, "partnerCloseness", "partnerCloseness.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.PartnerClosenessData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.PartnerClosenessData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.PartnerClosenessData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.PartnerClosenessData)item.Value;
			}
			partnerCloseness = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.PartnerClosenessData>(sortedDictionary);
		}

		public Manager.MaiStudio.HolidayData GetHoliday(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.HolidayData> holidayes = GetHolidayes();
			if (holidayes.ContainsKey(id))
			{
				return holidayes[id];
			}
			return null;
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.HolidayData> GetHolidayes()
		{
			if (IsLoaded())
			{
				return _weekdayBonuses;
			}
			return CreateDummyTable<Manager.MaiStudio.HolidayData>();
		}

		private void LoadHoliday(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.HolidayData> Holiday)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.HolidayData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.HolidayData>();
			LoadData(dirs, "Holiday", "Holiday.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.HolidayData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.HolidayData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.HolidayData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.HolidayData)item.Value;
			}
			Holiday = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.HolidayData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MissionData> GetMissions()
		{
			if (IsLoaded())
			{
				return _missions;
			}
			return CreateDummyTable<Manager.MaiStudio.MissionData>();
		}

		public Manager.MaiStudio.MissionData GetMissionData(Manager.UserDatas.UserMissionData missionData)
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.MissionData> item in _missions.ToList())
			{
				if (item.Value.MissionType == (MissionTypeID)missionData.Type && item.Value.MissionLevel == (MissionLevelID)missionData.Difficulty)
				{
					return item.Value;
				}
			}
			return null;
		}

		public static bool IsActiveMissionData(Manager.MaiStudio.MissionData missionData)
		{
			return Singleton<EventManager>.Instance.IsOpenEvent(missionData.eventName.id);
		}

		private void LoadMission(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MissionData> missions)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MissionData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MissionData>();
			LoadData(dirs, "mission", "Mission.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MissionData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MissionData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MissionData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MissionData)item.Value;
			}
			missions = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MissionData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MissionMusicConditionData> GetMissionMusicConditions()
		{
			if (IsLoaded())
			{
				return _missionMusicConditions;
			}
			return CreateDummyTable<Manager.MaiStudio.MissionMusicConditionData>();
		}

		public Manager.MaiStudio.MissionMusicConditionData GetMissionMusicConditionData(uint maxRating)
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.MissionMusicConditionData> missionMusicCondition in _missionMusicConditions)
			{
				Manager.MaiStudio.MissionMusicConditionData value = missionMusicCondition.Value;
				if (value.RatingUnder <= maxRating && maxRating <= value.RatingMax)
				{
					return value;
				}
			}
			return null;
		}

		private void LoadMissionMusicCondition(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MissionMusicConditionData> missionMusicConditions)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.MissionMusicConditionData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.MissionMusicConditionData>();
			LoadData(dirs, "missionMusicCondition", "MissionMusicCondition.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.MissionMusicConditionData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.MissionMusicConditionData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.MissionMusicConditionData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.MissionMusicConditionData)item.Value;
			}
			missionMusicConditions = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MissionMusicConditionData>(sortedDictionary);
		}

		private ReadOnlyDictionary<int, T1> LoadXml<T0, T1>(ReadOnlyCollection<string> dirs, string subdir, string fname, Func<T0, T1> cast) where T0 : SerializeBase, ISerialize, new() where T1 : AccessorBase
		{
			SortedDictionary<int, T0> outSerializes = new SortedDictionary<int, T0>();
			LoadData(dirs, subdir, fname, ref outSerializes);
			return new ReadOnlyDictionary<int, T1>(outSerializes.Select((KeyValuePair<int, T0> i) => new
			{
				k = i.Key,
				v = cast(i.Value)
			}).ToDictionary(x => x.k, x => x.v));
		}

		private bool LoadDataCustom<T>(ReadOnlyCollection<string> dirs, string subDir, string fileName, ref SortedDictionary<int, T> outSerializes, int id = -1) where T : SerializeBase, ISerialize, new()
		{
			if (id != 1)
			{
				return LoadData(dirs, subDir, fileName, ref outSerializes);
			}
			bool flag = false;
			try
			{
				foreach (string dir in dirs)
				{
					string path = dir + "/" + subDir + "/";
					if (!Directory.Exists(path))
					{
						continue;
					}
					string[] files = Directory.GetFiles(path, fileName, SearchOption.AllDirectories);
					foreach (string text in files)
					{
						if (Deserialize<T>(text, out var dsr) && dsr.GetID() == id)
						{
							string directoryName = System.IO.Path.GetDirectoryName(text);
							directoryName += "/";
							dsr.AddPath(directoryName.Replace("\\", "/"));
							outSerializes[dsr.GetID()] = dsr;
						}
						else
						{
							flag = true;
						}
					}
				}
				List<int> list = new List<int>();
				foreach (KeyValuePair<int, T> outSerialize in outSerializes)
				{
					if (outSerialize.Value.IsDisable())
					{
						list.Add(outSerialize.Key);
					}
				}
				foreach (int item in list)
				{
					outSerializes.Remove(item);
				}
			}
			catch
			{
				flag = true;
			}
			if (flag)
			{
				Interlocked.Increment(ref _errorCount);
				return false;
			}
			return true;
		}

		public bool ConvertPresentID2Item(long presentId, out int itemId, out ItemKind itemType)
		{
			itemType = (ItemKind)(presentId / ConstParameter.PresentKindConvert);
			itemId = (int)(presentId % ConstParameter.PresentKindConvert);
			return itemType switch
			{
				ItemKind.Icon => GetIcons().ContainsKey(itemId), 
				ItemKind.Plate => GetPlates().ContainsKey(itemId), 
				ItemKind.Title => GetTitles().ContainsKey(itemId), 
				ItemKind.Partner => GetPartners().ContainsKey(itemId), 
				ItemKind.Frame => GetFrames().ContainsKey(itemId), 
				ItemKind.Ticket => GetTickets().ContainsKey(itemId), 
				ItemKind.Music => GetMusics().ContainsKey(itemId), 
				ItemKind.Character => GetCharas().ContainsKey(itemId), 
				ItemKind.Mile => true, 
				ItemKind.IntimateItem => true, 
				ItemKind.KaleidxScopeKey => GetKaleidxScopeKeys().ContainsKey(itemId), 
				_ => false, 
			};
		}

		public bool ConvertItem2PresentID(ItemKind itemType, int itemId, out int presentId)
		{
			presentId = (int)itemType * ConstParameter.PresentKindConvert + itemId;
			return itemType switch
			{
				ItemKind.Icon => GetIcons().ContainsKey(itemId), 
				ItemKind.Plate => GetPlates().ContainsKey(itemId), 
				ItemKind.Title => GetTitles().ContainsKey(itemId), 
				ItemKind.Partner => GetPartners().ContainsKey(itemId), 
				ItemKind.Frame => GetFrames().ContainsKey(itemId), 
				ItemKind.Ticket => GetTickets().ContainsKey(itemId), 
				ItemKind.Music => GetMusics().ContainsKey(itemId), 
				ItemKind.Character => GetCharas().ContainsKey(itemId), 
				ItemKind.Mile => true, 
				ItemKind.IntimateItem => true, 
				ItemKind.KaleidxScopeKey => GetKaleidxScopeKeys().ContainsKey(itemId), 
				_ => false, 
			};
		}

		private void LoadKaleidxScopeGate(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeGateData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeGateData>();
			LoadData(dirs, "kaleidxScopeGate", "KaleidxScopeGate.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.KaleidxScopeGateData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.KaleidxScopeGateData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateData> GetKaleidxScopeGates()
		{
			if (IsLoaded())
			{
				return _kareidxScopeGates;
			}
			return CreateDummyTable<Manager.MaiStudio.KaleidxScopeGateData>();
		}

		public Manager.MaiStudio.KaleidxScopeGateData GetKaleidxScopeGate(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateData> kaleidxScopeGates = GetKaleidxScopeGates();
			if (kaleidxScopeGates.ContainsKey(id))
			{
				return kaleidxScopeGates[id];
			}
			return null;
		}

		public Manager.MaiStudio.KaleidxScopeGateData GetKaleidxScopeGateByGateType(GateTypeID gateType)
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.KaleidxScopeGateData> kaleidxScopeGate in GetKaleidxScopeGates())
			{
				if (kaleidxScopeGate.Value.gateType == gateType)
				{
					return kaleidxScopeGate.Value;
				}
			}
			return null;
		}

		private void LoadKaleidxScopeKey(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeKeyData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeKeyData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeKeyData>();
			LoadData(dirs, "kaleidxScopeKey", "KaleidxScopeKey.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.KaleidxScopeKeyData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.KaleidxScopeKeyData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.KaleidxScopeKeyData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.KaleidxScopeKeyData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeKeyData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeKeyData> GetKaleidxScopeKeys()
		{
			if (IsLoaded())
			{
				return _kareidxScopeKeys;
			}
			return CreateDummyTable<Manager.MaiStudio.KaleidxScopeKeyData>();
		}

		public Manager.MaiStudio.KaleidxScopeKeyData GetKaleidxScopeKey(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeKeyData> kaleidxScopeKeys = GetKaleidxScopeKeys();
			if (kaleidxScopeKeys.ContainsKey(id))
			{
				return kaleidxScopeKeys[id];
			}
			return null;
		}

		private void LoadKaleidxScopeMusicGroup(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeMusicGroupData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeMusicGroupData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeMusicGroupData>();
			LoadData(dirs, "kaleidxScopeMusicGroup", "KaleidxScopeMusicGroup.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.KaleidxScopeMusicGroupData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.KaleidxScopeMusicGroupData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.KaleidxScopeMusicGroupData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.KaleidxScopeMusicGroupData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeMusicGroupData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeMusicGroupData> GetKaleidxScopeMusicGroups()
		{
			if (IsLoaded())
			{
				return _kareidxScopeMusicGroups;
			}
			return CreateDummyTable<Manager.MaiStudio.KaleidxScopeMusicGroupData>();
		}

		public Manager.MaiStudio.KaleidxScopeMusicGroupData GetKaleidxScopeMusicGroup(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeMusicGroupData> kaleidxScopeMusicGroups = GetKaleidxScopeMusicGroups();
			if (kaleidxScopeMusicGroups.ContainsKey(id))
			{
				return kaleidxScopeMusicGroups[id];
			}
			return null;
		}

		private void LoadKaleidxScopeGatePhase(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGatePhaseData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeGatePhaseData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeGatePhaseData>();
			LoadData(dirs, "kaleidxScopeGatePhase", "KaleidxScopeGatePhase.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.KaleidxScopeGatePhaseData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.KaleidxScopeGatePhaseData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.KaleidxScopeGatePhaseData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.KaleidxScopeGatePhaseData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGatePhaseData>(sortedDictionary);
		}

		private void LoadKaleidxScopeGateExLifePhase(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateExLifePhaseData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeGateExLifePhaseData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeGateExLifePhaseData>();
			LoadData(dirs, "kaleidxScopeGateExLifePhase", "KaleidxScopeGateExLifePhase.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateExLifePhaseData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateExLifePhaseData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.KaleidxScopeGateExLifePhaseData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.KaleidxScopeGateExLifePhaseData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateExLifePhaseData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGatePhaseData> GetKaleidxScopeGatePhases()
		{
			if (IsLoaded())
			{
				return _kareidxScopeGatePhases;
			}
			return CreateDummyTable<Manager.MaiStudio.KaleidxScopeGatePhaseData>();
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeGateExLifePhaseData> GetKaleidxScopeGateExLifePhases()
		{
			if (IsLoaded())
			{
				return _kareidxScopeGateExLifePhases;
			}
			return CreateDummyTable<Manager.MaiStudio.KaleidxScopeGateExLifePhaseData>();
		}

		public Manager.MaiStudio.KaleidxScopeGateExLifePhaseData GetKaleidxScopeGateExLifePhase(int gateId)
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.KaleidxScopeGateExLifePhaseData> kareidxScopeGateExLifePhase in _kareidxScopeGateExLifePhases)
			{
				if (kareidxScopeGateExLifePhase.Value.name.id == gateId)
				{
					return kareidxScopeGateExLifePhase.Value;
				}
			}
			return null;
		}

		public Manager.MaiStudio.KaleidxScopeGatePhaseData GetKaleidxScopeGatePhase(int gateId)
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.KaleidxScopeGatePhaseData> kareidxScopeGatePhase in _kareidxScopeGatePhases)
			{
				if (kareidxScopeGatePhase.Value.name.id == gateId)
				{
					return kareidxScopeGatePhase.Value;
				}
			}
			return null;
		}

		private void LoadKaleidxScopeCourse(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeCourseData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeCourseData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.KaleidxScopeCourseData>();
			LoadData(dirs, "kaleidxScopeCourse", "KaleidxScopeCourse.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.KaleidxScopeCourseData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.KaleidxScopeCourseData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.KaleidxScopeCourseData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.KaleidxScopeCourseData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeCourseData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeCourseData> GetKaleidxScopeCourses()
		{
			if (IsLoaded())
			{
				return _kareidxScopeCourses;
			}
			return CreateDummyTable<Manager.MaiStudio.KaleidxScopeCourseData>();
		}

		public Manager.MaiStudio.KaleidxScopeCourseData GetKaleidxScopeCourse(int courseId)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.KaleidxScopeCourseData> kaleidxScopeCourses = GetKaleidxScopeCourses();
			if (kaleidxScopeCourses.ContainsKey(courseId))
			{
				return kaleidxScopeCourses[courseId];
			}
			return null;
		}

		public Manager.MaiStudio.KaleidxScopeCourseData GetKaleidxScopeCourseByGateId(int gateId)
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.KaleidxScopeCourseData> kaleidxScopeCourse in GetKaleidxScopeCourses())
			{
				if (kaleidxScopeCourse.Value.gateName.id == gateId)
				{
					return kaleidxScopeCourse.Value;
				}
			}
			return null;
		}

		public Manager.MaiStudio.KaleidxScopeCourseData GetKaleidxScopeCourseByKeyId(int keyId)
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.KaleidxScopeCourseData> kaleidxScopeCourse in GetKaleidxScopeCourses())
			{
				if (kaleidxScopeCourse.Value.keyName.id == keyId)
				{
					return kaleidxScopeCourse.Value;
				}
			}
			return null;
		}

		public bool IsLong(int longMusic)
		{
			return longMusic == 1;
		}

		private void LoadCirclePointEvent(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointEventData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CirclePointEventData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CirclePointEventData>();
			LoadData(dirs, "circlePointEvent", "CirclePointEvent.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CirclePointEventData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CirclePointEventData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CirclePointEventData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.CirclePointEventData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointEventData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointEventData> GetCirclePointEvents()
		{
			if (IsLoaded())
			{
				return _circlePointEvents;
			}
			return CreateDummyTable<Manager.MaiStudio.CirclePointEventData>();
		}

		public Manager.MaiStudio.CirclePointEventData GetCirclePointEvent(int year, int month)
		{
			foreach (KeyValuePair<int, Manager.MaiStudio.CirclePointEventData> circlePointEvent in GetCirclePointEvents())
			{
				Manager.MaiStudio.CirclePointEventData value = circlePointEvent.Value;
				if (value.year == year && value.month == month)
				{
					return value;
				}
			}
			return null;
		}

		private void LoadCirclePointReward(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointRewardData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.CirclePointRewardData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.CirclePointRewardData>();
			LoadData(dirs, "CirclePointReward", "CirclePointReward.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.CirclePointRewardData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.CirclePointRewardData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.CirclePointRewardData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.CirclePointRewardData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointRewardData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointRewardData> GetCirclePointRewards()
		{
			if (IsLoaded())
			{
				return _circlePointRewards;
			}
			return CreateDummyTable<Manager.MaiStudio.CirclePointRewardData>();
		}

		public Manager.MaiStudio.CirclePointRewardData GetCirclePointReward(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.CirclePointRewardData> circlePointRewards = GetCirclePointRewards();
			if (circlePointRewards.ContainsKey(id))
			{
				return circlePointRewards[id];
			}
			return null;
		}

		private void LoadFesta(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.FestaData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.FestaData>();
			LoadData(dirs, "festa", "Festa.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.FestaData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.FestaData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.FestaData> item in outSerializes)
			{
				item.Value.finalResultFile = "FST_Image/UI_FST_Image_" + $"{item.Value.name.id:D6}" + ".png";
				item.Value.rightFile = "FST_Rights/UI_FST_Rights_" + $"{item.Value.name.id:D6}" + ".png";
				sortedDictionary[item.Key] = (Manager.MaiStudio.FestaData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaData> GetFestas()
		{
			if (IsLoaded())
			{
				return _festas;
			}
			return CreateDummyTable<Manager.MaiStudio.FestaData>();
		}

		public Manager.MaiStudio.FestaData GetFesta(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaData> festas = GetFestas();
			if (festas.ContainsKey(id))
			{
				return festas[id];
			}
			return null;
		}

		private void LoadFestaSide(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaSideData> collections)
		{
			Manager.MaiStudio.Serialize.SerializeSortData sortData = new Manager.MaiStudio.Serialize.SerializeSortData();
			LoadSort(dirs, "festaSide", "FestaSideSort.xml", ref sortData);
			SortedDictionary<int, Manager.MaiStudio.Serialize.FestaSideData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.FestaSideData>();
			LoadData(dirs, "festaSide", "FestaSide.xml", ref outSerializes);
			SetPriority(sortData, ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.FestaSideData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.FestaSideData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.FestaSideData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.FestaSideData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaSideData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaSideData> GetFestaSides()
		{
			if (IsLoaded())
			{
				return _festaSides;
			}
			return CreateDummyTable<Manager.MaiStudio.FestaSideData>();
		}

		public Manager.MaiStudio.FestaSideData GetFestaSide(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaSideData> festaSides = GetFestaSides();
			if (festaSides.ContainsKey(id))
			{
				return festaSides[id];
			}
			return null;
		}

		private void LoadFestaRankingReward(ReadOnlyCollection<string> dirs, ref Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaRankingRewardData> collections)
		{
			SortedDictionary<int, Manager.MaiStudio.Serialize.FestaRankingRewardData> outSerializes = new SortedDictionary<int, Manager.MaiStudio.Serialize.FestaRankingRewardData>();
			LoadData(dirs, "festaRankingReward", "FestaRankingReward.xml", ref outSerializes);
			SortedDictionary<int, Manager.MaiStudio.FestaRankingRewardData> sortedDictionary = new SortedDictionary<int, Manager.MaiStudio.FestaRankingRewardData>();
			foreach (KeyValuePair<int, Manager.MaiStudio.Serialize.FestaRankingRewardData> item in outSerializes)
			{
				sortedDictionary[item.Key] = (Manager.MaiStudio.FestaRankingRewardData)item.Value;
			}
			collections = new Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaRankingRewardData>(sortedDictionary);
		}

		public Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaRankingRewardData> GetFestaRankingRewards()
		{
			if (IsLoaded())
			{
				return _festaRankingRewards;
			}
			return CreateDummyTable<Manager.MaiStudio.FestaRankingRewardData>();
		}

		public Manager.MaiStudio.FestaRankingRewardData GetFestaRankingReward(int id)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.FestaRankingRewardData> festaRankingRewards = GetFestaRankingRewards();
			if (festaRankingRewards.ContainsKey(id))
			{
				return festaRankingRewards[id];
			}
			return null;
		}

		public string ReplaceIfDresscode(string filename)
		{
			Safe.ReadonlySortedDictionary<int, Manager.MaiStudio.MusicData> musics = GetMusics();
			int num = -1;
			try
			{
				num = musics.First((KeyValuePair<int, Manager.MaiStudio.MusicData> c) => filename == c.Value.jacketFile || filename == c.Value.thumbnailName).Key;
			}
			catch
			{
				return filename;
			}
			if (Auth.IsGood && musics[num].dresscode)
			{
				if (filename == musics[num].jacketFile)
				{
					filename = "Jacket/UI_Jacket_000000.png";
				}
				else if (filename == musics[num].thumbnailName)
				{
					filename = "Jacket_S/UI_Jacket_000000_S.png";
				}
			}
			return filename;
		}
	}
}
