# Runtime image for the .NET 10 Blazor Server demos (see docs/cloudflare-deployment.md).
# The build context is this folder; "app/" holds the output of publish-server.ps1 (linux-x64).
# "-extra" includes ICU and time zone data. The demos use the en-US, de-DE, fr-CH, zh-CN and ar
# cultures, which the plain chiseled image (globalization-invariant) would break.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra

WORKDIR /app
COPY app/ .

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true \
    PathBase=/demos \
    DOTNET_gcServer=0

EXPOSE 8080
ENTRYPOINT ["dotnet", "Blazor_Server_Demos_NET10.dll"]
