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
	public class Inventories
	{
		private static Inventories _instance = null;
		private static readonly object _padlock = new object();

		public List<Models.Inventories.Inventory> Items { get; set; }

		private Inventories() { }

		public static Inventories GetInstance()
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

			_instance = new Inventories { Items = new List<Models.Inventories.Inventory>() };
			var files = Directory.GetFiles(zebra.ExternalStorageDirectory, "Inventory*.bin");
			foreach (var file in files)
			{
				var inventory = ByteArrayToObject(File.ReadAllBytes(file));
				_instance.Items.Add(inventory);
			}

			var newThread = new Thread(new ThreadStart(Autosave));
			newThread.Start();
		}

		public static bool ExistInventory(int id)
		{
			var ret = false;
			lock (_padlock)
				if (_instance != null)
				{
					if (_instance.Items.FirstOrDefault(i => i.InventoryId == id) != null)
						ret = true;
				}
			return ret;
		}
		public static Models.Inventories.Inventory GetInventory(int id)
		{
			Models.Inventories.Inventory inventory = null;
			lock (_padlock)
				if (_instance != null)
				{
					inventory = _instance.Items.FirstOrDefault(i => i.InventoryId == id);
				}
			return inventory;
		}
		public static void AddInventory(Models.Inventories.Inventory inventory)
		{
			lock (_padlock)
				if (_instance != null)
				{
					inventory.Status = Models.Inventories.Status.Changed;
					if (ExistInventory(inventory.InventoryId))
					{
						var index = 0;
						foreach (var item in _instance.Items)
						{
							if (item.InventoryId == inventory.InventoryId)
								break;
							index++;
						}
						_instance.Items[index] = inventory;
					}
					else
						_instance.Items.Add(inventory);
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
						var file = Path.Combine(zebra.ExternalStorageDirectory, $"Inventory{_instance.Items[i].InventoryId}.bin");

						switch (_instance.Items[i].Status)
						{
							case Models.Inventories.Status.Changed:
								_instance.Items[i].Status = Models.Inventories.Status.Ready;
								File.WriteAllBytes(file, ObjectToByteArray(_instance.Items[i]));
								break;
							case Models.Inventories.Status.Delete:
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
		private static byte[] ObjectToByteArray(Models.Inventories.Inventory obj)
		{
			if (obj == null)
				return null;

			var bf = new BinaryFormatter();
			var ms = new MemoryStream();
			bf.Serialize(ms, obj);

			return ms.ToArray();
		}

		// Convert a byte array to an Object
		private static Models.Inventories.Inventory ByteArrayToObject(byte[] arrBytes)
		{
			var memStream = new MemoryStream();
			var binForm = new BinaryFormatter();
			memStream.Write(arrBytes, 0, arrBytes.Length);
			memStream.Seek(0, SeekOrigin.Begin);
			var obj = (Models.Inventories.Inventory)binForm.Deserialize(memStream);

			return obj;
		}
	}
}
