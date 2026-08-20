FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

# Update package lists
RUN apt-get update && apt-get install -y --no-install-recommends \
    openssl \
    libssl3 \
    # Clean up apt cache
    && apt-get clean \
    # Remove apt lists to reduce image size
    && rm -rf /var/lib/apt/lists/* \
    # Create a non-root user and group
    && groupadd -r appuser && useradd -r -g appuser appuser

# Switch to non-root user 
USER appuser

WORKDIR /app
EXPOSE 80

ENV ASPNETCORE_URLS=http://+:80

# Specifies whether .NET welcome and telemetry messages are displayed on the first run.
ENV DOTNET_NOLOGO=1

# Specifies whether data about the .NET tools usage is collected and sent to Microsoft.
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]
COPY ["nuget.config", "."]
COPY ["source/Jerion.Order.PublicApi/Jerion.Order.PublicApi.csproj", "source/Jerion.Order.PublicApi/"]
COPY ["source/Jerion.Order.Application/Jerion.Order.Application.csproj", "source/Jerion.Order.Application/"]
COPY ["source/Jerion.Order.Shared/Jerion.Order.Shared.csproj", "source/Jerion.Order.Shared/"]
COPY ["source/Jerion.Order.Domain/Jerion.Order.Domain.csproj", "source/Jerion.Order.Domain/"]
COPY ["source/Jerion.Order.Infrastructure/Jerion.Order.Infrastructure.csproj", "source/Jerion.Order.Infrastructure/"]
RUN dotnet restore "source/Jerion.Order.PublicApi/Jerion.Order.PublicApi.csproj"
COPY . .
WORKDIR "/source/source/Jerion.Order.PublicApi"
RUN dotnet build "Jerion.Order.PublicApi.csproj" --configuration Release --no-restore --nologo --output /app/build 

FROM build AS publish
RUN dotnet publish "Jerion.Order.PublicApi.csproj" --configuration Release --no-restore --nologo --output /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Jerion.Order.PublicApi.dll"]
