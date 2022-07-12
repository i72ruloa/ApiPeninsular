/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Data.Entities.REQ
{
	public class Extension : Audit
    {
        public Guid ExtensionId { get; set; }
        public string Name { get; set; }
        public RequirementsExtensionSelection Selection { get; set; }
        public RequirementsExtensionType Type { get; set; }
        public List List { get; set; }
        public int StringLenght { get; set; }
        public int IntegerFromMin { get; set; }
        public int IntegerFromMax { get; set; }
        public int IntegerToMin { get; set; }
        public int IntegerToMax { get; set; }
		public decimal DecimalFromMin { get; set; }
		public decimal DecimalFromMax { get; set; }
		public decimal DecimalToMin { get; set; }
		public decimal DecimalToMax { get; set; }
		public int DecimalPlaces { get; set; }
        public string DefaultValue1 { get; set; }
        public string DefaultValue2 { get; set; }
    }
}
