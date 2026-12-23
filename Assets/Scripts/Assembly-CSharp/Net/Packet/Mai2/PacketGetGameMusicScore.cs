using System;
using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetGameMusicScore : Packet
	{
		private readonly Action<PacketStatus> _onError;

		private int _index;

		private List<Manager.MusicScore> _downloadMusicScore;

		private bool _isDownloadScore;

		public PacketGetGameMusicScore(Action<PacketStatus> onError = null)
		{
			_onError = onError;
			_downloadMusicScore = Singleton<DLMusicScoreManager>.Instance.GetMusicScoreList();
			if (0 >= _downloadMusicScore.Count)
			{
				return;
			}
			for (_index = 0; _index < _downloadMusicScore.Count; _index++)
			{
				if (!_downloadMusicScore[_index].IsDownloaded && Singleton<EventManager>.Instance.IsOpenEvent(_downloadMusicScore[_index].EventID))
				{
					Create(GetNetQuery(_downloadMusicScore[_index].MusicID, _downloadMusicScore[_index].Level, (int)_downloadMusicScore[_index].Type));
					_isDownloadScore = true;
					break;
				}
			}
		}

		public override PacketState Proc()
		{
			if (!_isDownloadScore)
			{
				return PacketState.Done;
			}
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<GameMusicScoreRequestVO, GameMusicScoreResponseVO> netQuery = base.Query as NetQuery<GameMusicScoreRequestVO, GameMusicScoreResponseVO>;
				_downloadMusicScore[_index].SetScoreData(netQuery.Response.gameMusicScore.scoreData);
				_index++;
				if (_index >= _downloadMusicScore.Count)
				{
					break;
				}
				while (_index < _downloadMusicScore.Count)
				{
					if (!_downloadMusicScore[_index].IsDownloaded && Singleton<EventManager>.Instance.IsOpenEvent(_downloadMusicScore[_index].EventID))
					{
						Create(GetNetQuery(_downloadMusicScore[_index].MusicID, _downloadMusicScore[_index].Level, (int)_downloadMusicScore[_index].Type));
						break;
					}
					_index++;
				}
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}

		private NetQuery<GameMusicScoreRequestVO, GameMusicScoreResponseVO> GetNetQuery(int id, int level, int type)
		{
			NetQuery<GameMusicScoreRequestVO, GameMusicScoreResponseVO> netQuery = new NetQuery<GameMusicScoreRequestVO, GameMusicScoreResponseVO>("GetGameMusicScoreApi", 0uL);
			netQuery.Request.musicId = id;
			netQuery.Request.level = level;
			netQuery.Request.type = type;
			return netQuery;
		}
	}
}
