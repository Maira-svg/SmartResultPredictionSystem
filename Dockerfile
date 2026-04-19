# Escape backslash
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
# Copy csproj and restore
COPY WindowsFormsApp/*.csproj ./WindowsFormsApp/
RUN dotnet restore ./WindowsFormsApp/SmartResultPredictionSystem.csproj
# Copy everything and build
COPY . .
WORKDIR /src/WindowsFormsApp
RUN dotnet publish -c Release -o /app/publish
# Runtime image
FROM mcr.microsoft.com/dotnet/desktop:6.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
# Run the app
ENTRYPOINT ["dotnet", "SmartResultPredictionSystem.dll"]
