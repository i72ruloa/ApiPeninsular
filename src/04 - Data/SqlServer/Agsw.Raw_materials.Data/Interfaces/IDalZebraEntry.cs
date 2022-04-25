/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Agsw.RawMaterials.Data.Entities;

namespace Agsw.RawMaterials.Data.Interfaces
{
	public interface IDalZebraEntry
	{
		#region Sync Methods
		IEnumerable<ZebraEntry> GetAll();
		#endregion

		#region Async Methods
		Task<IEnumerable<ZebraEntry>> GetAllAsync();
		#endregion
	}
}
