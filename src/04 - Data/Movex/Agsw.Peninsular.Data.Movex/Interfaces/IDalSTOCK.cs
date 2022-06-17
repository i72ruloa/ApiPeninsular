/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using Agsw.Peninsular.Data.Movex.Entities;

namespace Agsw.Peninsular.Data.Movex.Interfaces
{
	public interface IDalSTOCK
	{
		List<STOCK> GetByConoWhlo(decimal cono, string whlo);
		STOCK GetByConoWhloBano(decimal cono, string whlo, string bano);
	}
}
