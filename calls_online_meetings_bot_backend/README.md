# Calls & Online Meetings Bot Backend

This backend hosts APIs for a Microsoft Graph-powered calls and online meetings bot.

Configuration is performed via the standard ASP.NET Core configuration providers (appsettings.json, appsettings.{Environment}.json, environment variables, etc.). Options are bound to the Graph section and injected via IOptions<GraphOptions>.

## Environment variables

In production, secrets should be provided via environment variables or a secret store. Do not store secrets in appsettings.json.

The following variables are expected (mapped to the Graph section):

- GRAPH__TENANTID
- GRAPH__CLIENTID
- GRAPH__CLIENTSECRET
- GRAPH__GRAPHBASEURL (default: https://graph.microsoft.com)
- GRAPH__BOTBASEURL
- GRAPH__SUBSCRIPTIONSCLIENTSTATE
- GRAPH__TEAMSAPPID (optional)
- GRAPH__RESOURCEACCOUNTUSERID (optional)

Notes:
- Double underscore `__` is used to denote section nesting in environment variables (Graph -> Property).
- For local development you can use appsettings.Development.json but never commit real secrets.

## Local development

- appsettings.json and appsettings.Development.json contain a Graph section with placeholders.
- Program.cs configures:
  - NSwag at /docs
  - CORS policy "AllowAll"
  - Options binding: services.Configure<GraphOptions>(Configuration.GetSection("Graph"))

## Swagger

OpenAPI docs are exposed via NSwag at:
- /docs (UI)
- /openapi.json (spec)

