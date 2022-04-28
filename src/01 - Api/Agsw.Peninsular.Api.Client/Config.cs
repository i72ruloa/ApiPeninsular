using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Windows;
using System.Xml;
using System.Xml.Serialization;

namespace Peninsular
{
	[Serializable]
	public class Config
	{
		private static Config _instance = null;
		private static readonly object _padlock = new object();

		public string ApiEndPoint { get; set; }
		public string ApiKey { get; set; }
		public string ApiSecret { get; set; }
		public string PicturesPath { get; set; }
		public string LogsPath { get; set; }

		private Config() { }

		public static Config GetInstance()
		{
			if (_instance == null)
			{
				lock (_padlock)
					if (_instance == null) CreateInstance();
			}
			return _instance;
		}
		private static void CreateInstance()
		{
			Config config = null;
			var serializer = new XmlSerializer(typeof(Config));
			using (var reader = XmlReader.Create(Path.Combine(Directory.GetCurrentDirectory(), "Config.xml")))
			{
				config = (Config)serializer.Deserialize(reader);
			}
			_instance = config;
		}
	}
}
