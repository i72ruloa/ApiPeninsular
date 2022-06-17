/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Peninsular.Data.Entities.QRY
{
	public class UserSession
    {
        public User User { get; set; }
        public Guid DeviceId { get; set; }
        public Guid SecurityId { get; set; }
        public string Description { get; set; }
        public DateTime LastLogin { get; set; }
        public string LastTransaction { get; set; }
        public DateTime LastTransactionTime { get; set; }
    }
}
