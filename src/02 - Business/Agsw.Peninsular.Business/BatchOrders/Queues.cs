/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections;

namespace Agsw.Peninsular.Business.BatchOrders
{
	/// <summary>
	/// Queues
	/// </summary>
	public class Queues
	{
		private static Queues _instance = null;
		private static readonly object _padlock = new object();

		/// <summary>
		/// BatchOrders
		/// </summary>
		public Queue BatchOrders { get; set; }

		private Queues() { }

		/// <summary>
		/// GetInstance
		/// </summary>
		/// <returns></returns>
		public static Queues GetInstance()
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
			_instance = new Queues
			{
				BatchOrders = new Queue()
			};
		}
	}
}
