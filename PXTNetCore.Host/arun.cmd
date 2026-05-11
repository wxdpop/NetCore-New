::start cmd /k "setx ASPNETCORE_ENVIRONMENT development & dotnet Cps.Host.Webapi.dll --urls http://*:5185"
dotnet Cps.Host.Webapi.dll --urls http://*:5185