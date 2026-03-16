FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/exam_webs.Web.Host/exam_webs.Web.Host.csproj", "src/exam_webs.Web.Host/"]
COPY ["src/exam_webs.Web.Core/exam_webs.Web.Core.csproj", "src/exam_webs.Web.Core/"]
COPY ["src/exam_webs.Application/exam_webs.Application.csproj", "src/exam_webs.Application/"]
COPY ["src/exam_webs.Core/exam_webs.Core.csproj", "src/exam_webs.Core/"]
COPY ["src/exam_webs.EntityFrameworkCore/exam_webs.EntityFrameworkCore.csproj", "src/exam_webs.EntityFrameworkCore/"]
WORKDIR "/src/src/exam_webs.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/exam_webs.Web.Host", "src/exam_webs.Web.Host"]
COPY ["src/exam_webs.Web.Core", "src/exam_webs.Web.Core"]
COPY ["src/exam_webs.Application", "src/exam_webs.Application"]
COPY ["src/exam_webs.Core", "src/exam_webs.Core"]
COPY ["src/exam_webs.EntityFrameworkCore", "src/exam_webs.EntityFrameworkCore"]
WORKDIR "/src/src/exam_webs.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "exam_webs.Web.Host.dll"]
