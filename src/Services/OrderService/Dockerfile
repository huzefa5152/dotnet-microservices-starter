FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/OrderService/OrderService.csproj", "Services/OrderService/"]
COPY ["src/Shared/Shared.csproj", "Shared/"]
RUN dotnet restore "Services/OrderService/OrderService.csproj"
COPY src/Services/OrderService/ Services/OrderService/
COPY src/Shared/ Shared/
WORKDIR "/src/Services/OrderService"
RUN dotnet build "OrderService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OrderService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderService.dll"]
