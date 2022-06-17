/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Requirements.Data.Entities.QRY
{
	public class User : Audit
    {
        public Guid UserId { get; set; }
        public string Account { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool Admin { get; set; }
        public UserStatus Status { get; set; }
    }
}
