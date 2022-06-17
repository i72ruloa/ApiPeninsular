/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Requirements.Data.Entities.REQ
{
	public class ListValue : Audit
    {
        public Guid ValueId { get; set; }
        public int Sequence { get; set; }
        public string Reference { get; set; }
        public string Description { get; set; }
        public List List { get; set; }
    }
}
