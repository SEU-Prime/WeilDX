using System;
using System.Xml.Serialization;

namespace Manager.MaiStudio
{
	[Serializable]
	public enum UtagePlayStyle
	{
		[XmlEnum(Name = "0")]
		SinglePlayerScore,
		[XmlEnum(Name = "1")]
		DoublePlayerScore
	}
}
