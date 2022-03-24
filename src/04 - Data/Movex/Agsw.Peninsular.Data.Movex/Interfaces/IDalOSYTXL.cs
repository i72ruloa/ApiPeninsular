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
	public interface IDalOSYTXL
	{
		OSYTXL GetByConoDiviTxidTxvrLncdLino(decimal cono, string divi, decimal txid, string txvr, string lncd, string lino);
		int Insert(OSYTXL entity);
	}
}
