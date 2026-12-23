using MAI2.Util;

namespace Manager
{
	public class DxPassReadManager : Singleton<DxPassReadManager>
	{
		public enum CodeReaderState : byte
		{
			Normal,
			Insert,
			Error
		}

		public enum CodeReadMainSequence : byte
		{
			FadeIn,
			Wait,
			Update,
			Released
		}

		private CodeReadMainSequence _state;

		private CodeReaderState[] _codeReaderStates;

		private float[] _readWaitTimer;

		private bool[] _isEntry;

		private readonly bool[] _debugRead = new bool[2];

		public void SetDebugRead(int playerIndex, bool isActive)
		{
			_debugRead[playerIndex] = isActive;
		}

		public bool GetDebugRead(int playerIndex)
		{
			return _debugRead[playerIndex];
		}

		private bool DebugReadResult(out int kind, out int promo, out int cardID, out int param, out uint gameId, int i)
		{
			kind = 0;
			promo = 0;
			cardID = 5003014;
			param = 559999;
			gameId = 5915972u;
			bool result = _debugRead[i];
			_debugRead[i] = false;
			return result;
		}

		public void OnStart()
		{
			_codeReaderStates = new CodeReaderState[2]
			{
				CodeReaderState.Error,
				CodeReaderState.Error
			};
			_readWaitTimer = new float[2];
			_state = CodeReadMainSequence.FadeIn;
		}

		public void OnRelease()
		{
		}

		public void Play()
		{
		}

		public void Update()
		{
		}

		public bool TryParse(out int cardKind, out int promotionCode, out int cardId, out int param, out uint gameId, int index)
		{
			_ = _debugRead[index];
			return DebugReadResult(out cardKind, out promotionCode, out cardId, out param, out gameId, index);
		}

		public CodeReaderState GetCodeReaderState(int playerIndex)
		{
			if (_codeReaderStates.Length <= playerIndex)
			{
				return CodeReaderState.Error;
			}
			return _codeReaderStates[playerIndex];
		}

		public bool CheckCodeReaderState(int playerIndex, CodeReaderState checkState)
		{
			if (_codeReaderStates.Length <= playerIndex)
			{
				return false;
			}
			return _codeReaderStates[playerIndex] == checkState;
		}

		public void SetCodeReaderState(int playerIndex, CodeReaderState nextState)
		{
			if (_codeReaderStates.Length > playerIndex)
			{
				_codeReaderStates[playerIndex] = nextState;
			}
		}

		public bool IsError(int playerIndex)
		{
			if (_codeReaderStates.Length <= playerIndex)
			{
				return true;
			}
			return _codeReaderStates[playerIndex] == CodeReaderState.Error;
		}

		public CodeReadMainSequence GetCurrentSequence()
		{
			return _state;
		}

		public bool CheckCurrentSequence(CodeReadMainSequence checkSequence)
		{
			return _state == checkSequence;
		}

		public void SetCurrentSequence(CodeReadMainSequence nextSequence)
		{
			_state = nextSequence;
		}

		public float GetReadWaitTime(int playerIndex)
		{
			return _readWaitTimer[playerIndex];
		}

		public void SetReadWaitTime(int playerIndex, float time)
		{
			_readWaitTimer[playerIndex] = time;
		}
	}
}
