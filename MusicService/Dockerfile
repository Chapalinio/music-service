FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY /bin/Release/net11.0/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "MusicService.dll"]