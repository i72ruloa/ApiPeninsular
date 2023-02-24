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
	public interface IDalTICKET
	{
		IEnumerable<TICKET> GetByCono(decimal cono);
		//IEnumerable<STOCK> GetByWh(decimal cono,string whlo);
		
	}
}
