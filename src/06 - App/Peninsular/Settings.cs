using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Windows;

namespace Peninsular
{
	[Serializable]
	public class Settings
	{
		private static Settings _instance = null;
		private static readonly object _padlock = new object();

		public Guid UserId { get; set; }
		public Guid DeviceId { get; set; }
		public bool HoldSession { get; set; }
		public bool MenuExpanded { get; set; }
		public string User { get; set; }
		public string Password { get; set; }
		public bool RememberPwd { get; set; }
		public WindowState WindowState { get; set; }
		public System.Drawing.Point Location { get; set; }
		public double Top { get; set; }
		public double Left { get; set; }
		public double Width { get; set; }
		public double Height { get; set; }

		private Settings() { }

		public static Settings GetInstance()
		{
			lock (_padlock)
				if (_instance == null) CreateInstance();
			return _instance;
		}
		private static void CreateInstance()
		{
			_instance = new Settings();
		}

		public static void LoadInstance(double top, double left, double width, double height)
		{
			lock (_padlock)
				if (_instance != null)
				{
					if (File.Exists("Settings.bin"))
						_instance = ByteArrayToObject(File.ReadAllBytes("Settings.bin"));
					else
					{
						_instance.UserId = Guid.Empty;
						_instance.DeviceId = Guid.NewGuid();
						_instance.HoldSession = false;
						_instance.MenuExpanded = true;
						_instance.User = string.Empty;
						_instance.Password = string.Empty;
						_instance.RememberPwd = false;
						_instance.WindowState = WindowState.Normal;
						_instance.Location = new System.Drawing.Point { X = 0, Y = 0 };
						_instance.Top = top;
						_instance.Left = left;
						_instance.Width = width;
						_instance.Height = height;
					}
				}
		}
		public static void SaveInstance()
		{
			lock (_padlock)
				if (_instance != null)
				{
					File.WriteAllBytes("Settings.bin", ObjectToByteArray(_instance));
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
