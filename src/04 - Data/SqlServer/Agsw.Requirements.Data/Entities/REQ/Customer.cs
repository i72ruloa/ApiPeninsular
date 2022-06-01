/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.Requirements.Data.Entities.REQ
{
	public class Customer
    {
        public int MovexId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Nif { get; set; }
        public string Status { get; set; }
    }
}
