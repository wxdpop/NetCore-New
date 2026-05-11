#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
#EXPOSE 443

#设置环境变量
#ENV ASPNETCORE_ENVIRONMENT Development
#设置时间为中国上海
ENV TZ=Asia/Shanghai
RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone
#安装ping工具
RUN apt-get update \ 
&& apt -y install iputils-ping 

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["./PXTNetCore.Host/Cps.Host.Webapi.csproj", "PXTNetCore.Host/"]
COPY ["./PXTNetCore.Auth/PXTNetCore.Auth.csproj", "PXTNetCore.Auth/"]
COPY ["./PXTNetCore.CommFramework/PXTNetCore.CommFramework.csproj", "PXTNetCore.CommFramework/"]
COPY ["./PXTNetCore.Common/PXTNetCore.Common.csproj", "PXTNetCore.Common/"]
COPY ["./PXTNetCore.Logger/PXTNetCore.Logger.csproj", "PXTNetCore.Logger/"]
COPY ["./PXTNetCore.Biz.Application/PXTNetCore.Biz.Application.csproj", "PXTNetCore.Biz.Application/"]
COPY ["./PXTNetCore.Extensions/PXTNetCore.Extensions.csproj", "PXTNetCore.Extensions/"]
COPY ["./PXTNetCore.Services/PXTNetCore.Biz.Services.csproj", "PXTNetCore.Services/"]
COPY ["./PXTNetCore.Biz.DateModel/PXTNetCore.Biz.DateModel.csproj", "PXTNetCore.Biz.DateModel/"]
COPY ["./PXTNetCore.DBUtility/PXTNetCore.DBUtility.csproj", "PXTNetCore.DBUtility/"]
COPY ["./PXTNetCore.Kingdee/PXTNetCore.Kingdee.csproj", "PXTNetCore.Kingdee/"]
COPY ["./PXTNetCore.Biz.Controllers/PXTNetCore.Biz.Controllers.csproj", "PXTNetCore.Biz.Controllers/"]
COPY ["./PXTNetCore.Cache/PXTNetCore.Cache.csproj", "PXTNetCore.Cache/"]
COPY ["./PXTNetCore.Host/Import", "PXTNetCore.Host/"]  
COPY ["./rongshu.DataWarehouse/rongshu.DataWarehouse.csproj", "rongshu.DataWarehouse/"]
##COPY ["PXTNetCore.Host/*.json", "PXTNetCore.Host/"]
RUN dotnet restore "PXTNetCore.Host/Cps.Host.Webapi.csproj"
COPY . .
WORKDIR "/src/PXTNetCore.Host"
RUN dotnet build "Cps.Host.Webapi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Cps.Host.Webapi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Cps.Host.Webapi.dll"]