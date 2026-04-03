FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/ProductService/ProductService.csproj", "Services/ProductService/"]
COPY ["src/Shared/Shared.csproj", "Shared/"]
RUN dotnet restore "Services/ProductService/ProductService.csproj"
COPY src/Services/ProductService/ Services/ProductService/
COPY src/Shared/ Shared/
WORKDIR "/src/Services/ProductService"
RUN dotnet build "ProductService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ProductService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductService.dll"]
