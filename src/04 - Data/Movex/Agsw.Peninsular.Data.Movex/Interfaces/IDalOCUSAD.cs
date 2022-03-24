/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using Agsw.Peninsular.Data.Movex.Entities;

namespace Agsw.Peninsular.Data.Movex.Interfaces
{
	public interface IDalOCUSAD
	{
		OCUSAD GetByConoCunoAdrtAdid(decimal cono, string cuno, decimal adrt, string adid);
	}
}
