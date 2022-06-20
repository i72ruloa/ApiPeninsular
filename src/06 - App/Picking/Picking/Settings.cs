/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Xamarin.Forms;

namespace Picking
{
	[Serializable]
	public class Settings
	{
		private static Settings _instance = null;
		private static readonly object _padlock = new object();

		public string Device { get; set; }
		public string ApiEndPoint { get; set; }
		public string ApiKey { get; set; }
		public string ApiSecret { get; set; }
		public int Autosave { get; set; }

		private Settings() { }

		public static Settings GetInstance()
		{
			lock (_padlock)
				if (_instance == null) CreateInstance();
			return _instance;
		}
		private static void CreateInstance()
		{
			var zebra = Zebra.GetInstance();
			var file = Path.Combine(zebra.ExternalStorageDirectory, "Settings.bin");
			if (!Directory.Exists(zebra.ExternalStorageDirectory))
				Directory.CreateDirectory(zebra.ExternalStorageDirectory);

			_instance = new Settings();
			if (File.Exists(file))
				_instance = ByteArrayToObject(File.ReadAllBytes(file));
			else
			{
				_instance.Device = string.Empty;
				_instance.ApiEndPoint = string.Empty;
			}
		}

		public static void SaveInstance()
		{
			lock (_padlock)
				if (_instance != null)
				{
					try
					{
						var zebra = Zebra.GetInstance();
						var file = Path.Combine(zebra.ExternalStorageDirectory, "Settings.bin");

						if (!Directory.Exists(zebra.ExternalStorageDirectory))
							Directory.CreateDirectory(zebra.ExternalStorageDirectory);

						File.WriteAllBytes(file, ObjectToByteArray(_instance));
					}
					catch (Exception ex)
					{
						Shell.Current.DisplayAlert("Error", ex.Message, "Ok");
					}
				}
		}


		// Convert an object to a byte array
		private static byte[] ObjectToByteArray(Settings obj)
		{
			if (obj == null)
				return null;

			var bf = new BinaryFormatter();
			var ms = new MemoryStream();
			bf.Serialize(ms, obj);

			return ms.ToArray();
		}

		// Convert a byte array to an Object
		private static Settings ByteArrayToObject(byte[] arrBytes)
		{
			var memStream = new MemoryStream();
			var binForm = new BinaryFormatter();
			memStream.Write(arrBytes, 0, arrBytes.Length);
			memStream.Seek(0, SeekOrigin.Begin);
			var obj = (Settings)binForm.Deserialize(memStream);

			return obj;
		}
	}
}
