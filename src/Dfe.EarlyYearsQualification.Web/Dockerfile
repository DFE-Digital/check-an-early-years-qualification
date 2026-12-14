FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /
EXPOSE 8080 

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /
COPY src/ src/
RUN dotnet publish "src/Dfe.EarlyYearsQualification.Web/Dfe.EarlyYearsQualification.Web.csproj" -c Release -o /out/publish
RUN rm -rf /src

FROM base AS final
# Returned in the /health response body so deployments can confirm the new image is serving
ARG COMMIT_SHA=""
ENV COMMIT_SHA=$COMMIT_SHA
WORKDIR /src
RUN useradd -m dotnet
COPY --from=build /out/publish .
RUN chown dotnet:dotnet /src .
USER dotnet
ENTRYPOINT ["dotnet", "Dfe.EarlyYearsQualification.Web.dll"]