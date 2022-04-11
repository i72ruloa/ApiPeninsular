/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Models.Enums;
using System;

namespace Agsw.RawMaterials.Data.Entities
{
	public class ZebraUser
    {
        public Guid Id { get; set; }
        public string Account { get; set; }
        public string Password { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
		public ZebraUserStatus Status { get; set; }
	}
}
