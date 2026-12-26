namespace SchoolMS.Data;

public sealed class SchemaTableRouteConstraint : IRouteConstraint
{
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
    {
        if (!values.TryGetValue(routeKey, out var raw) || raw is null)
        {
            return false;
        }

        return SchemaCatalog.Exists(Convert.ToString(raw));
    }
}
