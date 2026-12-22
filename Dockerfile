FROM mcr.microsoft.com/dotnet/sdk:10.0. AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/Sed.Web -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8088
ENTRYPOINT [ "dotnet", "Sed.Web.dll" ]