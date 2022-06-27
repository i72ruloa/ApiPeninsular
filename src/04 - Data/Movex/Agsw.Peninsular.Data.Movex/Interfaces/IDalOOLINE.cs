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
	public interface IDalOOLINE
	{
		List<OOLINE> GetByConoOrno(decimal cono, string orno);
		OOLINE GetByConoOrnoPonrPosx(decimal cono, string orno, decimal ponr, decimal posx);

		int UpdateUcos(decimal cono, string orno, decimal ponr);
	}
}
