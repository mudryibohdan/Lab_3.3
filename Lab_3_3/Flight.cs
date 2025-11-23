using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Lab_3_3;

[Serializable]
[DataContract]
public class Flight
{
    [DataMember]
    [XmlElement("Number")]
    [JsonPropertyName("number")]
    public string Number { get; set; } = string.Empty;

    [DataMember]
    [XmlElement("Date")]
    [JsonPropertyName("date")]
    public DateTime Date { get; set; }

    [DataMember]
    [XmlElement("DeparturePoint")]
    [JsonPropertyName("departurePoint")]
    public string DeparturePoint { get; set; } = string.Empty;

    [DataMember]
    [XmlElement("ArrivalPoint")]
    [JsonPropertyName("arrivalPoint")]
    public string ArrivalPoint { get; set; } = string.Empty;

    [DataMember]
    [XmlElement("DepartureTime")]
    [JsonPropertyName("departureTime")]
    public TimeSpan DepartureTime { get; set; }

    [DataMember]
    [XmlElement("ArrivalTime")]
    [JsonPropertyName("arrivalTime")]
    public TimeSpan ArrivalTime { get; set; }

    [JsonIgnore]
    [IgnoreDataMember]
    public TimeSpan Duration
    {
        get
        {
            if (ArrivalTime < DepartureTime)
            {
                return TimeSpan.FromDays(1) - DepartureTime + ArrivalTime;
            }
            return ArrivalTime - DepartureTime;
        }
    }

    [XmlIgnore]
    [JsonIgnore]
    [IgnoreDataMember]
    public TimeSpan TimeElapsedSinceEnd
    {
        get
        {
            DateTime arrivalDateTime = Date.Date.Add(ArrivalTime);
            return DateTime.Now - arrivalDateTime;
        }
    }

    public override string ToString()
    {
        return $"Рейс №{Number}: {DeparturePoint} → {ArrivalPoint}, " +
               $"{Date:dd.MM.yyyy}, {DepartureTime:hh\\:mm} - {ArrivalTime:hh\\:mm}, " +
               $"Тривалість: {Duration:hh\\:mm}, " +
               $"Після закінчення минуло: {TimeElapsedSinceEnd.Days} дн. {TimeElapsedSinceEnd.Hours} год.";
    }
}

