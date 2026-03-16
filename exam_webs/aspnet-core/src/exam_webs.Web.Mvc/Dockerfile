FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli
RUN ln -s ~/.dotnet/tools/libman /usr/local/bin/libman

WORKDIR /src
COPY ["src/exam_webs.Web.Mvc/exam_webs.Web.Mvc.csproj", "src/exam_webs.Web.Mvc/"]
COPY ["src/exam_webs.Web.Core/exam_webs.Web.Core.csproj", "src/exam_webs.Web.Core/"]
COPY ["src/exam_webs.Application/exam_webs.Application.csproj", "src/exam_webs.Application/"]
COPY ["src/exam_webs.Core/exam_webs.Core.csproj", "src/exam_webs.Core/"]
COPY ["src/exam_webs.EntityFrameworkCore/exam_webs.EntityFrameworkCore.csproj", "src/exam_webs.EntityFrameworkCore/"]
WORKDIR "/src/src/exam_webs.Web.Mvc"
RUN dotnet restore 

WORKDIR /src
COPY ["src/exam_webs.Web.Mvc", "src/exam_webs.Web.Mvc"]
COPY ["src/exam_webs.Web.Core", "src/exam_webs.Web.Core"]
COPY ["src/exam_webs.Application", "src/exam_webs.Application"]
COPY ["src/exam_webs.Core", "src/exam_webs.Core"]
COPY ["src/exam_webs.EntityFrameworkCore", "src/exam_webs.EntityFrameworkCore"]
WORKDIR "/src/src/exam_webs.Web.Mvc"
RUN libman restore
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "exam_webs.Web.Mvc.dll"]
