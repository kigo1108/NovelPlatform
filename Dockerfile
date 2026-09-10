# Bước 1: Khai báo base image dùng để chạy ứng dụng (môi trường runtime)
# TODO: Sử dụng image mcr.microsoft.com/dotnet/aspnet:10.0 và đặt tên là 'base'
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# Bước 2: Khai báo base image dùng để build ứng dụng (môi trường SDK)
# TODO: Sử dụng image mcr.microsoft.com/dotnet/sdk:10.0 và đặt tên là 'build'
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Bước 3: Copy các file .csproj và chạy lệnh dotnet restore (Tối ưu Layer Caching)
COPY ["src/NovelPlatform.API/NovelPlatform.API.csproj", "src/NovelPlatform.API/"]
COPY ["src/NovelPlatform.Application/NovelPlatform.Application.csproj", "src/NovelPlatform.Application/"]
COPY ["src/NovelPlatform.Domain/NovelPlatform.Domain.csproj", "src/NovelPlatform.Domain/"]
COPY ["src/NovelPlatform.Infrastructure/NovelPlatform.Infrastructure.csproj", "src/NovelPlatform.Infrastructure/"]
RUN dotnet restore "src/NovelPlatform.API/NovelPlatform.API.csproj"
# Copy toàn bộ code C# còn lại vào sau khi đã restore xong
COPY src/ ./src/
# Bước 4: Chạy lệnh build
# TODO: Chạy lệnh dotnet build
RUN dotnet build "src/NovelPlatform.API/NovelPlatform.API.csproj" -c Release -o /app/build --no-restore

# Bước 5: Chạy lệnh publish
# TODO: Chạy lệnh dotnet publish ra thư mục /app/publish
FROM build AS publish
RUN dotnet publish "src/NovelPlatform.API/NovelPlatform.API.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-restore

# Bước 6: Copy kết quả publish từ bước 'build' sang môi trường 'base' và cấu hình EntryPoint
# TODO: Chuyển sang FROM base, copy file từ /app/publish và set ENTRYPOINT là ["dotnet", "NovelPlatform.API.dll"]
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NovelPlatform.API.dll"]
