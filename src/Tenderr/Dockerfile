FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5248
EXPOSE 65005

ENV ASPNETCORE_URLS=http://+:5248

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG configuration=Release
WORKDIR /src

# Copy solution and build props files first
COPY ["Tenderr.slnx", "."]
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."] # This will be skipped if the file doesn't exist, which is fine.

# Copy all .csproj files, maintaining directory structure
COPY ["Tenderr.Api/Tenderr.Api.csproj", "Tenderr.Api/"]
COPY ["Tenderr.Application/Tenderr.Application.csproj", "Tenderr.Application/"]
COPY ["Tenderr.Domain/Tenderr.Domain.csproj", "Tenderr.Domain/"]
COPY ["Tenderr.Infrastructure/Tenderr.Infrastructure.csproj", "Tenderr.Infrastructure/"]
COPY ["Tenderr.Persistance/Tenderr.Persistance.csproj", "Tenderr.Persistance/"]

# Restore dependencies for the entire solution
RUN dotnet restore "Tenderr.slnx"

# Copy the rest of the source code
COPY . .

# Build the API project (which will build its dependencies)
WORKDIR "/src/Tenderr.Api"
RUN dotnet build "Tenderr.Api.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
# Publish the API project
WORKDIR "/src/Tenderr.Api" # Ensure correct working directory for publish
RUN dotnet publish "/src/Tenderr.Api/Tenderr.Api.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Tenderr.Api.dll"]
