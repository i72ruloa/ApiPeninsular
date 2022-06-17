/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Data.Entities.INV
{
	public class Inventory
    {
        public int InventoryId { get; set; }
        public string Warehouse { get; set; }
        public string User { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public string Device { get; set; }
        public InventoryStatus Status { get; set; }
    }
}
