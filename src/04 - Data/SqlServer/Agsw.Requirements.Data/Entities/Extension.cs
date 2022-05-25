/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Requirements.Data.Entities
{
	public class Extension : Audit
    {
        public Guid ExtensionId { get; set; }
        public int Sequence { get; set; }
        public string Name { get; set; }
        public RequirementsExtensionType Type { get; set; }
        public List List { get; set; }
        public int StringLenght { get; set; }
        public int IntegerFromMin { get; set; }
        public int IntegerFromMax { get; set; }
        public int IntegerToMin { get; set; }
        public int IntegerToMax { get; set; }
        public decimal DecimalMin { get; set; }
        public decimal DecimalMax { get; set; }
        public int DecimalPlaces { get; set; }
        public string DateFromMin { get; set; }
        public string DateFromMax { get; set; }
        public string DateToMin { get; set; }
        public string DateToMax { get; set; }
        public string DateFormat { get; set; }
        public string DefaultValue1 { get; set; }
        public string DefaultValue2 { get; set; }
    }
}
