/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Requirements.Data.Entities.REQ
{
	public class List : Audit
    {
        public Guid ListId { get; set; }
        public string Description { get; set; }
    }
}
