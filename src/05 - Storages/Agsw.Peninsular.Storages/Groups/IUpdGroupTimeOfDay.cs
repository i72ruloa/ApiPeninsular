/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Agsw.Peninsular.Storages.Caches;

namespace Agsw.Peninsular.Storages.Groups
{
    public interface IUpdGroupTimeOfDay : IDisposable
    {
        ICachedDalUser Users { get; }
		ConcurrentDictionary<(decimal Company, string Division), Tuple<DateTime, List<string>>> CacheOrders { get; set; }

		void Load();
        void Lock();
        void Unlock();
    }
}
