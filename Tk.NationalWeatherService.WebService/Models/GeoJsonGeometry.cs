using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.NationalWeatherService.WebService.Models;

[JsonUnion(TypeClassifier = typeof(GeometryUnionTypesClassifierFactory))]
public readonly union GeoJsonGeometry(GeoJsonPoint, GeoJsonLineString, GeoJsonPolygon, GeoJsonMultiPoint, GeoJsonMultiLineString, GeoJsonMultiPolygon) : IGeoJsonGeometry
{
    public GeoJsonObjectTypes Type => ((GeometryGeoJsonObject)Value).Type;
}