using System.Text.Json.Serialization;
using Tk.GeoJson.Rfc7946;
using Tk.GeoJson.Rfc7946.Geometry;

namespace Tk.NationalWeatherService.WebService.Models;

[JsonUnion(TypeClassifier = typeof(GeometryUnionTypesClassifierFactory))]
public readonly union GeoJsonGeometry(Point, LineString, Polygon, MultiPoint, MultiLineString, MultiPolygon) : IGeoJsonGeometry
{
    public GeoJsonObjectTypes Type => ((GeometryGeoJsonObject)Value).Type;
}