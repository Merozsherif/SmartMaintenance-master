using System;

namespace SM.API.Shared;

public class Constants
{
      public static string SecurityDefinitionName => "Bearer";
      public static string SecurityDefinitionScheme=> "bearer";
      public static string SecuritySchemeDescription => "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token";
      public static string SecuritySchemeName => "Authorization";
      public static string SecuritySchemeBearerFormat => "JWT";
}
