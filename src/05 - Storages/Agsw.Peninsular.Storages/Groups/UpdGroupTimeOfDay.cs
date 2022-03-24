/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using TWCore;
using Agsw.Peninsular.Storages.Caches;
using System.Collections.Concurrent;
using System;
using System.Collections.Generic;

namespace Agsw.Peninsular.Storages.Groups
{
	public class UpdGroupTimeOfDay : LateDisposableObject, IUpdGroupTimeOfDay
	{
		public ICachedDalUser Users { get; private set; }
		public ConcurrentDictionary<(decimal Company, string Division), Tuple<DateTime, List<string>>> CacheOrders { get; set; }

		public void Load()
		{
			using (var watch = Watch.Create("Loading DAL"))
			{
				Users = new CachedDalUser();
				Users.Load();
				watch.Tap("Users Loaded");


				CacheOrders = new ConcurrentDictionary<(decimal Company, string Division), Tuple<DateTime, List<string>>>();
			}
		}
		protected override void OnDispose()
		{
			Users.Clear();
			CacheOrders.Clear();
		}
	}
}
