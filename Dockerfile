FROM mcr.microsoft.com/dotnet/sdk:10.0@sha256:20ea3ff66cb468380b277c332b64cf816a385e44179a11f43fbd9385de4b0f60 AS source
WORKDIR /repo
COPY src/ src/

FROM source AS test
COPY tests/ tests/
RUN dotnet test tests/Greeter.Tests

FROM source AS publish
RUN dotnet publish src/Greeter -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled@sha256:b0d2fb5222beaf8dd6501192a8cafbef42a04fcfcc72602ecd4c4e756aacc2fb
WORKDIR /app
COPY --from=publish /out ./
ENTRYPOINT ["dotnet", "Greeter.dll"]
