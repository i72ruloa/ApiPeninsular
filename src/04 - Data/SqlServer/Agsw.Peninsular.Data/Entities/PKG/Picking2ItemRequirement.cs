/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Entities.PKG
{
	public class Picking2ItemRequirement
	{
        public Picking Picking { get; set; }
        public string Ticket { get; set; }
		public string Requirement { get; set; }
		public string Value { get; set; }
	}
}
