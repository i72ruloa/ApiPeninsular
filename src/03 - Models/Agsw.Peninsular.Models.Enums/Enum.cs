/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Agsw.Peninsular.Models.Enums
{
	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ApiAuthorizationType
	{
		Accept = 0,
		Deny = 1
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ResponseStatus
	{
		Success = 0,
		Warning = 1,
		Error = 2
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum MessageCategory
	{
		Information = 0,
		Warning = 1,
		Error = 2
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ConnectionType
	{
		Odbc = 0,
		SqlServer = 1
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum UserStatus
	{
		Disabled = 0,
		Enabled = 1,
		Locked = 2
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ListType
	{
		Enum = 0,
		Query = 1
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ParameterType
	{
		String = 0,
		Int = 1,
		IntRange = 2,
		Decimal = 3,
		Bool = 4,
		Date = 5,
		DateRange = 6,
		ListSingleSelect = 7,
		ListMultipleSelect = 8
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ParameterListKeyType
	{
		String = 0,
		Int = 1,
		IntRange = 2,
		Decimal = 3,
		Bool = 4,
		Date = 5,
		DateRange = 6,
		ListSingleSelect = 7,
		ListMultipleSelect = 8
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ParameterListSelection
	{
		None = 0,
		All = 1,
		Save = 2
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ColumnAlignment
	{
		Left = 0,
		Right = 1,
		Center = 2
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum SummaryType
	{
		Count = 0,
		Sum = 1,
		Avg = 2,
		Max = 3,
		Min = 4
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum StatisticSource
	{
		Database = 0,
		Cache = 1
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ZebraUserStatus
	{
		Disabled = 0,
		Enabled = 1,
		Locked = 2
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum ZebraPickingStatus
	{
		Preparation = 0,
		Ready = 1,
		Assigned = 2,
		Completed = 3
	}


	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum RequirementsExtensionSelection
	{
		Single = 0,
		Multiple = 1
	}
	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum RequirementsExtensionType
	{
		List = 0,
		String = 1,
		Integer = 2,
		IntegerRange = 3,
		Decimal = 4,
		DecimalRange = 5
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum InventoryStatus
	{
		Preparation = 0,
		Ready = 1,
		Assigned = 2,
		Completed = 3
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum InventoryOrigin
	{
		Movex = 0,
		Device = 1
	}

	[XmlRoot(Namespace = "http://agsw.es/QueryAnalyzer/models/enums")]
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum PickingStatus
	{
		Preparation = 0,
		Ready = 1,
		Assigned = 2,
		Completed = 3
	}
}
