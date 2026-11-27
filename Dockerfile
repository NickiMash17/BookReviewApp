FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BookReviewApp.sln .
COPY BookReviewApp.Domain/BookReviewApp.Domain.csproj BookReviewApp.Domain/
COPY BookReviewApp.Data/BookReviewApp.Data.csproj BookReviewApp.Data/
COPY BookReviewApp.Services/BookReviewApp.Services.csproj BookReviewApp.Services/
COPY BookReviewApp.Web/BookReviewApp.Web.csproj BookReviewApp.Web/
COPY BookReviewApp.Tests/BookReviewApp.Tests.csproj BookReviewApp.Tests/
RUN dotnet restore BookReviewApp.Web/BookReviewApp.Web.csproj

COPY . .
RUN dotnet publish BookReviewApp.Web/BookReviewApp.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "BookReviewApp.Web.dll"]
