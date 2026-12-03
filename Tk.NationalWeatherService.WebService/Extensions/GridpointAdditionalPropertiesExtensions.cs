using System.Text.Json;
using Tk.NationalWeatherService.WebService.Models.Gridpoints;

namespace Tk.NationalWeatherService.WebService.Extensions;

public static class GridpointAdditionalPropertiesExtensions
{
    extension(Gridpoint gridpoint)
    {
        public GridpointQuantitativeValueLayer? Temperature => gridpoint.GetDataLayerForProperty("temperature");
        public GridpointQuantitativeValueLayer? Dewpoint => gridpoint.GetDataLayerForProperty("dewpoint");
        public GridpointQuantitativeValueLayer? MaxTemperature => gridpoint.GetDataLayerForProperty("maxTemperature");
        public GridpointQuantitativeValueLayer? MinTemperature => gridpoint.GetDataLayerForProperty("minTemperature");
        public GridpointQuantitativeValueLayer? RelativeHumidity => gridpoint.GetDataLayerForProperty("relativeHumidity");
        public GridpointQuantitativeValueLayer? ApparentTemperature => gridpoint.GetDataLayerForProperty("apparentTemperature");
        public GridpointQuantitativeValueLayer? HeatIndex => gridpoint.GetDataLayerForProperty("heatIndex");
        public GridpointQuantitativeValueLayer? WindChill => gridpoint.GetDataLayerForProperty("windChill");
        public GridpointQuantitativeValueLayer? WetBulbGlobeTemperature => gridpoint.GetDataLayerForProperty("wetBulbGlobeTemperature");
        public GridpointQuantitativeValueLayer? SkyCover => gridpoint.GetDataLayerForProperty("skyCover");
        public GridpointQuantitativeValueLayer? WindDirection => gridpoint.GetDataLayerForProperty("windDirection");
        public GridpointQuantitativeValueLayer? WindSpeed => gridpoint.GetDataLayerForProperty("windSpeed");
        public GridpointQuantitativeValueLayer? WindGust => gridpoint.GetDataLayerForProperty("windGust");
        public GridpointQuantitativeValueLayer? HeatRisk => gridpoint.GetDataLayerForProperty("heatRisk");
        public GridpointQuantitativeValueLayer? ProbabilityOfPrecipitation => gridpoint.GetDataLayerForProperty("probabilityOfPrecipitation");
        public GridpointQuantitativeValueLayer? QuantitativePrecipitation => gridpoint.GetDataLayerForProperty("quantitativePrecipitation");
        public GridpointQuantitativeValueLayer? IceAccumulation => gridpoint.GetDataLayerForProperty("iceAccumulation");
        public GridpointQuantitativeValueLayer? SnowfallAmount => gridpoint.GetDataLayerForProperty("snowfallAmount");
        public GridpointQuantitativeValueLayer? SnowLevel => gridpoint.GetDataLayerForProperty("snowLevel");
        public GridpointQuantitativeValueLayer? CeilingHeight => gridpoint.GetDataLayerForProperty("ceilingHeight");
        public GridpointQuantitativeValueLayer? Visibility => gridpoint.GetDataLayerForProperty("visibility");
        public GridpointQuantitativeValueLayer? TransportWindSpeed => gridpoint.GetDataLayerForProperty("transportWindSpeed");
        public GridpointQuantitativeValueLayer? TransportWindDirection => gridpoint.GetDataLayerForProperty("transportWindDirection");
        public GridpointQuantitativeValueLayer? MixingHeight => gridpoint.GetDataLayerForProperty("mixingHeight");
        public GridpointQuantitativeValueLayer? HainesIndex => gridpoint.GetDataLayerForProperty("hainesIndex");
        public GridpointQuantitativeValueLayer? LightningActivityLevel => gridpoint.GetDataLayerForProperty("lightningActivityLevel");
        public GridpointQuantitativeValueLayer? TwentyFootWindSpeed => gridpoint.GetDataLayerForProperty("twentyFootWindSpeed");
        public GridpointQuantitativeValueLayer? TwentyFootWindDirection => gridpoint.GetDataLayerForProperty("twentyFootWindDirection");
        public GridpointQuantitativeValueLayer? WaveHeight => gridpoint.GetDataLayerForProperty("waveHeight");
        public GridpointQuantitativeValueLayer? WavePeriod => gridpoint.GetDataLayerForProperty("wavePeriod");
        public GridpointQuantitativeValueLayer? WaveDirection => gridpoint.GetDataLayerForProperty("waveDirection");
        public GridpointQuantitativeValueLayer? PrimarySwellHeight => gridpoint.GetDataLayerForProperty("primarySwellHeight");
        public GridpointQuantitativeValueLayer? PrimarySwellDirection => gridpoint.GetDataLayerForProperty("primarySwellDirection");
        public GridpointQuantitativeValueLayer? SecondarySwellHeight => gridpoint.GetDataLayerForProperty("secondarySwellHeight");
        public GridpointQuantitativeValueLayer? SecondarySwellDirection => gridpoint.GetDataLayerForProperty("secondarySwellDirection");
        public GridpointQuantitativeValueLayer? WavePeriod2 => gridpoint.GetDataLayerForProperty("wavePeriod2");
        public GridpointQuantitativeValueLayer? WindWaveHeight => gridpoint.GetDataLayerForProperty("windWaveHeight");
        public GridpointQuantitativeValueLayer? DispersionIndex => gridpoint.GetDataLayerForProperty("dispersionIndex");
        public GridpointQuantitativeValueLayer? Pressure => gridpoint.GetDataLayerForProperty("pressure");
        public GridpointQuantitativeValueLayer? ProbabilityOfTropicalStormWinds => gridpoint.GetDataLayerForProperty("probabilityOfTropicalStormWinds");
        public GridpointQuantitativeValueLayer? ProbabilityOfHurricaneWinds => gridpoint.GetDataLayerForProperty("probabilityOfHurricaneWinds");
        public GridpointQuantitativeValueLayer? PotentialOf15mphWinds => gridpoint.GetDataLayerForProperty("potentialOf15mphWinds");
        public GridpointQuantitativeValueLayer? PotentialOf25mphWinds => gridpoint.GetDataLayerForProperty("potentialOf25mphWinds");
        public GridpointQuantitativeValueLayer? PotentialOf35mphWinds => gridpoint.GetDataLayerForProperty("potentialOf35mphWinds");
        public GridpointQuantitativeValueLayer? PotentialOf45mphWinds => gridpoint.GetDataLayerForProperty("potentialOf45mphWinds");
        public GridpointQuantitativeValueLayer? PotentialOf20mphWindGusts => gridpoint.GetDataLayerForProperty("potentialOf20mphWindGusts");
        public GridpointQuantitativeValueLayer? PotentialOf30mphWindGusts => gridpoint.GetDataLayerForProperty("potentialOf30mphWindGusts");
        public GridpointQuantitativeValueLayer? PotentialOf40mphWindGusts => gridpoint.GetDataLayerForProperty("potentialOf40mphWindGusts");
        public GridpointQuantitativeValueLayer? PotentialOf50mphWindGusts => gridpoint.GetDataLayerForProperty("potentialOf50mphWindGusts");
        public GridpointQuantitativeValueLayer? PotentialOf60mphWindGusts => gridpoint.GetDataLayerForProperty("potentialOf60mphWindGusts");
        public GridpointQuantitativeValueLayer? GrasslandFireDangerIndex => gridpoint.GetDataLayerForProperty("grasslandFireDangerIndex");
        public GridpointQuantitativeValueLayer? ProbabilityOfThunder => gridpoint.GetDataLayerForProperty("probabilityOfThunder");
        public GridpointQuantitativeValueLayer? DavisStabilityIndex => gridpoint.GetDataLayerForProperty("davisStabilityIndex");
        public GridpointQuantitativeValueLayer? AtmosphericDispersionIndex => gridpoint.GetDataLayerForProperty("atmosphericDispersionIndex");
        public GridpointQuantitativeValueLayer? LowVisibilityOccurrenceRiskIndex => gridpoint.GetDataLayerForProperty("lowVisibilityOccurrenceRiskIndex");
        public GridpointQuantitativeValueLayer? Stability => gridpoint.GetDataLayerForProperty("stability");
        public GridpointQuantitativeValueLayer? RedFlagThreatIndex => gridpoint.GetDataLayerForProperty("redFlagThreatIndex");

        /// <summary>
        /// Gets the data layer for a forecast property.
        /// </summary>
        /// <param name="propertyName">The name of the property to get.</param>
        /// <returns><see cref="GridpointQuantitativeValueLayer"/> if found, or null if not found.</returns>
        /// <exception cref="JsonException">Thrown if property value is not a valid object.</exception>
        public GridpointQuantitativeValueLayer? GetDataLayerForProperty(string propertyName)
        {
            if (!gridpoint.AdditionalProperties.TryGetValue(propertyName, out JsonElement element))
            {
                return null;
            }

            if (element.ValueKind != JsonValueKind.Object)
            {
                throw new JsonException($"{propertyName} value must be an object.");
            }

            return element.Deserialize(NationalWeatherServiceJsonSerializerContext.Default.GridpointQuantitativeValueLayer);
        }
    }
}
