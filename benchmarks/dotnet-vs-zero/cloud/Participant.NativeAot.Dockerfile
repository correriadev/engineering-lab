# Experimental comparison only; requires the participant JSON probe from the investigation.
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble-aot AS build
WORKDIR /source
COPY . .
RUN dotnet publish src/Pix.Participant/Pix.Participant.csproj -c Release -r linux-arm64 -p:PublishAot=true -p:DebugType=none -o /out && rm -f /out/Pix.Participant.dbg

FROM mcr.microsoft.com/dotnet/runtime-deps:10.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=8080
ENV Participant__DbPath=/data/participant.db
ENTRYPOINT ["./Pix.Participant"]
