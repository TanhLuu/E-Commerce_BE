FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /repo
COPY src/E-Commerce.Domain/*.csproj src/E-Commerce.Domain/
COPY src/E-Commerce.Application/*.csproj src/E-Commerce.Application/
COPY src/E-Commerce.Infrastructure/*.csproj src/E-Commerce.Infrastructure/
COPY src/E-Commerce.Presentation/*.csproj src/E-Commerce.Presentation/
RUN dotnet restore src/E-Commerce.Presentation/E-Commerce.Presentation.csproj
COPY src/ src/
RUN dotnet publish src/E-Commerce.Presentation/E-Commerce.Presentation.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "E-Commerce.Presentation.dll"]
