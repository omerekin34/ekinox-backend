# 1. Aşama: Çalışma ortamı (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# 2. Aşama: Derleme ortamı (SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# KRİTİK NOKTA: Senin .csproj dosyanın adı Ekinox.API.csproj
COPY ["Ekinox.API.csproj", "."]
RUN dotnet restore "./Ekinox.API.csproj"

# Tüm dosyaları kopyala ve Release modunda derle
COPY . .
RUN dotnet build "Ekinox.API.csproj" -c Release -o /app/build

# 3. Aşama: Yayınlama (Publish)
FROM build AS publish
RUN dotnet publish "Ekinox.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 4. Aşama: Final (Çalıştırma)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# KRİTİK NOKTA: DLL dosyanın adı Ekinox.API.dll olacak
ENTRYPOINT ["dotnet", "Ekinox.API.dll"]