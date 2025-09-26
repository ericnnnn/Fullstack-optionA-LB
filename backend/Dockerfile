FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ./MyApp.Api/*.csproj ./MyApp.Api/
RUN dotnet restore MyApp.Api/MyApp.Api.csproj
COPY . .
RUN dotnet publish MyApp.Api/MyApp.Api.csproj -c Release -o /app/publish /p:UseAppHost=false
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet","MyApp.Api.dll"]