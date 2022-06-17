/*
Copyright (C) Avant-Garde Software, S.L. - ById Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Runtime.Serialization;
using Agsw.Peninsular.Models.Inventories;
using Peninsular.Api.Client.Models.Api;

namespace Peninsular.Api.Client.Models.Inventories
{
	/// <summary>
	/// Api Inventory Get By InventoryId response object
	/// </summary>
	[DataContract]
    public class ApiInventoryGetByInventoryIdRS : ApiResponse
    {
        /// <summary>
        /// Response data in case response status is Ok
        /// </summary>
        /// <value>Response data in case response status is Ok</value>
        [DataMember(Name = "response", EmitDefaultValue = false)]
        public InventoryGetByInventoryIdRS Response { get; set; }
    }
}
