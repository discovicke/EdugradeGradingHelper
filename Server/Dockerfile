FROM node:22 AS build-client
WORKDIR /client
COPY Client/package.json Client/package-lock.json ./
RUN npm ci
COPY Client/ .
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-server
WORKDIR /src
COPY Server/Server.csproj .
RUN dotnet restore
COPY Server/ .
COPY --from=build-client /client/dist/Client/browser ./wwwroot
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build-server /app .
RUN mkdir -p Infrastructure Uploads/_root
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Server.dll"]
