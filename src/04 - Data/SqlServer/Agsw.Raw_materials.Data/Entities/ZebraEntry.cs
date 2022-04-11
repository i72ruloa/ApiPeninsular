/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;

namespace Agsw.RawMaterials.Data.Entities
{
	public class ZebraEntry
    {
        public int Id_Entry { get; set; }
        public int Id_Company { get; set; }
        public int Id_Transporter { get; set; }
        public string Name_Transporter { get; set; }
        public string Code { get; set; }
        public int Code_Number { get; set; }
        public string Plate_1 { get; set; }
        public string Plate_2 { get; set; }
        public string Nif { get; set; }
        public Int16 Status { get; set; }
        public float Weight { get; set; }
        public string Comment { get; set; }
    }
}
