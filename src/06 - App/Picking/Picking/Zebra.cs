/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Picking
{
	public class Zebra
	{
		private static Zebra _instance = null;
		private static readonly object _padlock = new object();

		public bool IsContinuousMode { get; set; }
		public bool Enabled { get; set; }
		public string Data { get; set; }
		public string Status { get; set; }
		public string ExternalStorageDirectory { get; set; }

		private Zebra() { }

		public static Zebra GetInstance()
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
			_instance = new Zebra
			{
				IsContinuousMode = true,
				Enabled = false,
				Data = string.Empty,
				Status = string.Empty,
				ExternalStorageDirectory = string.Empty
			};
		}
	}
}
