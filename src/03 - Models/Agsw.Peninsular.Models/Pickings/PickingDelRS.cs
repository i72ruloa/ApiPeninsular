/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Agsw.Peninsular.Models.Enums;

namespace Agsw.Peninsular.Models.Pickings
{
    [XmlRoot("PickingDelRS", Namespace = "http://agsw.es/peninsular/models/pickings")]
    [DataContract, Serializable]
	public class PickingDelRS : Response
	{
	}
}
