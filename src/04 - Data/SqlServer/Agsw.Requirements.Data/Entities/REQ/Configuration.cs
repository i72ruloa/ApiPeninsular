/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Requirements.Data.Entities.REQ
{
	public class Configuration : Audit
    {
        public Guid ConfigurationId { get; set; }
        public int Customer { get; set; }
        public Item Item { get; set; }
        public string Transport { get; set; }
        public string Order { get; set; }
        public Extension Extension { get; set; }
    }
}
