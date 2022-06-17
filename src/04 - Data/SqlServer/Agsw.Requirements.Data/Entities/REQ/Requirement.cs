/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Requirements.Data.Entities.REQ
{
	public class Requirement : Audit
    {
        public int Customer { get; set; }
        public Configuration Configuration { get; set; }
        public int Index { get; set; }
        public string Value1 { get; set; }
        public string Value2 { get; set; }
	}
}
