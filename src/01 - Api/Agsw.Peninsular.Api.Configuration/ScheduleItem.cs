/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using TWCore.Serialization;

namespace Agsw.Peninsular.Api.Configuration
{
    [DataContract, Serializable]
    public class ScheduleItem
    {
        [XmlAttribute, DataMember]
        public DayOfWeek DaysOfWeek { get; set; }
        [XmlIgnore, DataMember]
        public TimeSpan StartTime { get; set; }
        [XmlIgnore, DataMember]
        public TimeSpan EndTime { get; set; }


        //Fix for XML serializer
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), NonSerialize, XmlAttribute("StartTime")]
        public string StartTimeXml
        {
            get => StartTime.ToString();
            set
            {
                if (TimeSpan.TryParse(value, out var sValue))
                    StartTime = sValue;
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), NonSerialize, XmlAttribute("EndTime")]
        public string EndTimeXml
        {
            get => EndTime.ToString();
            set
            {
                if (TimeSpan.TryParse(value, out var sValue))
                    EndTime = sValue;
            }
        }
    }
}
