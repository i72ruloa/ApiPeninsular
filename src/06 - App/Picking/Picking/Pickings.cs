/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;

namespace Picking
{
	[Serializable]
	public class Pickings
	{
		private static Pickings _instance = null;
		private static readonly object _padlock = new object();

		public List<Models.Picking> Items { get; set; }

		private Pickings() { }

		public static Pickings GetInstance()
		{
			lock (_padlock)
				if (_instance == null) CreateInstance();
			return _instance;
		}
		private static void CreateInstance()
		{
			var zebra = Zebra.GetInstance();
			if (!Directory.Exists(zebra.ExternalStorageDirectory))
				Directory.CreateDirectory(zebra.ExternalStorageDirectory);

			_instance = new Pickings { Items = new List<Models.Picking>() };
			var files = Directory.GetFiles(zebra.ExternalStorageDirectory, "Picking*.bin");
			foreach (var file in files)
			{
				var picking = ByteArrayToObject(File.ReadAllBytes(file));
				_instance.Items.Add(picking);
			}

			var newThread = new Thread(new ThreadStart(Autosave));
			newThread.Start();
		}

		public static bool ExistPicking(Guid id)
		{
			var ret = false;
			lock (_padlock)
				if (_instance != null)
				{
					if (_instance.Items.FirstOrDefault(i => i.Id == id) != null)
						ret = true;
				}
			return ret;
		}
		public static Models.Picking GetPicking(Guid id)
		{
			Models.Picking picking = null;
			lock (_padlock)
				if (_instance != null)
				{
					picking = _instance.Items.FirstOrDefault(i => i.Id == id);
				}
			return picking;
		}
		public static void AddPicking(Models.Picking picking)
		{
			lock (_padlock)
				if (_instance != null)
				{
					picking.Status = Models.Status.Changed;
					if (ExistPicking(picking.Id))
					{
						var index = 0;
						foreach (var item in _instance.Items)
						{
							if (item.Id == picking.Id)
								break;
							index++;
						}
						_instance.Items[index] = picking;
					}
					else
						_instance.Items.Add(picking);
				}
		}
		public static void SaveInstance()
		{
			lock (_padlock)
				if (_instance != null)
				{
					var zebra = Zebra.GetInstance();

					for (var i = _instance.Items.Count - 1; i >= 0; i--)
					{
						var file = Path.Combine(zebra.ExternalStorageDirectory, $"Picking{_instance.Items[i].Id}.bin");

						switch (_instance.Items[i].Status)
						{
							case Models.Status.Changed:
								_instance.Items[i].Status = Models.Status.Ready;
								File.WriteAllBytes(file, ObjectToByteArray(_instance.Items[i]));
								break;
							case Models.Status.Delete:
								if (File.Exists(file))
									File.Delete(file);
								_instance.Items.Remove(_instance.Items[i]);
								break;
						}

					}
				}
		}

		public static void Autosave()
		{
			var settings = Settings.GetInstance();

			while (true)
			{
				var autosave = 0;
				if (settings.Autosave != 0)
					autosave = settings.Autosave * 1000;
				else
					autosave = 1000;
				Thread.Sleep(settings.Autosave * 1000);

				if (settings.Autosave != 0)
					SaveInstance();
			}
		}


		// Convert an object to a byte array
		private static byte[] ObjectToByteArray(Models.Picking obj)
		{
			if (obj == null)
				return null;

			var bf = new BinaryFormatter();
			var ms = new MemoryStream();
			bf.Serialize(ms, obj);

			return ms.ToArray();
		}

		// Convert a byte array to an Object
		private static Models.Picking ByteArrayToObject(byte[] arrBytes)
		{
			var memStream = new MemoryStream();
			var binForm = new BinaryFormatter();
			memStream.Write(arrBytes, 0, arrBytes.Length);
			memStream.Seek(0, SeekOrigin.Begin);
			var obj = (Models.Picking)binForm.Deserialize(memStream);

			return obj;
		}
	}
}
